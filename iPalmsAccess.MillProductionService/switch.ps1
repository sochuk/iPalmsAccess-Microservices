# Switch traffic untuk iPalmsAccess MillProduction
# Switch traffic dari Blue ke Green atau sebaliknya dalam microservices architecture

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet("Blue", "Green")]
    [Alias("TargetService")]
    [string]$TargetEnvironment
)

$services = @{
    Blue = @{
        ServiceName = "iPalmsAccess.MillProductionService.Blue"
        Port = "5401"
        Path = "C:\app\publish\iPalmsAccess.MillProductionService\blue"
    }
    Green = @{
        ServiceName = "iPalmsAccess.MillProductionService.Green"
        Port = "5402"
        Path = "C:\app\publish\iPalmsAccess.MillProductionService\green"
    }
}

$proxySiteName = "iPalmsAccess.MillProductionService.Proxy"

# Import WebAdministration
Import-Module WebAdministration -ErrorAction Stop

Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host "         iPalmsAccess MILLPRODUCTIONSERVICE TRAFFIC SWITCHING            " -ForegroundColor Cyan
Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Switching traffic to $TargetEnvironment..." -ForegroundColor Yellow

# Configure URL Rewrite rules based on target
$targetService = $services[$TargetEnvironment]

if ($TargetEnvironment -eq "Blue") {
    # Enable Blue, disable Green
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='MillProductionServiceProxyToBlue']" -Name "enabled" -Value "true"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='MillProductionServiceProxyToGreen']" -Name "enabled" -Value "false"
    Write-Host "Traffic routed to Blue (port 5401)" -ForegroundColor Green
} else {
    # Enable Green, disable Blue
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='MillProductionServiceProxyToBlue']" -Name "enabled" -Value "false"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='MillProductionServiceProxyToGreen']" -Name "enabled" -Value "true"
    Write-Host "Traffic routed to Green (port 5402)" -ForegroundColor Green
}

# Test the switch
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5400/api/millproduction/health" -UseBasicParsing -TimeoutSec 5
    Write-Host "Switch successful! MillProduction responding on port 5400" -ForegroundColor Green
    Write-Host "Response: $($response.StatusCode)" -ForegroundColor Cyan
} catch {
    Write-Host "Switch completed but health check failed: $_" -ForegroundColor Yellow
}

Write-Host "MillProduction traffic switched to $TargetEnvironment environment" -ForegroundColor Green
