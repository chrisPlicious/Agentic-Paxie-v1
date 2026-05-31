# N-PAX Ragelicious - Complete Setup Script for Local Development
# This script automates the entire setup process

Write-Host "==============================================================" -ForegroundColor Cyan
Write-Host "  N-PAX Ragelicious - Automated Setup for Local Testing" -ForegroundColor Cyan
Write-Host "==============================================================" -ForegroundColor Cyan
Write-Host ""

# Check if Docker is running
Write-Host "Checking Docker..." -ForegroundColor Yellow
$dockerRunning = docker info 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Docker is not running!" -ForegroundColor Red
    Write-Host "Please start Docker Desktop and try again." -ForegroundColor Yellow
    exit 1
}
Write-Host "✓ Docker is running" -ForegroundColor Green
Write-Host ""

# Check if docker-compose.yml exists
if (-not (Test-Path "docker-compose.yml")) {
    Write-Host "✗ docker-compose.yml not found!" -ForegroundColor Red
    Write-Host "Please run this script from the project root directory" -ForegroundColor Yellow
    exit 1
}

# Create local .env file
Write-Host "Creating local .env file..." -ForegroundColor Yellow
$envContent = @"
# N-PAX Ragelicious Local Development Environment
# Generated: $(Get-Date)

# PostgreSQL
POSTGRES_PASSWORD=langchain

# JWT Configuration
# IMPORTANT: Change this to a strong random secret before use
JWT_SECRET=change_me_use_a_long_random_secret_here
JWT_ISSUER=http://localhost:8090
JWT_AUDIENCE=http://localhost:8090
"@

$envContent | Out-File -FilePath ".env" -Encoding UTF8
Write-Host "✓ .env file created" -ForegroundColor Green
Write-Host ""

# Check Python API .env file
Write-Host "Checking Python API .env configuration..." -ForegroundColor Yellow
if (-not (Test-Path "Agentic-RAG-Api\.env")) {
    Write-Host "✗ Agentic-RAG-Api\.env not found!" -ForegroundColor Red
    Write-Host "Please ensure the Python API .env file exists with PROVIDER configured" -ForegroundColor Yellow
    exit 1
}

# Verify PROVIDER is uncommented
$pythonEnv = Get-Content "Agentic-RAG-Api\.env"
if (-not ($pythonEnv -match "^PROVIDER\s*=")) {
    Write-Host "⚠ PROVIDER variable may be commented" -ForegroundColor Yellow
    Write-Host "Please ensure PROVIDER is uncommented in Agentic-RAG-Api\.env" -ForegroundColor Yellow
}
Write-Host "✓ Python API .env exists" -ForegroundColor Green
Write-Host ""

# Stop any existing containers
Write-Host "Cleaning up existing containers..." -ForegroundColor Yellow
docker compose down 2>&1 | Out-Null
Write-Host "✓ Cleanup complete" -ForegroundColor Green
Write-Host ""

# Build and start services
Write-Host "Building and starting services..." -ForegroundColor Yellow
Write-Host "This may take 10-15 minutes on first run..." -ForegroundColor Gray
Write-Host ""

docker compose up -d --build

if ($LASTEXITCODE -ne 0) {
    Write-Host "✗ Failed to start services" -ForegroundColor Red
    exit 1
}

Write-Host "✓ Services started" -ForegroundColor Green
Write-Host ""

# Wait for PostgreSQL to be ready
Write-Host "Waiting for PostgreSQL to be ready..." -ForegroundColor Yellow
$maxAttempts = 60
$attempt = 0
$ready = $false

while (-not $ready -and $attempt -lt $maxAttempts) {
    $attempt++
    Write-Host "  Checking... ($attempt/$maxAttempts)" -ForegroundColor Gray

    $result = docker compose exec -T postgres pg_isready -U langchain 2>&1

    if ($LASTEXITCODE -eq 0) {
        $ready = $true
        Write-Host "✓ PostgreSQL is ready!" -ForegroundColor Green
    } else {
        Start-Sleep -Seconds 3
    }
}

if (-not $ready) {
    Write-Host "✗ PostgreSQL failed to start" -ForegroundColor Red
    Write-Host "Check logs with: docker compose logs postgres" -ForegroundColor Yellow
    exit 1
}

Write-Host ""

# Ensure NpaxIdentity database exists (init-db.sh only runs on first volume init)
Write-Host "Ensuring NpaxIdentity database exists..." -ForegroundColor Yellow
$createDbResult = "SELECT 'CREATE DATABASE ""NpaxIdentity""' WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = 'NpaxIdentity')\gexec" | docker compose exec -T postgres psql -U langchain -d NpaxChatAssistant 2>&1
if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ NpaxIdentity database ready" -ForegroundColor Green
} else {
    Write-Host "⚠ Could not verify NpaxIdentity database — backend may fail to start" -ForegroundColor Yellow
    Write-Host "  $createDbResult" -ForegroundColor Gray
}

Write-Host ""

# Wait for backend to be ready
Write-Host "Waiting for backend to be ready..." -ForegroundColor Yellow
Start-Sleep -Seconds 20
Write-Host "✓ Backend should be ready" -ForegroundColor Green
Write-Host ""

# Create admin user via API
Write-Host "Creating admin user..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

$body = @{
    userName = "admin"
    email = "aadx@admin.local"
    password = "Admin123!"
    firstName = "admin"
    lastName = "admin"
    createAt = "2026-02-18T02:52:38.545Z"
} | ConvertTo-Json

try {
    $response = Invoke-WebRequest -Uri "http://localhost:8090/api/Auth/CreateAdmin" `
        -Method POST `
        -ContentType "application/json" `
        -Body $body `
        -UseBasicParsing

    if ($response.StatusCode -eq 200) {
        Write-Host "✓ Admin user created successfully" -ForegroundColor Green
    }
} catch {
    if ($_.Exception.Response.StatusCode.value__ -eq 400) {
        Write-Host "⚠ Admin user may already exist" -ForegroundColor Yellow
    } else {
        Write-Host "⚠ Admin user creation returned status: $($_.Exception.Response.StatusCode.value__)" -ForegroundColor Yellow
        Write-Host "You may need to create the admin manually" -ForegroundColor Gray
    }
}

Write-Host ""

# Insert feature flags
Write-Host "Inserting feature flags..." -ForegroundColor Yellow

$featureFlagsSql = @'
INSERT INTO "FeatureFlags" ("Id", "Name", "IsEnabled", "UpdatedAt", "UpdatedBy") VALUES
(7,  'AI Reports',           true,  '2026-03-17T05:37:10.013649Z', 'admin'),
(14, 'Cost Calculator',      false, '2026-03-17T05:37:18.161568Z', 'admin'),
(9,  'Chatbot Testing',      true,  '2026-03-17T05:37:35.682548Z', 'admin'),
(1,  'WebSearch',            true,  '2026-03-13T03:58:43.767094Z', 'admin'),
(8,  'Manage Files',         true,  '2026-03-17T02:56:06.531070Z', 'admin'),
(2,  'Products and Service', true,  '2026-03-17T02:56:10.067938Z', 'admin'),
(3,  'Manage Jobs',          true,  '2026-03-17T02:56:10.459293Z', 'admin'),
(4,  'AI Models',            true,  '2026-03-17T02:56:10.766719Z', 'admin'),
(5,  'Model Costing',        true,  '2026-03-17T02:56:11.389543Z', 'admin'),
(6,  'System Prompt',        true,  '2026-03-17T02:56:11.641690Z', 'admin'),
(10, 'Cost Dashboard',       true,  '2026-03-17T01:48:24.375653Z', 'admin'),
(11, 'Query Logging',        true,  '2026-03-17T01:48:24.954901Z', 'admin'),
(12, 'Document Logging',     true,  '2026-03-17T01:48:25.522862Z', 'admin'),
(13, 'Graphs Report',        true,  '2026-03-17T01:48:26.096218Z', 'admin'),
(15, 'User Feedback',        true,  '2026-03-29T10:16:50.096218Z', 'admin'),
(16, 'User Management',        true,  '2026-03-29T10:17:23.096218Z', 'admin')
ON CONFLICT ("Id") DO NOTHING;
'@

$tempFile = [System.IO.Path]::GetTempFileName()
$featureFlagsSql | Out-File -FilePath $tempFile -Encoding UTF8 -NoNewline
$result = Get-Content $tempFile -Raw | docker compose exec -T postgres psql -U langchain -d NpaxChatAssistant 2>&1
Remove-Item $tempFile -Force

if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Feature flags inserted successfully" -ForegroundColor Green
} else {
    Write-Host "⚠ Feature flags insertion failed — you may need to insert them manually" -ForegroundColor Yellow
    Write-Host "  $result" -ForegroundColor Gray
}

Write-Host ""

# Check service health
Write-Host "Checking service health..." -ForegroundColor Yellow
docker compose ps
Write-Host ""

Write-Host "==============================================================" -ForegroundColor Cyan
Write-Host "  Setup Complete! 🎉" -ForegroundColor Green
Write-Host "==============================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Application is running at:" -ForegroundColor White
Write-Host "  → http://localhost:8090" -ForegroundColor Cyan
Write-Host ""
Write-Host "Admin Panel:" -ForegroundColor White
Write-Host "  → http://localhost:8090/admin/login" -ForegroundColor Cyan
Write-Host ""
Write-Host "Login Credentials:" -ForegroundColor Yellow
Write-Host "  Username: admin" -ForegroundColor White
Write-Host "  Email:    aadx@admin.local" -ForegroundColor White
Write-Host "  Password: Admin123!" -ForegroundColor White
Write-Host ""
Write-Host "Development Access:" -ForegroundColor Yellow
Write-Host "  Swagger API:  http://localhost:5000/swagger" -ForegroundColor White
Write-Host "  Python AI:    http://localhost:8000/docs" -ForegroundColor White
Write-Host "  PostgreSQL:   localhost:6024 (pgAdmin/DBeaver)" -ForegroundColor White
Write-Host ""
Write-Host "Useful Commands:" -ForegroundColor Yellow
Write-Host "  View logs:        docker compose logs -f" -ForegroundColor White
Write-Host "  Stop services:    docker compose down" -ForegroundColor White
Write-Host "  Restart services: docker compose restart" -ForegroundColor White
Write-Host "  View status:      docker compose ps" -ForegroundColor White
Write-Host "  Backend logs:     docker compose logs -f backend" -ForegroundColor White
Write-Host "  Python AI logs:   docker compose logs -f python-ai" -ForegroundColor White
Write-Host ""
Write-Host "⚠  Next Steps:" -ForegroundColor Red
Write-Host "  1. Configure AI provider credentials via admin dashboard" -ForegroundColor White
Write-Host "  2. Upload documents for RAG in the admin panel" -ForegroundColor White
Write-Host "  3. (Optional) Change admin password if needed" -ForegroundColor White
Write-Host ""
