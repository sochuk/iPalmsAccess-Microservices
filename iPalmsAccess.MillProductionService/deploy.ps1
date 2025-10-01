# iPalmsAccess MillProduction Deployment Script
# Deploy dengan Blue/Green strategy untuk microservices architecture

param(
    [string]$SourcePath = ".\_publish"
)

$nssmPath = "C:\Tools\nssm\nssm.exe"
Import-Module WebAdministration -ErrorAction Stop

# Function to replace environment variables in appsettings
function Update-AppSettingsWithSecrets {
    param(
        [string]$TargetPath
    )
    
    Write-Host "Updating appsettings with GitHub Secrets..." -ForegroundColor Yellow
    
    # Validate environment variables
    $envName = $env:ASPNETCORE_ENVIRONMENT
    if ([string]::IsNullOrEmpty($envName)) {
        $envName = "Development"
        Write-Host "ASPNETCORE_ENVIRONMENT not set, defaulting to Development" -ForegroundColor Yellow
    }
    
    Write-Host "Environment: $envName" -ForegroundColor Cyan
    
    # Get environment variables from GitHub Actions
    $dbPassword = if ($envName -eq "Production") { $env:DB_PASSWORD } else { $env:DB_PASSWORD_DEV }
    $jwtSecret = if ($envName -eq "Production") { $env:JWT_SECRET_KEY } else { $env:JWT_SECRET_KEY_DEV }
    $encryptionKey = if ($envName -eq "Production") { $env:ENCRYPTION_KEY } else { $env:ENCRYPTION_KEY_DEV }
    
    # Validate required secrets
    if ([string]::IsNullOrEmpty($dbPassword)) {
        $requiredSecret = if ($envName -eq "Production") { "DB_PASSWORD" } else { "DB_PASSWORD_DEV" }
        Write-Error "Required GitHub secret not found: $requiredSecret"
        throw "Missing required GitHub secret: $requiredSecret"
    }
    
    if ([string]::IsNullOrEmpty($jwtSecret)) {
        $requiredSecret = if ($envName -eq "Production") { "JWT_SECRET_KEY" } else { "JWT_SECRET_KEY_DEV" }
        Write-Error "Required GitHub secret not found: $requiredSecret"
        throw "Missing required GitHub secret: $requiredSecret"
    }
    
    # Default fallback for encryption key if not provided
    if ([string]::IsNullOrEmpty($encryptionKey)) {
        $encryptionKey = "am321pwd"
        Write-Host "Using default encryption key (consider setting ENCRYPTION_KEY secret)" -ForegroundColor Yellow
    }
    
    Write-Host "✅ All required secrets validated" -ForegroundColor Green
    
    # Update appsettings.json
    $appsettingsPath = Join-Path $TargetPath "appsettings.json"
    if (Test-Path $appsettingsPath) {
        $content = Get-Content $appsettingsPath -Raw
        $content = $content -replace '\$\{DB_PASSWORD_DEV\}', $dbPassword
        $content = $content -replace '\$\{JWT_SECRET_KEY_DEV\}', $jwtSecret
        $content = $content -replace '\$\{ENCRYPTION_KEY_DEV\}', $encryptionKey
        Set-Content -Path $appsettingsPath -Value $content
        Write-Host "✅ Updated appsettings.json" -ForegroundColor Green
    }
    
    # Update appsettings.Development.json
    $devSettingsPath = Join-Path $TargetPath "appsettings.Development.json"
    if (Test-Path $devSettingsPath) {
        $content = Get-Content $devSettingsPath -Raw
        $content = $content -replace '\$\{DB_PASSWORD_DEV\}', $dbPassword
        $content = $content -replace '\$\{JWT_SECRET_KEY_DEV\}', $jwtSecret
        $content = $content -replace '\$\{ENCRYPTION_KEY_DEV\}', $encryptionKey
        Set-Content -Path $devSettingsPath -Value $content
        Write-Host "✅ Updated appsettings.Development.json" -ForegroundColor Green
    }
    
    # Update appsettings.Production.json
    $prodSettingsPath = Join-Path $TargetPath "appsettings.Production.json"
    if (Test-Path $prodSettingsPath) {
        $content = Get-Content $prodSettingsPath -Raw
        $content = $content -replace '\$\{DB_PASSWORD\}', $env:DB_PASSWORD
        $content = $content -replace '\$\{JWT_SECRET_KEY\}', $env:JWT_SECRET_KEY
        $content = $content -replace '\$\{ENCRYPTION_KEY\}', $env:ENCRYPTION_KEY
        Set-Content -Path $prodSettingsPath -Value $content
        Write-Host "✅ Updated appsettings.Production.json" -ForegroundColor Green
    }
}

# Service configuration
$serviceConfig = @{
    Blue = @{
        ServiceName = "iPalmsAccess.MillProductionService.Blue"
        Port = 5401
        Path = "C:\app\publish\iPalmsAccess.MillProductionService\blue"
    }
    Green = @{
        ServiceName = "iPalmsAccess.MillProductionService.Green"
        Port = 5402
        Path = "C:\app\publish\iPalmsAccess.MillProductionService\green"
    }
}

# Validate NSSM is available
if (-not (Test-Path $nssmPath)) {
    Write-Host "ERROR: NSSM not found at $nssmPath" -ForegroundColor Red
    exit 1
}

Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host "         iPalmsAccess MILLPRODUCTIONSERVICE BLUE/GREEN DEPLOYMENT        " -ForegroundColor Cyan
Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Detecting active service..." -ForegroundColor Yellow

# Initialize variables with defaults
$activeService = "None"
$inactiveService = "Blue"
$activePort = "None"
$inactivePort = "5401"
$targetPath = "C:\app\publish\iPalmsAccess.MillProductionService\blue"
$targetServiceName = "iPalmsAccess.MillProductionService.Blue"
$activeServiceName = "None"

# Check which service is running
$blueService = Get-Service -Name "iPalmsAccess.MillProductionService.Blue" -ErrorAction SilentlyContinue
$greenService = Get-Service -Name "iPalmsAccess.MillProductionService.Green" -ErrorAction SilentlyContinue

if ($blueService -and $blueService.Status -eq "Running") {
    $activeService = "Blue"
    $inactiveService = "Green"
    $activePort = "5401"
    $inactivePort = "5402"
    $targetPath = "C:\app\publish\iPalmsAccess.MillProductionService\green"
    $targetServiceName = "iPalmsAccess.MillProductionService.Green"
    $activeServiceName = "iPalmsAccess.MillProductionService.Blue"
} elseif ($greenService -and $greenService.Status -eq "Running") {
    $activeService = "Green"
    $inactiveService = "Blue"
    $activePort = "5402"
    $inactivePort = "5401"
    $targetPath = "C:\app\publish\iPalmsAccess.MillProductionService\blue"
    $targetServiceName = "iPalmsAccess.MillProductionService.Blue"
    $activeServiceName = "iPalmsAccess.MillProductionService.Green"
} else {
    Write-Host "No active service detected, deploying to Blue (default)" -ForegroundColor Yellow
}

Write-Host "Active Service: $activeService (port $activePort)" -ForegroundColor Green
Write-Host "Deploying to: $inactiveService (port $inactivePort)" -ForegroundColor Cyan
Write-Host "Target Path: $targetPath" -ForegroundColor Gray
Write-Host ""

# Validate source path
if (-not (Test-Path $SourcePath)) {
    Write-Host "ERROR: Source path not found: $SourcePath" -ForegroundColor Red
    exit 1
}

# Stop target service before file operations
Write-Host "Stopping target service..." -ForegroundColor Yellow
$oldErrorActionPreference = $ErrorActionPreference
$ErrorActionPreference = "SilentlyContinue"
$stopOutput = cmd /c "$nssmPath stop $targetServiceName 2>nul"
$stopExitCode = $LASTEXITCODE
$ErrorActionPreference = $oldErrorActionPreference

if ($stopExitCode -eq 0) {
    Write-Host "Target service stopped successfully" -ForegroundColor Green
} else {
    Write-Host "Target service was not running (this is normal)" -ForegroundColor Yellow
}

# Wait for service to fully stop
Start-Sleep -Seconds 5

# Kill any processes that might be using the target files
Write-Host "Checking for processes using target files..." -ForegroundColor Yellow
$targetPort = if ($targetServiceName -eq "iPalmsAccess.MillProductionService.Blue") { "5401" } else { "5402" }
$processes = netstat -ano | Select-String ":$targetPort " | ForEach-Object {
    $parts = $_.ToString() -split '\s+' | Where-Object { $_ -ne '' }
    if ($parts.Length -ge 5) {
        $processId = $parts[4]
        try {
            $processInfo = Get-Process -Id $processId -ErrorAction SilentlyContinue
            if ($processInfo) {
                Write-Host "  Killing PID $processId ($($processInfo.ProcessName))" -ForegroundColor Red
                Stop-Process -Id $processId -Force -ErrorAction SilentlyContinue
            }
        } catch {
            Write-Host "  Could not kill PID $processId" -ForegroundColor Gray
        }
    }
}

# Wait for processes to clean up
Start-Sleep -Seconds 3

# Create target directory if it doesn't exist
Write-Host "Preparing target directory..." -ForegroundColor Yellow
if (-not (Test-Path $targetPath)) {
    New-Item -ItemType Directory -Path $targetPath -Force | Out-Null
    Write-Host "Created directory: $targetPath" -ForegroundColor Green
}

# Clear existing files in target directory with retry logic
Write-Host "Clearing existing files..." -ForegroundColor Yellow
$retryCount = 0
$maxRetries = 3
$cleared = $false

while ($retryCount -lt $maxRetries -and -not $cleared) {
    try {
        Get-ChildItem -Path $targetPath -Recurse | Remove-Item -Force -Recurse -ErrorAction Stop
        $cleared = $true
        Write-Host "Files cleared successfully" -ForegroundColor Green
    } catch {
        $retryCount++
        Write-Host "Attempt $retryCount failed: $_" -ForegroundColor Yellow
        if ($retryCount -lt $maxRetries) {
            Write-Host "Retrying in 2 seconds..." -ForegroundColor Yellow
            Start-Sleep -Seconds 2
        }
    }
}

if (-not $cleared) {
    Write-Host "ERROR: Could not clear existing files after $maxRetries attempts" -ForegroundColor Red
    Write-Host "Files may be locked by running processes" -ForegroundColor Red
    exit 1
}

# Copy new files
Write-Host "Copying new files..." -ForegroundColor Yellow
Copy-Item -Path "$SourcePath\*" -Destination $targetPath -Recurse -Force
Write-Host "SUCCESS: Files copied successfully" -ForegroundColor Green

# Update appsettings with GitHub Secrets
Update-AppSettingsWithSecrets -TargetPath $targetPath

# Verify appsettings were updated correctly
Write-Host "Verifying appsettings configuration..." -ForegroundColor Yellow
$appsettingsPath = Join-Path $targetPath "appsettings.json"
if (Test-Path $appsettingsPath) {
    $appsettingsContent = Get-Content $appsettingsPath -Raw
    
    # Check if placeholders were replaced
    if ($appsettingsContent -match '\$\{.*\}') {
        Write-Host "WARNING: Some placeholders were not replaced in appsettings.json" -ForegroundColor Yellow
        $placeholders = [regex]::Matches($appsettingsContent, '\$\{([^}]+)\}') | ForEach-Object { $_.Value }
        Write-Host "  Unreplaced placeholders: $($placeholders -join ', ')" -ForegroundColor Yellow
    } else {
        Write-Host " All placeholders successfully replaced in appsettings.json" -ForegroundColor Green
    }
    
    # Verify connection string
    $connectionString = ($appsettingsContent | ConvertFrom-Json).ConnectionStrings.MainDb
    if ($connectionString -and $connectionString -notmatch '\$\{.*\}') {
        Write-Host " Connection string configured correctly" -ForegroundColor Green
    } else {
        Write-Host " Connection string configuration issue" -ForegroundColor Red
    }
}

# Verify deployment files
Write-Host "Verifying deployment..." -ForegroundColor Yellow
$dllPath = "$targetPath\iPalmsAccess.MillProductionService.dll"
$fallbackDllPath = "$targetPath\MillProductionService.dll"

if (Test-Path $dllPath) {
    Write-Host "SUCCESS: iPalmsAccess.MillProductionService.dll found at target location" -ForegroundColor Green
} elseif (Test-Path $fallbackDllPath) {
    Write-Host "SUCCESS: MillProductionService.dll found at target location" -ForegroundColor Green
} else {
    Write-Host "ERROR: Neither iPalmsAccess.MillProductionService.dll nor MillProductionService.dll found at: $targetPath" -ForegroundColor Red
    Write-Host "Directory contents:" -ForegroundColor Yellow
    Get-ChildItem $targetPath -File | ForEach-Object { Write-Host "  $_" -ForegroundColor Gray }
    exit 1
}

# Stop inactive service if running
Write-Host "Stopping inactive service..." -ForegroundColor Yellow
try {
    $serviceStatus = & $nssmPath status $targetServiceName
    if ($serviceStatus -eq "SERVICE_RUNNING") {
        Write-Host "Stopping $targetServiceName..." -ForegroundColor Yellow
        & $nssmPath stop $targetServiceName
        Start-Sleep -Seconds 3
    } elseif ($serviceStatus -eq "SERVICE_PAUSED") {
        Write-Host "Resuming and stopping $targetServiceName..." -ForegroundColor Yellow
        & $nssmPath continue $targetServiceName
        Start-Sleep -Seconds 2
        & $nssmPath stop $targetServiceName
        Start-Sleep -Seconds 3
    } else {
        Write-Host "Service $targetServiceName is not running" -ForegroundColor Green
    }
} catch {
    Write-Host "WARNING: Could not check service status: $_" -ForegroundColor Yellow
}

# Start new service
Write-Host "Starting new service..." -ForegroundColor Yellow
$startResult = & $nssmPath start $targetServiceName
if ($LASTEXITCODE -eq 0) {
    Write-Host "SUCCESS: Service started successfully" -ForegroundColor Green
    
    # Update environment variables for the service
    Write-Host "Updating service environment variables..." -ForegroundColor Cyan
    $servicePort = if ($targetServiceName -eq "iPalmsAccess.MillProductionService.Blue") { "5401" } else { "5402" }
    $envVars = @("ASPNETCORE_URLS=http://localhost:$servicePort", "ASPNETCORE_ENVIRONMENT=$($env:ASPNETCORE_ENVIRONMENT)")
    & $nssmPath set $targetServiceName AppEnvironmentExtra $envVars
    
    Write-Host "Service environment variables updated" -ForegroundColor Green
    
    # Restart service to apply environment changes
    Write-Host "Restarting service to apply environment changes..." -ForegroundColor Cyan
    & $nssmPath restart $targetServiceName
    Start-Sleep -Seconds 8
    
    # Check service diagnostics
    Write-Host "Service diagnostics:" -ForegroundColor Cyan
    $service = Get-Service -Name $targetServiceName -ErrorAction SilentlyContinue
    if ($service) {
        Write-Host "  - Service Status: $($service.Status)" -ForegroundColor White
        
        # Check NSSM service configuration
        $appPath = & $nssmPath get $targetServiceName Application 2>$null
        $appDir = & $nssmPath get $targetServiceName AppDirectory 2>$null
        $appEnv = & $nssmPath get $targetServiceName AppEnvironmentExtra 2>$null
        
        Write-Host "  - Application Path: $appPath" -ForegroundColor White
        Write-Host "  - Working Directory: $appDir" -ForegroundColor White
        Write-Host "  - Environment: $appEnv" -ForegroundColor White
        
        # Setup service logging
        $logDir = "C:\logs\iPalmsAccess\MillProductionService"
        if (-not (Test-Path $logDir)) {
            New-Item -ItemType Directory -Path $logDir -Force | Out-Null
        }
        
        $stdoutLog = "$logDir\$($targetServiceName)-stdout.log"
        $stderrLog = "$logDir\$($targetServiceName)-stderr.log"
        
        & $nssmPath set $targetServiceName AppStdout $stdoutLog
        & $nssmPath set $targetServiceName AppStderr $stderrLog
        & $nssmPath set $targetServiceName AppRotateFiles 1
        & $nssmPath set $targetServiceName AppRotateOnline 1
        & $nssmPath set $targetServiceName AppRotateSeconds 86400
        & $nssmPath set $targetServiceName AppRotateBytes 1048576
        
        Write-Host "  - Service logging configured:" -ForegroundColor Cyan
        Write-Host "    Stdout: $stdoutLog" -ForegroundColor White
        Write-Host "    Stderr: $stderrLog" -ForegroundColor White
    }
    
} else {
    Write-Host "ERROR: Failed to start service" -ForegroundColor Red
    Write-Host "NSSM start result: $startResult" -ForegroundColor Yellow
    exit 1
}

# Health check
Write-Host "Performing health check..." -ForegroundColor Yellow
$targetPort = if ($targetServiceName -eq "iPalmsAccess.MillProductionService.Blue") { "5401" } else { "5402" }
$healthUrl = "http://localhost:$targetPort/api/millproduction/health"

Write-Host "Health check URL: $healthUrl" -ForegroundColor Cyan

$healthPassed = $false
$attempts = 0
$maxAttempts = 12

while (-not $healthPassed -and $attempts -lt $maxAttempts) {
    $attempts++
    try {
        Write-Host "Health check attempt $attempts/$maxAttempts..." -ForegroundColor Cyan
        
        $response = Invoke-WebRequest -Uri $healthUrl -UseBasicParsing -TimeoutSec 10
        if ($response.StatusCode -eq 200) {
            Write-Host "SUCCESS: Health check passed!" -ForegroundColor Green
            Write-Host "Response: $($response.Content)" -ForegroundColor Gray
            $healthPassed = $true
        } else {
            Write-Host "Health check returned status: $($response.StatusCode)" -ForegroundColor Yellow
        }
    } catch {
        Write-Host "Health check failed: $($_.Exception.Message)" -ForegroundColor Yellow
        
        # Show some diagnostics every 4 attempts
        if ($attempts % 4 -eq 0) {
            Write-Host "Diagnostic check..." -ForegroundColor Cyan
            $service = Get-Service -Name $targetServiceName -ErrorAction SilentlyContinue
            Write-Host "  Service Status: $($service.Status)" -ForegroundColor White
            
            # Check if port is listening
            $portCheck = Test-NetConnection -ComputerName localhost -Port $targetPort -InformationLevel Quiet
            Write-Host "  Port $targetPort listening: $portCheck" -ForegroundColor White
        }
    }
    
    if (-not $healthPassed) {
        Start-Sleep -Seconds 5
    }
}

if (-not $healthPassed) {
    Write-Host "ERROR: Health check failed after $maxAttempts attempts" -ForegroundColor Red
    
    # Final diagnostics
    Write-Host "Final diagnostics:" -ForegroundColor Red
    $service = Get-Service -Name $targetServiceName -ErrorAction SilentlyContinue
    Write-Host "  Service Status: $($service.Status)" -ForegroundColor White
    
    # Check logs
    $stdoutPath = & $nssmPath get $targetServiceName AppStdout 2>$null
    $stderrPath = & $nssmPath get $targetServiceName AppStderr 2>$null
    
    if ($stdoutPath -and (Test-Path $stdoutPath)) {
        Write-Host "  Recent stdout log:" -ForegroundColor White
        Get-Content $stdoutPath -Tail 20 | ForEach-Object { Write-Host "    $_" }
    }
    
    if ($stderrPath -and (Test-Path $stderrPath)) {
        Write-Host "  Recent stderr log:" -ForegroundColor White
        Get-Content $stderrPath -Tail 20 | ForEach-Object { Write-Host "    $_" }
    }
    
    exit 1
}

Write-Host ""
Write-Host "=================================================================" -ForegroundColor Green
Write-Host "                   DEPLOYMENT SUCCESSFUL                       " -ForegroundColor Green
Write-Host "=================================================================" -ForegroundColor Green
Write-Host ""
Write-Host "Deployment Summary:" -ForegroundColor Yellow
Write-Host "- Deployed to: $inactiveService environment" -ForegroundColor White
Write-Host "- Service: $targetServiceName" -ForegroundColor White
Write-Host "- Port: $inactivePort" -ForegroundColor White
Write-Host "- Path: $targetPath" -ForegroundColor White
Write-Host "- Status: SUCCESS Running & Healthy" -ForegroundColor Green
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "1. Use switch.ps1 to route traffic to the new deployment" -ForegroundColor White
Write-Host "2. Monitor the service for any issues" -ForegroundColor White
Write-Host "3. Stop the old service once satisfied" -ForegroundColor White
Write-Host ""

# Set environment variable for GitHub Actions
$env:INACTIVE_SERVICE = $inactiveService
Write-Host "Environment variable set: INACTIVE_SERVICE=$inactiveService" -ForegroundColor Gray

# For GitHub Actions, also set the output variable
if ($env:GITHUB_ACTIONS -eq "true") {
    Write-Host "Setting GitHub Actions environment variable..." -ForegroundColor Cyan
    "INACTIVE_SERVICE=$inactiveService" | Out-File -FilePath $env:GITHUB_ENV -Encoding utf8 -Append
    Write-Host " GitHub Actions environment variable set" -ForegroundColor Green
}
