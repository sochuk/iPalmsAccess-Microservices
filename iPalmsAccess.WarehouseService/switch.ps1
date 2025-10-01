# Switch traffic untuk iPalmsAccess Warehouse
# Switch traffic dari Blue ke Green atau sebaliknya dalam microservices architecture

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet("Blue", "Green")]
    [Alias("TargetService")]
    [string]$TargetEnvironment
)

$services = @{
    Blue = @{
        ServiceName = "iPalmsAccess.WarehouseService.Blue"
        Port = "5901"
        Path = "C:\app\publish\iPalmsAccess.WarehouseService\blue"
    }
    Green = @{
        ServiceName = "iPalmsAccess.WarehouseService.Green"
        Port = "5902"
        Path = "C:\app\publish\iPalmsAccess.WarehouseService\green"
    }
}

$proxySiteName = "iPalmsAccess.WarehouseService.Proxy"

# Import WebAdministration
Import-Module WebAdministration -ErrorAction Stop

Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host "         iPalmsAccess WAREHOUSESERVICE TRAFFIC SWITCHING            " -ForegroundColor Cyan
Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Switching traffic to $TargetEnvironment..." -ForegroundColor Yellow

# Configure URL Rewrite rules based on target
$targetService = $services[$TargetEnvironment]

if ($TargetEnvironment -eq "Blue") {
    # Enable Blue, disable Green
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='WarehouseServiceProxyToBlue']" -Name "enabled" -Value "true"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='WarehouseServiceProxyToGreen']" -Name "enabled" -Value "false"
    Write-Host "Traffic routed to Blue (port 5901)" -ForegroundColor Green
} else {
    # Enable Green, disable Blue
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='WarehouseServiceProxyToBlue']" -Name "enabled" -Value "false"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='WarehouseServiceProxyToGreen']" -Name "enabled" -Value "true"
    Write-Host "Traffic routed to Green (port 5902)" -ForegroundColor Green
}

# Test the switch
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5900/api/warehouse/health" -UseBasicParsing -TimeoutSec 5
    Write-Host "Switch successful! Warehouse responding on port 5900" -ForegroundColor Green
    Write-Host "Response: $($response.StatusCode)" -ForegroundColor Cyan
} catch {
    Write-Host "Switch completed but health check failed: $_" -ForegroundColor Yellow
}

Write-Host "Warehouse traffic switched to $TargetEnvironment environment" -ForegroundColor Green
