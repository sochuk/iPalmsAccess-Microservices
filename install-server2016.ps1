# Complete Windows Server 2016 Setup Script for iPalmsAccess
# Run as Administrator

Write-Host "=================================================================" -ForegroundColor Green
Write-Host "         iPalmsAccess Windows Server 2016 Installation          " -ForegroundColor Green  
Write-Host "=================================================================" -ForegroundColor Green
Write-Host ""

# Check if running as administrator
if (-NOT ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole] "Administrator")) {
    Write-Host "ERROR: This script must be run as Administrator!" -ForegroundColor Red
    Write-Host "Please right-click PowerShell and select 'Run as Administrator'" -ForegroundColor Yellow
    exit 1
}

Write-Host "Starting Windows Server 2016 Setup for iPalmsAccess..." -ForegroundColor Green
Write-Host ""

# Enable TLS 1.2 for all downloads
Write-Host "Configuring TLS 1.2..." -ForegroundColor Yellow
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor [System.Net.SecurityProtocolType]::Tls12

# Make TLS 1.2 permanent
New-ItemProperty -Path "HKLM:\SOFTWARE\Microsoft\.NETFramework\v4.0.30319" -Name "SchUseStrongCrypto" -Value 1 -PropertyType DWORD -Force -ErrorAction SilentlyContinue
New-ItemProperty -Path "HKLM:\SOFTWARE\Wow6432Node\Microsoft\.NETFramework\v4.0.30319" -Name "SchUseStrongCrypto" -Value 1 -PropertyType DWORD -Force -ErrorAction SilentlyContinue

# 1. Install IIS Features
Write-Host "Installing IIS and required features..." -ForegroundColor Yellow
$iisFeatures = @(
    "IIS-WebServerRole", "IIS-WebServer", "IIS-CommonHttpFeatures", "IIS-HttpErrors",
    "IIS-HttpRedirect", "IIS-ApplicationDevelopment", "IIS-NetFxExtensibility45",
    "IIS-HealthAndDiagnostics", "IIS-HttpLogging", "IIS-Security", "IIS-RequestFiltering",
    "IIS-Performance", "IIS-WebServerManagementTools", "IIS-ManagementConsole",
    "IIS-IIS6ManagementCompatibility", "IIS-Metabase"
)

foreach ($feature in $iisFeatures) {
    Write-Host "  Installing $feature..." -ForegroundColor Gray
    Enable-WindowsOptionalFeature -Online -FeatureName $feature -All -NoRestart | Out-Null
}
Write-Host "✅ IIS features installed successfully" -ForegroundColor Green

# # 2. Configure Firewall
# Write-Host "Configuring Windows Firewall..." -ForegroundColor Yellow
# $firewallRules = @(
#     @{Name="iPalmsAccess - API Gateway"; Port=5000},
#     @{Name="iPalmsAccess - AuthService"; Port=5100},
#     @{Name="iPalmsAccess - Blue Gateway"; Port=5001},
#     @{Name="iPalmsAccess - Green Gateway"; Port=5002},
#     @{Name="iPalmsAccess - Blue AuthService"; Port=5003},
#     @{Name="iPalmsAccess - Green AuthService"; Port=5004},
#     @{Name="HTTP Traffic"; Port=80},
#     @{Name="HTTPS Traffic"; Port=443}
# )

# foreach ($rule in $firewallRules) {
#     Write-Host "  Adding firewall rule for port $($rule.Port)..." -ForegroundColor Gray
#     New-NetFirewallRule -DisplayName $rule.Name -Direction Inbound -Protocol TCP -LocalPort $rule.Port -Action Allow -ErrorAction SilentlyContinue | Out-Null
# }
# Write-Host "✅ Firewall rules configured successfully" -ForegroundColor Green

# 3. Install .NET 8.0
Write-Host "Installing .NET 8.0 SDK..." -ForegroundColor Yellow
$dotnetUrl = "https://builds.dotnet.microsoft.com/dotnet/Sdk/8.0.412/dotnet-sdk-8.0.412-win-x64.exe"
$dotnetInstaller = "$env:TEMP\dotnet-sdk-8.0.412-win-x64.exe"

try {
    Invoke-WebRequest -Uri $dotnetUrl -OutFile $dotnetInstaller
    Start-Process -FilePath $dotnetInstaller -ArgumentList "/quiet" -Wait
    
    # Verify installation
    $dotnetVersion = & dotnet --version 2>$null
    if ($dotnetVersion) {
        Write-Host "✅ .NET 8.0 SDK installed successfully (version: $dotnetVersion)" -ForegroundColor Green
    } else {
        Write-Host "⚠️ .NET 8.0 SDK installation may have failed" -ForegroundColor Yellow
    }
} catch {
    Write-Host "❌ Failed to install .NET 8.0 SDK: $($_.Exception.Message)" -ForegroundColor Red
}

# 4. Install URL Rewrite Module
Write-Host "Installing URL Rewrite Module..." -ForegroundColor Yellow
$urlRewriteUrl = "https://download.microsoft.com/download/1/2/8/128E2E22-C1B9-44A4-BE2A-5859ED1D4592/rewrite_amd64_en-US.msi"
$rewriteInstaller = "$env:TEMP\rewrite_amd64_en-US.msi"

try {
    Invoke-WebRequest -Uri $urlRewriteUrl -OutFile $rewriteInstaller
    Start-Process -FilePath "msiexec.exe" -ArgumentList "/i $rewriteInstaller /quiet" -Wait
    Write-Host "✅ URL Rewrite Module installed successfully" -ForegroundColor Green
} catch {
    Write-Host "❌ Failed to install URL Rewrite Module: $($_.Exception.Message)" -ForegroundColor Red
}

# 5. Install ARR
Write-Host "Installing Application Request Routing..." -ForegroundColor Yellow
$arrUrl = "https://download.microsoft.com/download/E/9/8/E9849D6A-020E-47E4-9FD0-A023E99B54EB/requestRouter_amd64.msi"
$arrInstaller = "$env:TEMP\requestRouter_amd64.msi"

try {
    Invoke-WebRequest -Uri $arrUrl -OutFile $arrInstaller
    Start-Process -FilePath "msiexec.exe" -ArgumentList "/i $arrInstaller /quiet" -Wait
    Write-Host "✅ Application Request Routing installed successfully" -ForegroundColor Green
} catch {
    Write-Host "❌ Failed to install Application Request Routing: $($_.Exception.Message)" -ForegroundColor Red
}

# 6. Install NSSM
Write-Host "Installing NSSM..." -ForegroundColor Yellow
$nssmUrl = "https://nssm.cc/release/nssm-2.24.zip"
$nssmZip = "$env:TEMP\nssm-2.24.zip"

try {
    Invoke-WebRequest -Uri $nssmUrl -OutFile $nssmZip
    Expand-Archive -Path $nssmZip -DestinationPath "$env:TEMP\nssm" -Force
    
    # Create Tools directory and copy NSSM
    New-Item -ItemType Directory -Path "C:\Tools\nssm" -Force | Out-Null
    Copy-Item -Path "$env:TEMP\nssm\nssm-2.24\win64\nssm.exe" -Destination "C:\Tools\nssm\nssm.exe" -Force
    
    # Add to PATH
    $currentPath = [Environment]::GetEnvironmentVariable("PATH", [EnvironmentVariableTarget]::Machine)
    if ($currentPath -notlike "*C:\Tools\nssm*") {
        $newPath = $currentPath + ";C:\Tools\nssm"
        [Environment]::SetEnvironmentVariable("PATH", $newPath, [EnvironmentVariableTarget]::Machine)
    }
    
    # Verify installation
    $nssmVersion = & "C:\Tools\nssm\nssm.exe" version 2>$null
    if ($nssmVersion) {
        Write-Host "✅ NSSM installed successfully" -ForegroundColor Green
    } else {
        Write-Host "⚠️ NSSM installation may have failed" -ForegroundColor Yellow
    }
} catch {
    Write-Host "❌ Failed to install NSSM: $($_.Exception.Message)" -ForegroundColor Red
}

# 7. Install Git
Write-Host "Installing Git..." -ForegroundColor Yellow
$gitUrl = "https://github.com/git-for-windows/git/releases/download/v2.41.0.windows.3/Git-2.41.0.3-64-bit.exe"
$gitInstaller = "$env:TEMP\Git-2.41.0.3-64-bit.exe"

try {
    Invoke-WebRequest -Uri $gitUrl -OutFile $gitInstaller
    Start-Process -FilePath $gitInstaller -ArgumentList "/SILENT" -Wait
    
    # Verify installation
    $gitVersion = & git --version 2>$null
    if ($gitVersion) {
        Write-Host "✅ Git installed successfully ($gitVersion)" -ForegroundColor Green
    } else {
        Write-Host "⚠️ Git installation may have failed" -ForegroundColor Yellow
    }
} catch {
    Write-Host "❌ Failed to install Git: $($_.Exception.Message)" -ForegroundColor Red
}

# 8. Configure PowerShell
Write-Host "Configuring PowerShell..." -ForegroundColor Yellow
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope LocalMachine -Force
Write-Host "✅ PowerShell execution policy configured" -ForegroundColor Green

# 9. Create deployment directories
Write-Host "Creating deployment directories..." -ForegroundColor Yellow
$deploymentDirs = @(
    "C:\app\publish\iPalmsAccess.ApiGateway\blue",
    "C:\app\publish\iPalmsAccess.ApiGateway\green",
    "C:\app\publish\iPalmsAccess.AuthService\blue",
    "C:\app\publish\iPalmsAccess.AuthService\green",
    "C:\app\publish\iPalmsAccess.MillReceivingService\blue",
    "C:\app\publish\iPalmsAccess.MillReceivingService\green",
    "C:\app\publish\iPalmsAccess.MillProcessingService\blue",
    "C:\app\publish\iPalmsAccess.MillProcessingService\green",
    "C:\app\publish\iPalmsAccess.MillProductionService\green",
    "C:\app\publish\iPalmsAccess.MillProductionService\blue",
    "C:\app\publish\iPalmsAccess.MillQCService\green",
    "C:\app\publish\iPalmsAccess.MillQCService\blue",
    "C:\app\publish\iPalmsAccess.EstOperationService\green",
    "C:\app\publish\iPalmsAccess.EstOperationService\blue",
    "C:\app\publish\iPalmsAccess.PayrollService\green",
    "C:\app\publish\iPalmsAccess.PayrollService\blue",
    "C:\app\publish\iPalmsAccess.AttendanceService\green",
    "C:\app\publish\iPalmsAccess.AttendanceService\blue",
    "C:\app\publish\iPalmsAccess.WarehouseService\green",
    "C:\app\publish\iPalmsAccess.WarehouseService\blue",
    "C:\app\publish\iPalmsAccess.WorkshopService\green",
    "C:\app\publish\iPalmsAccess.WorkshopService\blue",
    "C:\app\publish\iPalmsAccess.LedgerService\green",
    "C:\app\publish\iPalmsAccess.LedgerService\blue",
    "C:\app\publish\iPalmsAccess.DashboardService\green",
    "C:\app\publish\iPalmsAccess.DashboardService\blue",
    "C:\app\publish\iPalmsAccess.MasterDataService\green",
    "C:\app\publish\iPalmsAccess.MasterDataService\blue",
    "C:\logs\iPalmsAccess\ApiGateway",
    "C:\logs\iPalmsAccess\AuthService",
    "C:\logs\iPalmsAccess\MillReceivingService",
    "C:\logs\iPalmsAccess\MillProcessingService",
    "C:\logs\iPalmsAccess\MillQCService",
    "C:\logs\iPalmsAccess\EstOperationService",
    "C:\logs\iPalmsAccess\PayrollService",
    "C:\logs\iPalmsAccess\AttendanceService",
    "C:\logs\iPalmsAccess\WarehouseService",
    "C:\logs\iPalmsAccess\WorkshopService",
    "C:\logs\iPalmsAccess\LedgerService",
    "C:\logs\iPalmsAccess\DashboardService",
    "C:\logs\iPalmsAccess\MasterDataService"
)

foreach ($dir in $deploymentDirs) {
    New-Item -ItemType Directory -Path $dir -Force | Out-Null
    Write-Host "  Created: $dir" -ForegroundColor Gray
}
Write-Host "✅ Deployment directories created" -ForegroundColor Green

# 10. Restart IIS
Write-Host "Restarting IIS..." -ForegroundColor Yellow
iisreset | Out-Null
Write-Host "✅ IIS restarted successfully" -ForegroundColor Green

Write-Host ""
Write-Host "=================================================================" -ForegroundColor Green
Write-Host "                    INSTALLATION COMPLETED                       " -ForegroundColor Green
Write-Host "=================================================================" -ForegroundColor Green
Write-Host ""
Write-Host "✅ All components installed successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "1. Restart the server to ensure all components are loaded" -ForegroundColor White
Write-Host "2. Clone the repository: git clone https://github.com/your-repo/iPalmsAccess.git" -ForegroundColor White
Write-Host "3. Navigate to the project directory: cd iPalmsAccess" -ForegroundColor White
Write-Host "4. Run the infrastructure setup: .\setup-infrastructure.ps1" -ForegroundColor White
Write-Host "5. Configure GitHub Actions runner (see README.md)" -ForegroundColor White
Write-Host ""
Write-Host "To restart the server now, run: Restart-Computer -Force" -ForegroundColor Cyan
Write-Host ""
Write-Host "For troubleshooting, check the Windows Server 2016 section in README.md" -ForegroundColor Gray
