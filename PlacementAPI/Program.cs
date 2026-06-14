using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
 
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PlacementAPI.Data;
using PlacementAPI.Models;
using PlacementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<PlacementDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<AuthService>();
builder.Services.AddHttpClient<RazorpayService>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "change_this_secret";
var keyBytes = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
    };
});

builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

var app = builder.Build();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/auth/register", async (RegisterDto dto, AuthService authService, PlacementDbContext db) =>
{
    if (await db.Users.AnyAsync(u => u.Email == dto.Email))
        return Results.Conflict(new { message = "Email already registered" });

    var user = new User { Email = dto.Email, Name = dto.Name };
    user.PasswordHash = authService.HashPassword(user, dto.Password);
    db.Users.Add(user);
    await db.SaveChangesAsync();
    var token = authService.GenerateJwtToken(user);
    return Results.Ok(new { token, userId = user.Id });
});

app.MapPost("/auth/login", async (LoginDto dto, AuthService authService, PlacementDbContext db) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
    if (user == null) return Results.Unauthorized();
    if (!authService.VerifyPassword(user, dto.Password)) return Results.Unauthorized();
    var token = authService.GenerateJwtToken(user);
    return Results.Ok(new { token, userId = user.Id });
});

app.MapGet("/auth/me", async (ClaimsPrincipal user, PlacementDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == null) return Results.Unauthorized();

    var currentUser = await db.Users.FindAsync(userId.Value);
    if (currentUser == null) return Results.NotFound();

    var isPaid = await UserHasActiveSubscriptionAsync(userId.Value, db);
    return Results.Ok(new
    {
        userId = currentUser.Id,
        currentUser.Name,
        currentUser.Email,
        currentUser.IsAdmin,
        isPaid
    });
}).RequireAuthorization();

app.MapGet("/interview-experiences", async (PlacementDbContext db, ClaimsPrincipal user, string? company, string? role, string? difficulty) =>
{
    var query = db.InterviewExperiences.AsNoTracking().AsQueryable();

    if (!string.IsNullOrWhiteSpace(company))
        query = query.Where(e => e.Company.Contains(company));
    if (!string.IsNullOrWhiteSpace(role))
        query = query.Where(e => e.Role.Contains(role));
    if (!string.IsNullOrWhiteSpace(difficulty))
        query = query.Where(e => e.Difficulty.Contains(difficulty));

    var userId = GetUserId(user);
    var hasPremiumAccess = userId != null && await UserHasActiveSubscriptionAsync(userId.Value, db);
    if (!hasPremiumAccess)
        query = query.Where(e => !e.IsPremium);

    var experiences = await query.OrderByDescending(e => e.CreatedAt).ToListAsync();
    return Results.Ok(experiences);
});

app.MapGet("/interview-experiences/{id}", async (Guid id, PlacementDbContext db, ClaimsPrincipal user) =>
{
    var experience = await db.InterviewExperiences.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
    if (experience == null) return Results.NotFound();

    if (experience.IsPremium)
    {
        var userId = GetUserId(user);
        if (userId == null || !await UserHasActiveSubscriptionAsync(userId.Value, db))
            return Results.Forbid();
    }

    return Results.Ok(experience);
});

app.MapPost("/interview-experiences", async (InterviewExperienceRequest req, ClaimsPrincipal user, PlacementDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == null) return Results.Unauthorized();

    var experience = new InterviewExperience
    {
        UserId = userId.Value,
        Company = req.Company,
        Role = req.Role,
        Difficulty = req.Difficulty,
        Description = req.Description,
        Salary = req.Salary,
        IsPremium = req.IsPremium
    };

    db.InterviewExperiences.Add(experience);
    await db.SaveChangesAsync();
    return Results.Created($"/interview-experiences/{experience.Id}", experience);
}).RequireAuthorization();

app.MapGet("/resources", async (PlacementDbContext db, ClaimsPrincipal user, string? category, string? type) =>
{
    var query = db.Resources.AsNoTracking().AsQueryable();
    if (!string.IsNullOrWhiteSpace(category))
        query = query.Where(r => r.Category.Contains(category));
    if (!string.IsNullOrWhiteSpace(type))
        query = query.Where(r => r.Type.Contains(type));

    var userId = GetUserId(user);
    var hasPremiumAccess = userId != null && await UserHasActiveSubscriptionAsync(userId.Value, db);
    if (!hasPremiumAccess)
        query = query.Where(r => !r.IsPremium);

    var resources = await query.OrderByDescending(r => r.UploadedAt).ToListAsync();
    return Results.Ok(resources);
});

app.MapPost("/resources", async (ResourceRequest req, PlacementDbContext db) =>
{
    var resource = new Resource
    {
        Title = req.Title,
        Description = req.Description,
        Type = req.Type,
        Url = req.Url,
        Category = req.Category,
        IsPremium = req.IsPremium
    };

    db.Resources.Add(resource);
    await db.SaveChangesAsync();
    return Results.Created($"/resources/{resource.Id}", resource);
}).RequireAuthorization();

app.MapGet("/resources/{id}", async (Guid id, PlacementDbContext db, ClaimsPrincipal user) =>
{
    var resource = await db.Resources.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
    if (resource == null) return Results.NotFound();

    if (resource.IsPremium)
    {
        var userId = GetUserId(user);
        if (userId == null || !await UserHasActiveSubscriptionAsync(userId.Value, db))
            return Results.Forbid();
    }

    return Results.Ok(resource);
});

app.MapGet("/guidelines", async (PlacementDbContext db, ClaimsPrincipal user, string? category) =>
{
    var query = db.Guidelines.AsNoTracking().AsQueryable();
    if (!string.IsNullOrWhiteSpace(category))
        query = query.Where(g => g.Category.Contains(category));

    var userId = GetUserId(user);
    var hasPremiumAccess = userId != null && await UserHasActiveSubscriptionAsync(userId.Value, db);
    if (!hasPremiumAccess)
        query = query.Where(g => !g.IsPremium);

    var guidelines = await query.ToListAsync();
    return Results.Ok(guidelines);
});

app.MapPost("/guidelines", async (GuidelineRequest req, PlacementDbContext db) =>
{
    var guideline = new Guideline
    {
        Title = req.Title,
        Content = req.Content,
        Category = req.Category,
        IsPremium = req.IsPremium
    };

    db.Guidelines.Add(guideline);
    await db.SaveChangesAsync();
    return Results.Created($"/guidelines/{guideline.Id}", guideline);
}).RequireAuthorization();

app.MapGet("/guidelines/{id}", async (Guid id, PlacementDbContext db, ClaimsPrincipal user) =>
{
    var guideline = await db.Guidelines.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id);
    if (guideline == null) return Results.NotFound();

    if (guideline.IsPremium)
    {
        var userId = GetUserId(user);
        if (userId == null || !await UserHasActiveSubscriptionAsync(userId.Value, db))
            return Results.Forbid();
    }

    return Results.Ok(guideline);
});

app.MapGet("/forum/questions", async (PlacementDbContext db) =>
{
    var questions = await db.Questions
        .AsNoTracking()
        .OrderByDescending(q => q.CreatedAt)
        .ToListAsync();
    return Results.Ok(questions);
});

app.MapPost("/forum/questions", async (QuestionRequest req, ClaimsPrincipal user, PlacementDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == null) return Results.Unauthorized();

    var question = new Question
    {
        UserId = userId.Value,
        Title = req.Title,
        Description = req.Description
    };

    db.Questions.Add(question);
    await db.SaveChangesAsync();
    return Results.Created($"/forum/questions/{question.Id}", question);
}).RequireAuthorization();

app.MapGet("/forum/questions/{id}", async (Guid id, PlacementDbContext db) =>
{
    var question = await db.Questions
        .Include(q => q.Answers)
        .FirstOrDefaultAsync(q => q.Id == id);

    return question is not null ? Results.Ok(question) : Results.NotFound();
});

app.MapPost("/forum/questions/{id}/answers", async (Guid id, AnswerRequest req, ClaimsPrincipal user, PlacementDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == null) return Results.Unauthorized();

    var question = await db.Questions.FindAsync(id);
    if (question == null) return Results.NotFound();

    var answer = new Answer
    {
        QuestionId = id,
        UserId = userId.Value,
        Content = req.Content
    };

    db.Answers.Add(answer);
    await db.SaveChangesAsync();
    return Results.Created($"/forum/questions/{id}/answers/{answer.Id}", answer);
}).RequireAuthorization();

app.MapGet("/subscription/status", async (ClaimsPrincipal user, PlacementDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == null) return Results.Unauthorized();

    var subscription = await db.Subscriptions
        .Where(s => s.UserId == userId.Value && s.Status == "Active")
        .OrderByDescending(s => s.SubscriptionEndDate)
        .FirstOrDefaultAsync();

    return Results.Ok(new
    {
        isPaid = subscription != null && subscription.SubscriptionEndDate > DateTime.UtcNow,
        subscriptionEnd = subscription?.SubscriptionEndDate
    });
}).RequireAuthorization();

app.MapPost("/subscription/create-order", async (ClaimsPrincipal user, PlacementDbContext db, RazorpayService razorpayService, IConfiguration config) =>
{
    var userId = GetUserId(user);
    if (userId == null) return Results.Unauthorized();

    var amountPaisa = config.GetValue<long?>("Razorpay:SubscriptionAmountPaisa") ?? 1900;
    var receipt = $"sub_{userId:N}_{DateTime.UtcNow:yyyyMMddHHmmss}";
    var order = await razorpayService.CreateOrderAsync(amountPaisa, receipt);

    if (!TryGetString(order, "id", out var orderId) || string.IsNullOrWhiteSpace(orderId))
        return Results.BadRequest(new { message = "Unable to create Razorpay order." });

    var subscription = new Subscription
    {
        UserId = userId.Value,
        RazorpayOrderId = orderId,
        Receipt = receipt,
        AmountPaisa = amountPaisa,
        SubscriptionStartDate = DateTime.UtcNow,
        Status = "Pending"
    };

    db.Subscriptions.Add(subscription);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        orderId,
        amountPaisa,
        receipt,
        subscriptionId = subscription.Id
    });
}).RequireAuthorization();

app.MapPost("/subscription/verify", async (PaymentVerificationRequest req, ClaimsPrincipal user, PlacementDbContext db, RazorpayService razorpayService) =>
{
    var userId = GetUserId(user);
    if (userId == null) return Results.Unauthorized();

    var subscription = await db.Subscriptions.FirstOrDefaultAsync(s => s.UserId == userId.Value && s.RazorpayOrderId == req.OrderId && s.Status == "Pending");
    if (subscription == null) return Results.NotFound();

    if (!razorpayService.VerifySignature(req.OrderId, req.PaymentId, req.Signature))
        return Results.BadRequest(new { message = "Invalid payment signature." });

    subscription.RazorpayPaymentId = req.PaymentId;
    subscription.RazorpaySignature = req.Signature;
    subscription.Status = "Active";
    subscription.SubscriptionStartDate = DateTime.UtcNow;
    subscription.SubscriptionEndDate = DateTime.UtcNow.AddMonths(1);

    await db.SaveChangesAsync();
    return Results.Ok(new { isPaid = true, subscriptionEnd = subscription.SubscriptionEndDate });
}).RequireAuthorization();

app.MapGet("/subscription/history", async (ClaimsPrincipal user, PlacementDbContext db) =>
{
    var userId = GetUserId(user);
    if (userId == null) return Results.Unauthorized();

    var history = await db.Subscriptions
        .Where(s => s.UserId == userId.Value)
        .OrderByDescending(s => s.CreatedAt)
        .ToListAsync();

    return Results.Ok(history);
}).RequireAuthorization();

app.MapPost("/subscription/webhook", async (HttpRequest request, RazorpayService razorpayService, PlacementDbContext db) =>
{
    var signature = request.Headers["X-Razorpay-Signature"].FirstOrDefault();
    if (string.IsNullOrWhiteSpace(signature))
        return Results.BadRequest(new { message = "Missing signature header." });

    var payload = await new StreamReader(request.Body).ReadToEndAsync();
    if (!razorpayService.VerifyWebhookSignature(payload, signature))
        return Results.BadRequest(new { message = "Invalid webhook signature." });

    using var document = JsonDocument.Parse(payload);
    var root = document.RootElement;
    var eventName = root.GetProperty("event").GetString();

    if (eventName == "payment.captured")
    {
        var entity = root.GetProperty("payload").GetProperty("payment").GetProperty("entity");
        var orderId = entity.GetProperty("order_id").GetString();
        var paymentId = entity.GetProperty("id").GetString();

        if (!string.IsNullOrWhiteSpace(orderId) && !string.IsNullOrWhiteSpace(paymentId))
        {
            var subscription = await db.Subscriptions.FirstOrDefaultAsync(s => s.RazorpayOrderId == orderId);
            if (subscription != null)
            {
                subscription.RazorpayPaymentId = paymentId;
                subscription.Status = "Active";
                subscription.SubscriptionStartDate = DateTime.UtcNow;
                subscription.SubscriptionEndDate = DateTime.UtcNow.AddMonths(1);
                await db.SaveChangesAsync();
            }
        }
    }

    return Results.Ok(new { status = "webhook received" });
});

if (app.Environment.IsDevelopment())
{
    app.MapPost("/debug/seed-subscription", async (ClaimsPrincipal user, PlacementDbContext db) =>
    {
        var userId = GetUserId(user);
        if (userId == null) return Results.Unauthorized();

        var subscription = new Subscription
        {
            UserId = userId.Value,
            Status = "Active",
            SubscriptionStartDate = DateTime.UtcNow,
            SubscriptionEndDate = DateTime.UtcNow.AddMonths(1),
            AmountPaisa = 1900
        };

        db.Subscriptions.Add(subscription);
        await db.SaveChangesAsync();
        return Results.Ok(subscription);
    }).RequireAuthorization();
}

app.Run();

static Guid? GetUserId(ClaimsPrincipal? user)
{
    if (user == null) return null;
    var claim = user.FindFirstValue(ClaimTypes.NameIdentifier);
    return Guid.TryParse(claim, out var id) ? id : null;
}

static async Task<bool> UserHasActiveSubscriptionAsync(Guid userId, PlacementDbContext db)
{
    return await db.Subscriptions.AnyAsync(s => s.UserId == userId && s.Status == "Active" && s.SubscriptionEndDate > DateTime.UtcNow);
}

static bool TryGetString(Dictionary<string, object>? data, string key, out string? value)
{
    value = null;
    if (data == null || !data.TryGetValue(key, out var raw))
        return false;

    switch (raw)
    {
        case string s:
            value = s;
            return true;
        case JsonElement json when json.ValueKind == JsonValueKind.String:
            value = json.GetString();
            return value != null;
        case JsonElement json:
            value = json.ToString();
            return !string.IsNullOrWhiteSpace(value);
        default:
            value = raw?.ToString();
            return !string.IsNullOrWhiteSpace(value);
    }
}

record PaymentVerificationRequest(string OrderId, string PaymentId, string Signature);