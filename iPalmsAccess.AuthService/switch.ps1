# Switch traffic untuk iPalmsAccess AuthService
# Switch traffic dari Blue ke Green atau sebaliknya dalam microservices architecture

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet("Blue", "Green")]
    [Alias("TargetService")]
    [string]$TargetEnvironment
)

$services = @{
    Blue = @{
        ServiceName = "iPalmsAccess.AuthService.Blue"
        Port = "5101"
        Path = "C:\app\publish\iPalmsAccess.AuthService\blue"
    }
    Green = @{
        ServiceName = "iPalmsAccess.AuthService.Green"
        Port = "5102"
        Path = "C:\app\publish\iPalmsAccess.AuthService\green"
    }
}

$proxySiteName = "iPalmsAccess.AuthService.Proxy"

# Import WebAdministration
Import-Module WebAdministration -ErrorAction Stop

Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host "         iPalmsAccess AUTHSERVICE TRAFFIC SWITCHING            " -ForegroundColor Cyan
Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Switching traffic to $TargetEnvironment..." -ForegroundColor Yellow

# Configure URL Rewrite rules based on target
$targetService = $services[$TargetEnvironment]

if ($TargetEnvironment -eq "Blue") {
    # Enable Blue, disable Green
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='AuthProxyToBlue']" -Name "enabled" -Value "true"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='AuthProxyToGreen']" -Name "enabled" -Value "false"
    Write-Host "Traffic routed to Blue (port 5101)" -ForegroundColor Green
} else {
    # Enable Green, disable Blue
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='AuthProxyToBlue']" -Name "enabled" -Value "false"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='AuthProxyToGreen']" -Name "enabled" -Value "true"
    Write-Host "Traffic routed to Green (port 5102)" -ForegroundColor Green
}

# Test the switch
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5100/api/auth/health" -UseBasicParsing -TimeoutSec 5
    Write-Host "Switch successful! AuthService responding on port 5100" -ForegroundColor Green
    Write-Host "Response: $($response.StatusCode)" -ForegroundColor Cyan
} catch {
    Write-Host "Switch completed but health check failed: $_" -ForegroundColor Yellow
}

Write-Host "AuthService traffic switched to $TargetEnvironment environment" -ForegroundColor Green
