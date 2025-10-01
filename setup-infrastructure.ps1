# One-time Setup Script untuk GitHub Actions Deployment
# Jalankan sekali untuk setup infrastruktur dan semua services

param(
    [switch]$Force,
    [string]$Environment = "Development"
)

# Check admin privileges
if (-NOT ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole] "Administrator")) {
    Write-Error "Jalankan sebagai Administrator"
    exit 1
}

Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host "        ONE-TIME SETUP UNTUK GITHUB ACTIONS DEPLOYMENT        " -ForegroundColor Cyan
Write-Host "=================================================================" -ForegroundColor Cyan
Write-Host ""

$currentDir = $PWD.Path
Write-Host "Current directory: $currentDir" -ForegroundColor Gray
Write-Host ""

# STEP 1: Install global dependencies
Write-Host "STEP 1: Installing global dependencies..." -ForegroundColor Yellow
try {
    # Import WebAdministration
    Import-Module WebAdministration -ErrorAction Stop
    
    # Check if URL Rewrite is installed
    $urlRewriteInstalled = $false
    try {
        $modules = Get-WebGlobalModule -ErrorAction SilentlyContinue
        if ($modules) {
            $rewriteModule = $modules | Where-Object { $_.Name -eq "RewriteModule" }
            if ($rewriteModule) {
                Write-Host "URL Rewrite module is already installed" -ForegroundColor Green
                $urlRewriteInstalled = $true
            }
        }
    } catch {
        Write-Host "Cannot check installed modules, will attempt installation" -ForegroundColor Yellow
    }
    
    if (-not $urlRewriteInstalled) {
        Write-Host "Installing URL Rewrite module..." -ForegroundColor Yellow
        try {
            # Try using Chocolatey first
            if (Get-Command choco -ErrorAction SilentlyContinue) {
                & choco install urlrewrite -y
                Write-Host "URL Rewrite installed via Chocolatey" -ForegroundColor Green
            } else {
                # Download and install directly
                $downloadUrl = "https://download.microsoft.com/download/1/2/8/128E2E22-C1B9-44A4-BE2A-5859ED1D4592/rewrite_amd64_en-US.msi"
                $downloadPath = "$env:TEMP\urlrewrite_amd64.msi"
                
                Write-Host "Downloading URL Rewrite module..." -ForegroundColor Yellow
                Invoke-WebRequest -Uri $downloadUrl -OutFile $downloadPath -UseBasicParsing
                
                Write-Host "Installing URL Rewrite module..." -ForegroundColor Yellow
                Start-Process -FilePath "msiexec.exe" -ArgumentList "/i", $downloadPath, "/quiet" -Wait
                
                Remove-Item $downloadPath -Force -ErrorAction SilentlyContinue
                Write-Host "URL Rewrite module installed" -ForegroundColor Green
            }
        } catch {
            Write-Host "Failed to install URL Rewrite module: $_" -ForegroundColor Red
            Write-Host "Continuing with setup..." -ForegroundColor Yellow
        }
    }
    
    # Check if ARR is installed
    $arrInstalled = $false
    try {
        $arrModule = Get-WebGlobalModule | Where-Object { $_.Name -eq "ApplicationRequestRouting" }
        if ($arrModule) {
            Write-Host "Application Request Routing (ARR) is already installed" -ForegroundColor Green
            $arrInstalled = $true
        }
    } catch {
        Write-Host "Cannot check ARR installation, will attempt installation" -ForegroundColor Yellow
    }
    
    if (-not $arrInstalled) {
        Write-Host "Installing Application Request Routing (ARR)..." -ForegroundColor Yellow
        try {
            if (Get-Command choco -ErrorAction SilentlyContinue) {
                & choco install iis-arr -y
                Write-Host "ARR installed via Chocolatey" -ForegroundColor Green
            } else {
                Write-Host "Please install ARR manually from: https://www.iis.net/downloads/microsoft/application-request-routing" -ForegroundColor Yellow
            }
        } catch {
            Write-Host "Failed to install ARR: $_" -ForegroundColor Red
            Write-Host "Please install ARR manually" -ForegroundColor Yellow
        }
    }
    
    # Install NSSM if not available
    if (-not (Get-Command nssm -ErrorAction SilentlyContinue)) {
        Write-Host "Installing NSSM..." -ForegroundColor Yellow
        try {
            if (Get-Command choco -ErrorAction SilentlyContinue) {
                & choco install nssm -y
                Write-Host "NSSM installed via Chocolatey" -ForegroundColor Green
            } else {
                Write-Host "Please install NSSM manually from: https://nssm.cc/download" -ForegroundColor Yellow
            }
        } catch {
            Write-Host "Failed to install NSSM: $_" -ForegroundColor Red
            Write-Host "Please install NSSM manually" -ForegroundColor Yellow
        }
    } else {
        Write-Host "NSSM is already installed" -ForegroundColor Green
    }
    
} catch {
    Write-Host "Could not install dependencies: $_" -ForegroundColor Yellow
    Write-Host "Continuing with setup..." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "STEP 2: Setting up individual services..." -ForegroundColor Yellow
Write-Host ""

# Setup AuthService Blue/Green
Write-Host "Setting up AuthService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.AuthService\setup.ps1") {
    Set-Location "iPalmsAccess.AuthService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: AuthService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: AuthService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.AuthService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup MillReceivingService Blue/Green
Write-Host "Setting up MillReceivingService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.MillReceivingService\setup.ps1") {
    Set-Location "iPalmsAccess.MillReceivingService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: MillReceivingService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: MillReceivingService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.MillReceivingService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup MillProcessingService Blue/Green
Write-Host "Setting up MillProcessingService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.MillProcessingService\setup.ps1") {
    Set-Location "iPalmsAccess.MillProcessingService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: MillProcessingService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: MillProcessingService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.MillProcessingService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup MillProductionService Blue/Green
Write-Host "Setting up MillProductionService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.MillProductionService\setup.ps1") {
    Set-Location "iPalmsAccess.MillProductionService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: MillProductionService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: MillProductionService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.MillProductionService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup MillQCService Blue/Green
Write-Host "Setting up MillQCService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.MillQCService\setup.ps1") {
    Set-Location "iPalmsAccess.MillQCService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: MillQCService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: MillQCService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.MillQCService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup EstOperationService Blue/Green
Write-Host "Setting up EstOperationService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.EstOperationService\setup.ps1") {
    Set-Location "iPalmsAccess.EstOperationService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: EstOperationService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: EstOperationService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.EstOperationService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup PayrollService Blue/Green
Write-Host "Setting up PayrollService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.PayrollService\setup.ps1") {
    Set-Location "iPalmsAccess.PayrollService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: PayrollService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: PayrollService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.PayrollService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup AttendanceService Blue/Green
Write-Host "Setting up AttendanceService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.AttendanceService\setup.ps1") {
    Set-Location "iPalmsAccess.AttendanceService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: AttendanceService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: AttendanceService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.AttendanceService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup WarehouseService Blue/Green
Write-Host "Setting up WarehouseService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.WarehouseService\setup.ps1") {
    Set-Location "iPalmsAccess.WarehouseService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: WarehouseService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: WarehouseService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.WarehouseService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup WorkshopService Blue/Green
Write-Host "Setting up WorkshopService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.WorkshopService\setup.ps1") {
    Set-Location "iPalmsAccess.WorkshopService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: WorkshopService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: WorkshopService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.WorkshopService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup LedgerService Blue/Green
Write-Host "Setting up LedgerService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.LedgerService\setup.ps1") {
    Set-Location "iPalmsAccess.LedgerService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: LedgerService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: LedgerService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.LedgerService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup DashboardService Blue/Green
Write-Host "Setting up DashboardService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.DashboardService\setup.ps1") {
    Set-Location "iPalmsAccess.DashboardService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: DashboardService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: DashboardService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.DashboardService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir


# Setup MasterDataService Blue/Green
Write-Host "Setting up MasterDataService Blue/Green..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.MasterDataService\setup.ps1") {
    Set-Location "iPalmsAccess.MasterDataService"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: MasterDataService setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: MasterDataService setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.MasterDataService\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

# Setup ApiGateway NSSM Service
Write-Host "Setting up ApiGateway NSSM Service..." -ForegroundColor Yellow
if (Test-Path "iPalmsAccess.ApiGateway\setup.ps1") {
    Set-Location "iPalmsAccess.ApiGateway"
    try {
        if ($Force) {
            & ".\setup.ps1" -Force -Environment $Environment
        } else {
            & ".\setup.ps1" -Environment $Environment
        }
        Write-Host "SUCCESS: ApiGateway setup completed" -ForegroundColor Green
    } catch {
        Write-Host "ERROR: ApiGateway setup failed: $_" -ForegroundColor Red
        Set-Location $currentDir
        exit 1
    }
} else {
    Write-Warning "iPalmsAccess.ApiGateway\setup.ps1 not found, skipping..."
}

Set-Location $currentDir

Write-Host ""
Write-Host "=================================================================" -ForegroundColor Green
Write-Host "                ALL SERVICES SETUP COMPLETED                  " -ForegroundColor Green
Write-Host "=================================================================" -ForegroundColor Green
Write-Host ""
Write-Host "Infrastructure ready for GitHub Actions deployment:" -ForegroundColor Green
Write-Host ""
Write-Host "AuthService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:5100" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 5101 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 5102 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "MillReceivingService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:5200" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 5201 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 5202 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "MillProcessingService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:5300" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 5301 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 5302 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "MillProductionService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:5400" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 5401 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 5402 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "MillQCService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:5500" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 5501 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 5502 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "EstOperationService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:5600" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 5601 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 5602 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "PayrollService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:5700" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 5701 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 5702 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "AttendanceService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:5800" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 5801 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 5802 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "WarehouseService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:5900" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 5901 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 5902 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "WorkshopService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:6000" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 6001 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 6002 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "LedgerService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:6100" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 6101 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 6102 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "DashboardService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:6200" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 6201 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 6202 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "MasterDataService (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:6500" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 6501 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 6502 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "ApiGateway (Blue/Green NSSM + IIS Proxy):" -ForegroundColor Yellow
Write-Host "  - IIS Proxy: http://localhost:5000" -ForegroundColor Cyan
Write-Host "  - Blue Service: Port 5001 (NSSM)" -ForegroundColor Cyan
Write-Host "  - Green Service: Port 5002 (NSSM)" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next Steps:" -ForegroundColor Yellow
Write-Host "1. Setup GitHub Actions self-hosted runner" -ForegroundColor White
Write-Host "2. Push changes to trigger automatic deployment" -ForegroundColor White
Write-Host "3. Or use manual workflow dispatch" -ForegroundColor White
Write-Host ""
Write-Host "Service Architecture:" -ForegroundColor Yellow
Write-Host "- Both services use NSSM for Windows service management" -ForegroundColor White
Write-Host "- Both services support Blue/Green deployment strategy" -ForegroundColor White
Write-Host "- IIS ARR proxy provides public endpoints and traffic switching" -ForegroundColor White
Write-Host "- URL Rewrite module handles request routing and Blue/Green rules" -ForegroundColor White
Write-Host ""
Write-Host "Ready for GitHub Actions deployment!" -ForegroundColor Green
