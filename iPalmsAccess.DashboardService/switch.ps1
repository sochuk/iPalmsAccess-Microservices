# Switch traffic untuk iPalmsAccess Dashboard
# Switch traffic dari Blue ke Green atau sebaliknya dalam microservices architecture

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet("Blue", "Green")]
    [Alias("TargetService")]
    [string]$TargetEnvironment
)

$services = @{
    Blue = @{
        ServiceName = "iPalmsAccess.DashboardService.Blue"
        Port = "6201"
        Path = "C:\app\publish\iPalmsAccess.DashboardService\blue"
    }
    Green = @{
        ServiceName = "iPalmsAccess.DashboardService.Green"
        Port = "6202"
        Path = "C:\app\publish\iPalmsAccess.DashboardService\green"
    }
}

$proxySiteName = "iPalmsAccess.DashboardService.Proxy"

# Import WebAdministration
Import-Module WebAdministration -ErrorAction Stop

Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host "         iPalmsAccess DASHBOARDSERVICE TRAFFIC SWITCHING            " -ForegroundColor Cyan
Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Switching traffic to $TargetEnvironment..." -ForegroundColor Yellow

# Configure URL Rewrite rules based on target
$targetService = $services[$TargetEnvironment]

if ($TargetEnvironment -eq "Blue") {
    # Enable Blue, disable Green
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='DashboardServiceProxyToBlue']" -Name "enabled" -Value "true"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='DashboardServiceProxyToGreen']" -Name "enabled" -Value "false"
    Write-Host "Traffic routed to Blue (port 6201)" -ForegroundColor Green
} else {
    # Enable Green, disable Blue
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='DashboardServiceProxyToBlue']" -Name "enabled" -Value "false"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='DashboardServiceProxyToGreen']" -Name "enabled" -Value "true"
    Write-Host "Traffic routed to Green (port 6202)" -ForegroundColor Green
}

# Test the switch
try {
    $response = Invoke-WebRequest -Uri "http://localhost:6200/api/dashboard/health" -UseBasicParsing -TimeoutSec 5
    Write-Host "Switch successful! Dashboard responding on port 6200" -ForegroundColor Green
    Write-Host "Response: $($response.StatusCode)" -ForegroundColor Cyan
} catch {
    Write-Host "Switch completed but health check failed: $_" -ForegroundColor Yellow
}

Write-Host "Dashboard traffic switched to $TargetEnvironment environment" -ForegroundColor Green
