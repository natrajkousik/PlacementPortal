$baseUrl = "http://localhost:5226"
$headers = @{ "Content-Type" = "application/json" }

function PostJson($uri, $body, $auth = $null) {
    $h = $headers.Clone()
    if ($auth) { $h["Authorization"] = "Bearer $auth" }
    return Invoke-RestMethod -Uri $uri -Method Post -Body ($body | ConvertTo-Json -Depth 4) -Headers $h
}

Write-Host "Registering seed user..."
try {
    PostJson "$baseUrl/auth/register" @{
        email = "seeduser@example.com"
        password = "Password123!"
        name = "Seed User"
    } | ConvertTo-Json -Depth 4
} catch {
    Write-Host "Register may already exist: $($_.Exception.Message)"
}

Write-Host "Logging in..."
$login = PostJson "$baseUrl/auth/login" @{
    email = "seeduser@example.com"
    password = "Password123!"
}
$token = $login.token
Write-Host "Token received: $token"

Write-Host "Creating sample interview experience..."
PostJson "$baseUrl/interview-experiences" @{
    company    = "Acme Corp"
    role       = "SDE"
    difficulty = "Medium"
    description= "Good experience with two coding rounds and one HR round."
    salary     = 450000
    isPremium  = $false
} $token | ConvertTo-Json -Depth 4

Write-Host "Creating sample resource..."
PostJson "$baseUrl/resources" @{
    title       = "Placement Preparation Guide"
    description = "A set of curated resources for interview prep."
    type        = "Article"
    url         = "https://example.com/placement-guide"
    category    = "Resume"
    isPremium   = $false
} $token | ConvertTo-Json -Depth 4

Write-Host "Creating sample guideline..."
PostJson "$baseUrl/guidelines" @{
    title     = "Resume Tips"
    content   = "Use clear formatting, mention projects, and tailor to the role."
    category  = "Resume"
    isPremium = $false
} $token | ConvertTo-Json -Depth 4

Write-Host "Creating sample forum question..."
PostJson "$baseUrl/forum/questions" @{
    title       = "How to prepare for system design?"
    description = "What topics should I cover for entry-level system design interviews?"
} $token | ConvertTo-Json -Depth 4

Write-Host "Seeding a development subscription (dev-only endpoint)..."
try {
    PostJson "$baseUrl/debug/seed-subscription" @{} $token | ConvertTo-Json -Depth 4
} catch {
    Write-Host "Seed subscription failed (if not in development): $($_.Exception.Message)"
}

Write-Host "Seed complete."
