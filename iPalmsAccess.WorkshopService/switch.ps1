# Switch traffic untuk iPalmsAccess Workshop
# Switch traffic dari Blue ke Green atau sebaliknya dalam microservices architecture

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet("Blue", "Green")]
    [Alias("TargetService")]
    [string]$TargetEnvironment
)

$services = @{
    Blue = @{
        ServiceName = "iPalmsAccess.WorkshopService.Blue"
        Port = "6001"
        Path = "C:\app\publish\iPalmsAccess.WorkshopService\blue"
    }
    Green = @{
        ServiceName = "iPalmsAccess.WorkshopService.Green"
        Port = "6002"
        Path = "C:\app\publish\iPalmsAccess.WorkshopService\green"
    }
}

$proxySiteName = "iPalmsAccess.WorkshopService.Proxy"

# Import WebAdministration
Import-Module WebAdministration -ErrorAction Stop

Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host "         iPalmsAccess WORKSHOPSERVICE TRAFFIC SWITCHING            " -ForegroundColor Cyan
Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Switching traffic to $TargetEnvironment..." -ForegroundColor Yellow

# Configure URL Rewrite rules based on target
$targetService = $services[$TargetEnvironment]

if ($TargetEnvironment -eq "Blue") {
    # Enable Blue, disable Green
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='WorkshopServiceProxyToBlue']" -Name "enabled" -Value "true"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='WorkshopServiceProxyToGreen']" -Name "enabled" -Value "false"
    Write-Host "Traffic routed to Blue (port 6001)" -ForegroundColor Green
} else {
    # Enable Green, disable Blue
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='WorkshopServiceProxyToBlue']" -Name "enabled" -Value "false"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='WorkshopServiceProxyToGreen']" -Name "enabled" -Value "true"
    Write-Host "Traffic routed to Green (port 6002)" -ForegroundColor Green
}

# Test the switch
try {
    $response = Invoke-WebRequest -Uri "http://localhost:6000/api/workshop/health" -UseBasicParsing -TimeoutSec 5
    Write-Host "Switch successful! Workshop responding on port 6000" -ForegroundColor Green
    Write-Host "Response: $($response.StatusCode)" -ForegroundColor Cyan
} catch {
    Write-Host "Switch completed but health check failed: $_" -ForegroundColor Yellow
}

Write-Host "Workshop traffic switched to $TargetEnvironment environment" -ForegroundColor Green
