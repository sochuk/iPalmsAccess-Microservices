# Switch traffic untuk iPalmsAccess Payroll
# Switch traffic dari Blue ke Green atau sebaliknya dalam microservices architecture

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet("Blue", "Green")]
    [Alias("TargetService")]
    [string]$TargetEnvironment
)

$services = @{
    Blue = @{
        ServiceName = "iPalmsAccess.PayrollService.Blue"
        Port = "5701"
        Path = "C:\app\publish\iPalmsAccess.PayrollService\blue"
    }
    Green = @{
        ServiceName = "iPalmsAccess.PayrollService.Green"
        Port = "5702"
        Path = "C:\app\publish\iPalmsAccess.PayrollService\green"
    }
}

$proxySiteName = "iPalmsAccess.PayrollService.Proxy"

# Import WebAdministration
Import-Module WebAdministration -ErrorAction Stop

Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host "         iPalmsAccess PAYROLLSERVICE TRAFFIC SWITCHING            " -ForegroundColor Cyan
Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Switching traffic to $TargetEnvironment..." -ForegroundColor Yellow

# Configure URL Rewrite rules based on target
$targetService = $services[$TargetEnvironment]

if ($TargetEnvironment -eq "Blue") {
    # Enable Blue, disable Green
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='PayrollServiceProxyToBlue']" -Name "enabled" -Value "true"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='PayrollServiceProxyToGreen']" -Name "enabled" -Value "false"
    Write-Host "Traffic routed to Blue (port 5701)" -ForegroundColor Green
} else {
    # Enable Green, disable Blue
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='PayrollServiceProxyToBlue']" -Name "enabled" -Value "false"
    Set-WebConfigurationProperty -PSPath "MACHINE/WEBROOT/APPHOST/$proxySiteName" -Filter "system.webServer/rewrite/rules/rule[@name='PayrollServiceProxyToGreen']" -Name "enabled" -Value "true"
    Write-Host "Traffic routed to Green (port 5702)" -ForegroundColor Green
}

# Test the switch
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5700/api/payroll/health" -UseBasicParsing -TimeoutSec 5
    Write-Host "Switch successful! Payroll responding on port 5700" -ForegroundColor Green
    Write-Host "Response: $($response.StatusCode)" -ForegroundColor Cyan
} catch {
    Write-Host "Switch completed but health check failed: $_" -ForegroundColor Yellow
}

Write-Host "Payroll traffic switched to $TargetEnvironment environment" -ForegroundColor Green
