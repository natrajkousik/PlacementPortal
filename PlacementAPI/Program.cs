using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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

app.MapPost("/api/payments/create-order", async (RazorpayService razorpayService, HttpContext http) =>
{
    var payload = await http.Request.ReadFromJsonAsync<Dictionary<string, object>>() ?? new();
    var amount = Convert.ToInt64(payload.GetValueOrDefault("amountPaisa", 1900));
    var receipt = payload.GetValueOrDefault("receipt")?.ToString() ?? $"rcpt_{Guid.NewGuid()}";
    var order = await razorpayService.CreateOrderAsync(amount, receipt);
    return Results.Ok(new { order });
});

app.MapPost("/api/payments/verify", async (RazorpayService razorpayService, PlacementDbContext db, HttpContext http) =>
{
    var data = await http.Request.ReadFromJsonAsync<Dictionary<string, string>>() ?? new();
    var orderId = data.GetValueOrDefault("order_id");
    var paymentId = data.GetValueOrDefault("payment_id");
    var signature = data.GetValueOrDefault("signature");
    var userIdStr = data.GetValueOrDefault("userId");

    if (string.IsNullOrEmpty(orderId) || string.IsNullOrEmpty(paymentId) || string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(userIdStr))
        return Results.BadRequest(new { message = "Missing fields" });

    if (!razorpayService.VerifySignature(orderId, paymentId, signature))
        return Results.BadRequest(new { message = "Invalid signature" });

    var subscription = new Subscription
    {
        UserId = Guid.Parse(userIdStr),
        RazorpayOrderId = orderId,
        RazorpayPaymentId = paymentId,
        RazorpaySignature = signature,
        SubscriptionStartDate = DateTime.UtcNow,
        SubscriptionEndDate = DateTime.UtcNow.AddMonths(1),
        Status = "Active",
        AmountPaisa = 1900
    };
    db.Subscriptions.Add(subscription);
    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Payment verified", subscriptionEnd = subscription.SubscriptionEndDate });
});

app.Run();