# MillProcessing Blue/Green Setup Script
# Initial setup for Blue/Green deployment dengan IIS proxy di port 5300
# Updated for proper microservices architecture

param(
    [switch]$Force,
    [string]$Environment = "Development"
)

# Check admin privileges
if (-NOT ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole] "Administrator")) {
    Write-Error "Jalankan sebagai Administrator"
    exit 1
}

# Import WebAdministration
Import-Module WebAdministration -ErrorAction Stop

# URL Rewrite sudah diinstall oleh setup-infrastructure.ps1
Write-Host "Checking URL Rewrite module..." -ForegroundColor Yellow
$urlRewriteInstalled = $false
try {
    $modules = Get-WebGlobalModule -ErrorAction SilentlyContinue
    if ($modules) {
        $rewriteModule = $modules | Where-Object { $_.Name -eq "RewriteModule" }
        if ($rewriteModule) {
            Write-Host "SUCCESS: URL Rewrite module is installed" -ForegroundColor Green
            $urlRewriteInstalled = $true
        }
    }
} catch {
    Write-Host "ERROR: Cannot check installed modules" -ForegroundColor Red
}

if (-not $urlRewriteInstalled) {
    Write-Host "ERROR: URL Rewrite module not found. Run setup-infrastructure.ps1 first!" -ForegroundColor Red
    exit 1
}

Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host "        iPALMSACCESS MILLPROCESSINGSERVICE BLUE/GREEN SETUP            " -ForegroundColor Cyan
Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host ""

# Enable required IIS features
Write-Host "Enabling required IIS features..." -ForegroundColor Yellow
$features = @(
    "IIS-HttpRedirect",
    "IIS-HttpErrors", 
    "IIS-CustomLogging",
    "IIS-LoggingLibraries",
    "IIS-RequestMonitor",
    "IIS-HttpTracing",
    "IIS-StaticContent",
    "IIS-DefaultDocument",
    "IIS-DirectoryBrowsing",
    "IIS-ApplicationRequestRouting"
)

foreach ($feature in $features) {
    try {
        Enable-WindowsOptionalFeature -Online -FeatureName $feature -All -NoRestart -ErrorAction SilentlyContinue
        Write-Host "Enabled $feature" -ForegroundColor Green
    } catch {
        Write-Host "Could not enable $feature (may already be enabled)" -ForegroundColor Yellow
    }
}

# Install ARR (Application Request Routing) if not available
Write-Host "Checking Application Request Routing..." -ForegroundColor Yellow
try {
    if (Get-Command choco -ErrorAction SilentlyContinue) {
        & choco install iis-arr -y
        Write-Host "ARR installed via Chocolatey" -ForegroundColor Green
    } else {
        Write-Host "ARR installation requires manual setup via Web Platform Installer" -ForegroundColor Yellow
    }
} catch {
    Write-Host "ARR installation failed, continuing..." -ForegroundColor Yellow
}

# Check NSSM
$nssmPath = "C:\Tools\nssm\nssm.exe"
if (-not (Test-Path $nssmPath)) {
    Write-Error "NSSM tidak ditemukan di $nssmPath"
    exit 1
}

# Service configuration
$serviceConfig = @{
    Blue = @{
        ServiceName = "iPalmsAccess.MillProcessingService.Blue"
        Port = 5301
        Path = "C:\app\publish\iPalmsAccess.MillProcessingService\blue"
    }
    Green = @{
        ServiceName = "iPalmsAccess.MillProcessingService.Green"
        Port = 5302
        Path = "C:\app\publish\iPalmsAccess.MillProcessingService\green"
    }
}

$proxyPath = "C:\inetpub\wwwroot\iPalmsAccess.MillProcessingService.Proxy"

# Create directories
Write-Host "Creating deployment directories..." -ForegroundColor Yellow
New-Item -ItemType Directory -Path $serviceConfig.Blue.Path -Force | Out-Null
New-Item -ItemType Directory -Path $serviceConfig.Green.Path -Force | Out-Null
New-Item -ItemType Directory -Path $proxyPath -Force | Out-Null

Write-Host "Blue Path: $($serviceConfig.Blue.Path)" -ForegroundColor Cyan
Write-Host "Green Path: $($serviceConfig.Green.Path)" -ForegroundColor Cyan
Write-Host "Proxy Path: $proxyPath" -ForegroundColor Cyan

# Clean up existing if Force
if ($Force) {
    Write-Host "Force cleanup enabled - removing existing services..." -ForegroundColor Yellow
    & $nssmPath stop $serviceConfig.Blue.ServiceName 2>$null
    & $nssmPath remove $serviceConfig.Blue.ServiceName confirm 2>$null
    & $nssmPath stop $serviceConfig.Green.ServiceName 2>$null
    & $nssmPath remove $serviceConfig.Green.ServiceName confirm 2>$null
    Remove-Website -Name "iPalmsAccess.MillProcessingService.Proxy" -ErrorAction SilentlyContinue
    Remove-WebAppPool -Name "iPalmsAccess.MillProcessingService.Proxy" -ErrorAction SilentlyContinue
}

# Create NSSM services
Write-Host "Creating Windows Services..." -ForegroundColor Yellow

# Blue Service
Write-Host "Creating Blue service: $($serviceConfig.Blue.ServiceName)" -ForegroundColor Cyan
& $nssmPath install $serviceConfig.Blue.ServiceName "dotnet" "`"$($serviceConfig.Blue.Path)\iPalmsAccess.MillProcessingService.dll`""
& $nssmPath set $serviceConfig.Blue.ServiceName AppDirectory "`"$($serviceConfig.Blue.Path)`""
& $nssmPath set $serviceConfig.Blue.ServiceName AppEnvironmentExtra "ASPNETCORE_URLS=http://localhost:$($serviceConfig.Blue.Port)" "ASPNETCORE_ENVIRONMENT=$Environment"
& $nssmPath set $serviceConfig.Blue.ServiceName Start SERVICE_DEMAND_START
& $nssmPath set $serviceConfig.Blue.ServiceName Description "iPalmsAccess MillProcessing Blue Instance - Microservice for MillProcessing"

# Green Service
Write-Host "Creating Green service: $($serviceConfig.Green.ServiceName)" -ForegroundColor Cyan
& $nssmPath install $serviceConfig.Green.ServiceName "dotnet" "`"$($serviceConfig.Green.Path)\iPalmsAccess.MillProcessingService.dll`""
& $nssmPath set $serviceConfig.Green.ServiceName AppDirectory "`"$($serviceConfig.Green.Path)`""
& $nssmPath set $serviceConfig.Green.ServiceName AppEnvironmentExtra "ASPNETCORE_URLS=http://localhost:$($serviceConfig.Green.Port)" "ASPNETCORE_ENVIRONMENT=$Environment"
& $nssmPath set $serviceConfig.Green.ServiceName Start SERVICE_DEMAND_START
& $nssmPath set $serviceConfig.Green.ServiceName Description "iPalmsAccess MillProcessing Green Instance - Microservice for MillProcessing"

# Create IIS App Pool
Write-Host "Creating IIS Application Pool..." -ForegroundColor Yellow
New-WebAppPool -Name "iPalmsAccess.MillProcessingService.Proxy" -Force
Set-ItemProperty -Path "IIS:\AppPools\iPalmsAccess.MillProcessingService.Proxy" -Name "managedRuntimeVersion" -Value ""
Set-ItemProperty -Path "IIS:\AppPools\iPalmsAccess.MillProcessingService.Proxy" -Name "startMode" -Value "AlwaysRunning"
Set-ItemProperty -Path "IIS:\AppPools\iPalmsAccess.MillProcessingService.Proxy" -Name "processModel.identityType" -Value "ApplicationPoolIdentity"

# Create web.config for proxy with correct routing
$bluePort = $serviceConfig.Blue.Port
$greenPort = $serviceConfig.Green.Port

$webConfig = @"
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <system.webServer>
    <rewrite>
      <rules>
        <rule name="MillProcessingServiceProxyToBlue" enabled="true" stopProcessing="true">
          <match url="(.*)" />
          <conditions>
            <add input="{REQUEST_FILENAME}" matchType="IsFile" negate="true" />
            <add input="{REQUEST_FILENAME}" matchType="IsDirectory" negate="true" />
          </conditions>
          <action type="Rewrite" url="http://localhost:$bluePort/{R:1}" />
        </rule>
        <rule name="MillProcessingServiceProxyToGreen" enabled="false" stopProcessing="true">
          <match url="(.*)" />
          <conditions>
            <add input="{REQUEST_FILENAME}" matchType="IsFile" negate="true" />
            <add input="{REQUEST_FILENAME}" matchType="IsDirectory" negate="true" />
          </conditions>
          <action type="Rewrite" url="http://localhost:$greenPort/{R:1}" />
        </rule>
      </rules>
    </rewrite>
    <security>
      <requestFiltering>
        <verbs>
          <add verb="*" allowed="true" />
        </verbs>
      </requestFiltering>
    </security>
    <defaultDocument>
      <files>
        <clear />
        <add value="index.html" />
      </files>
    </defaultDocument>
    <httpProtocol>
      <customHeaders>
        <add name="X-Proxy-Service" value="iPalmsAccess.MillProcessingService.Proxy" />
      </customHeaders>
    </httpProtocol>
  </system.webServer>
</configuration>
"@

$webConfig | Out-File -FilePath "$proxyPath\web.config" -Encoding UTF8 -Force

# Create a service info page
Write-Host "Creating service info page..." -ForegroundColor Yellow
$indexHtml = @"
<!DOCTYPE html>
<html>
<head>
    <title>iPalmsAccess MillProcessing Proxy</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 40px; }
        .container { max-width: 800px; margin: 0 auto; }
        .status { padding: 20px; border: 1px solid #ddd; border-radius: 5px; margin: 20px 0; }
        .healthy { background-color: #d4edda; border-color: #c3e6cb; }
        .info { background-color: #d1ecf1; border-color: #bee5eb; }
        .code { background-color: #f8f9fa; padding: 10px; border-radius: 3px; font-family: monospace; }
    </style>
</head>
<body>
    <div class="container">
        <h1>iPalmsAccess MillProcessing Proxy</h1>
        
        <div class="status info">
            <h3>Service Information</h3>
            <p><strong>Service:</strong> MillProcessing Microservice</p>
            <p><strong>Architecture:</strong> Blue/Green Deployment with Zero Downtime</p>
            <p><strong>External Port:</strong> 5300</p>
            <p><strong>Internal Ports:</strong> Blue (5301), Green (5302)</p>
            <p><strong>Access:</strong> Via ApiGateway at http://localhost:5000/api/millprocessing</p>
        </div>
        
        <div class="status healthy">
            <h3>Health Check Endpoints</h3>
            <div class="code">
                GET /api/millprocessing/health - Basic health status<br>
                GET /api/millprocessing/health/detailed - Comprehensive health info<br>
                GET /api/millprocessing/health/readiness - Deployment readiness check<br>
                GET /api/millprocessing/health/liveness - Service liveness check<br>
                GET /api/millprocessing/health/status - Service status information
            </div>
        </div>
        
        <div class="status info">
            <h3>API Documentation</h3>
            <p><strong>Swagger UI:</strong> <a href="/swagger">/swagger</a></p>
            <p><strong>OpenAPI Spec:</strong> <a href="/swagger/v1/swagger.json">/swagger/v1/swagger.json</a></p>
        </div>
        
        <p><small>Current Time: <span id="time"></span></small></p>
    </div>
    
    <script>
        document.getElementById('time').textContent = new Date().toLocaleString();
        
        // Auto-redirect API calls to avoid serving HTML for API endpoints
        if (window.location.pathname.startsWith('/api/') || 
            window.location.pathname.startsWith('/swagger') ||
            window.location.pathname.startsWith('/health')) {
            // Let the proxy handle it
            return;
        }
    </script>
</body>
</html>
"@

$indexHtml | Out-File -FilePath "$proxyPath\index.html" -Encoding UTF8 -Force

# Create IIS Website
Write-Host "Creating IIS Proxy Website..." -ForegroundColor Yellow
New-Website -Name "iPalmsAccess.MillProcessingService.Proxy" -Port 5300 -PhysicalPath $proxyPath -ApplicationPool "iPalmsAccess.MillProcessingService.Proxy" -Force

# Verify URL Rewrite is working
Write-Host "Verifying URL Rewrite installation..." -ForegroundColor Yellow
try {
    $rewriteModules = Get-WebGlobalModule | Where-Object { $_.Name -eq "RewriteModule" }
    if ($rewriteModules) {
        Write-Host "URL Rewrite module is properly installed" -ForegroundColor Green
    } else {
        Write-Host "URL Rewrite module is NOT installed - proxy will not work!" -ForegroundColor Red
    }
} catch {
    Write-Host "Could not verify URL Rewrite installation: $_" -ForegroundColor Yellow
}

# Enable ARR proxy functionality
Write-Host "Configuring ARR proxy..." -ForegroundColor Yellow
try {
    # Enable proxy in ARR
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST" -Filter "system.webServer/proxy" -Name "enabled" -Value "True" -ErrorAction SilentlyContinue
    Write-Host "ARR proxy enabled" -ForegroundColor Green
} catch {
    Write-Host "Could not enable ARR proxy: $_" -ForegroundColor Yellow
}

# Restart IIS to apply changes
Write-Host "Restarting IIS..." -ForegroundColor Yellow
& iisreset
Start-Sleep -Seconds 5

# Start Blue service initially (only if application files exist)
Write-Host "Checking if application files exist..." -ForegroundColor Yellow
$mainDll = Join-Path $serviceConfig.Blue.Path "iPalmsAccess.MillProcessingService.dll"
if (Test-Path $mainDll) {
    Write-Host "Application files found, starting Blue service..." -ForegroundColor Yellow
    & $nssmPath start $serviceConfig.Blue.ServiceName
    
    # Wait for service to fully start
    Write-Host "Waiting for service to start..." -ForegroundColor Yellow
    $serviceStartTimeout = 30
    $startTime = Get-Date
    do {
        Start-Sleep -Seconds 2
        $serviceStatus = & $nssmPath status $serviceConfig.Blue.ServiceName
        $elapsed = ((Get-Date) - $startTime).TotalSeconds
        Write-Host "Service status: $serviceStatus (elapsed: $([math]::Round($elapsed))s)" -ForegroundColor Yellow
    } while ($serviceStatus -ne "SERVICE_RUNNING" -and $elapsed -lt $serviceStartTimeout)
    
    if ($serviceStatus -eq "SERVICE_RUNNING") {
        Write-Host "Service started successfully!" -ForegroundColor Green
    } else {
        Write-Host "Service failed to start properly. Status: $serviceStatus" -ForegroundColor Red
        Write-Host "This is expected if application files are not deployed yet" -ForegroundColor Yellow
    }
} else {
    Write-Host "Application files not found at: $mainDll" -ForegroundColor Yellow
    Write-Host "Service created but not started. Deploy application files first." -ForegroundColor Yellow
    Write-Host "Use: dotnet publish -c Release -o _publish" -ForegroundColor Cyan
    Write-Host "Then copy files to: $($serviceConfig.Blue.Path)" -ForegroundColor Cyan
}

# Test proxy health only if service is running
if ($serviceStatus -eq "SERVICE_RUNNING") {
    Write-Host "Testing proxy health..." -ForegroundColor Yellow
    $maxRetries = 3
    $retryCount = 0

    while ($retryCount -lt $maxRetries) {
        try {
            Write-Host "Attempting proxy health check (attempt $($retryCount + 1)/$maxRetries)..." -ForegroundColor Yellow
            
            # Test direct MillProcessing first
            $directResponse = Invoke-WebRequest -Uri "http://localhost:$($serviceConfig.Blue.Port)/api/millprocessing/health" -UseBasicParsing -TimeoutSec 10 -ErrorAction Stop
            Write-Host "Direct MillProcessing Health: $($directResponse.StatusCode)" -ForegroundColor Green
            
            # Test through proxy
            $proxyResponse = Invoke-WebRequest -Uri "http://localhost:5300/api/millprocessing/health" -UseBasicParsing -TimeoutSec 10 -ErrorAction Stop
            Write-Host "Proxy Health: $($proxyResponse.StatusCode)" -ForegroundColor Green
            break
        } catch {
            $retryCount++
            Write-Host "Health check failed (attempt $retryCount): $_" -ForegroundColor Yellow
            if ($retryCount -lt $maxRetries) {
                Write-Host "Retrying in 5 seconds..." -ForegroundColor Yellow
                Start-Sleep -Seconds 5
            }
        }
    }

    if ($retryCount -eq $maxRetries) {
        Write-Host "Proxy health check failed after $maxRetries attempts" -ForegroundColor Red
        Write-Host "Manual verification required" -ForegroundColor Yellow
    } else {
        Write-Host "Proxy health check successful!" -ForegroundColor Green
    }
} else {
    Write-Host "Skipping health check - service is not running" -ForegroundColor Yellow
}

Write-Host "MillProcessing Blue/Green setup completed!" -ForegroundColor Green
Write-Host "MillProcessing available at: http://localhost:5300" -ForegroundColor Cyan
Write-Host "Blue: $($serviceConfig.Blue.ServiceName) (port $($serviceConfig.Blue.Port)) - ACTIVE" -ForegroundColor Green
Write-Host "Green: $($serviceConfig.Green.ServiceName) (port $($serviceConfig.Green.Port)) - INACTIVE" -ForegroundColor Gray
