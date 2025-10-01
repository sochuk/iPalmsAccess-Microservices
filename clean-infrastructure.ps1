# Clean Infrastructure Script
# Hapus semua services, IIS sites, dan app pools yang berkaitan dengan iPalmsAccess

param(
    [switch]$Force
)

# Check admin privileges
if (-NOT ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole] "Administrator")) {
    Write-Error "Jalankan sebagai Administrator"
    exit 1
}

Write-Host "=================================================================" -ForegroundColor Red
Write-Host "        MEMBERSIHKAN INFRASTRUKTUR IPALMSACCESS               " -ForegroundColor Red
Write-Host "=================================================================" -ForegroundColor Red
Write-Host ""

Import-Module WebAdministration -ErrorAction SilentlyContinue

# Function to stop and remove NSSM service
function Remove-NSSMService {
    param([string]$ServiceName)
    
    Write-Host "Checking service: $ServiceName" -ForegroundColor Yellow
    
    if (Get-Service -Name $ServiceName -ErrorAction SilentlyContinue) {
        Write-Host "Stopping service: $ServiceName" -ForegroundColor Yellow
        try {
            Stop-Service -Name $ServiceName -Force -ErrorAction Stop
            Write-Host "Service $ServiceName stopped" -ForegroundColor Green
        } catch {
            Write-Host "Failed to stop service ${ServiceName}: $($_.Exception.Message)" -ForegroundColor Red
        }
        
        Write-Host "Removing service: $ServiceName" -ForegroundColor Yellow
        try {
            if (Get-Command nssm -ErrorAction SilentlyContinue) {
                & nssm remove $ServiceName confirm
                Write-Host "Service $ServiceName removed" -ForegroundColor Green
            } else {
                sc.exe delete $ServiceName
                Write-Host "Service $ServiceName deleted using sc.exe" -ForegroundColor Green
            }
        } catch {
            Write-Host "Failed to remove service ${ServiceName}: $($_.Exception.Message)" -ForegroundColor Red
        }
    } else {
        Write-Host "Service $ServiceName not found" -ForegroundColor Gray
    }
}

# Function to remove IIS site
function Remove-IISSite {
    param([string]$SiteName)
    
    Write-Host "Checking IIS site: $SiteName" -ForegroundColor Yellow
    
    if (Get-IISSite -Name $SiteName -ErrorAction SilentlyContinue) {
        Write-Host "Removing IIS site: $SiteName" -ForegroundColor Yellow
        try {
            Remove-IISSite -Name $SiteName -Confirm:$false
            Write-Host "IIS site $SiteName removed" -ForegroundColor Green
        } catch {
            Write-Host "Failed to remove IIS site ${SiteName}: $($_.Exception.Message)" -ForegroundColor Red
        }
    } else {
        Write-Host "IIS site $SiteName not found" -ForegroundColor Gray
    }
}

# Function to remove Application Pool
function Remove-AppPool {
    param([string]$AppPoolName)
    
    Write-Host "Checking App Pool: $AppPoolName" -ForegroundColor Yellow
    
    if (Get-IISAppPool -Name $AppPoolName -ErrorAction SilentlyContinue) {
        Write-Host "Removing App Pool: $AppPoolName" -ForegroundColor Yellow
        try {
            Remove-IISAppPool -Name $AppPoolName -Confirm:$false
            Write-Host "App Pool $AppPoolName removed" -ForegroundColor Green
        } catch {
            Write-Host "Failed to remove App Pool ${AppPoolName}: $($_.Exception.Message)" -ForegroundColor Red
        }
    } else {
        Write-Host "App Pool $AppPoolName not found" -ForegroundColor Gray
    }
}

Write-Host "STEP 1: Menghapus NSSM Services..." -ForegroundColor Yellow
Write-Host ""

# Remove all iPalmsAccess services
Remove-NSSMService "iPalmsAccess.AuthService.Blue"
Remove-NSSMService "iPalmsAccess.AuthService.Green"
Remove-NSSMService "iPalmsAccess.ApiGateway.Blue"
Remove-NSSMService "iPalmsAccess.ApiGateway.Green"
Remove-NSSMService "iPalmsAccess.MapService.Blue"
Remove-NSSMService "iPalmsAccess.MapService.Green"

Write-Host ""
Write-Host "STEP 2: Menghapus IIS Sites..." -ForegroundColor Yellow
Write-Host ""

# Remove IIS sites
Remove-IISSite "iPalmsAccess.ApiGateway.Proxy"
Remove-IISSite "iPalmsAccess.AuthService.Proxy"
Remove-IISSite "iPalmsAccess.MapService.Proxy"

Write-Host ""
Write-Host "STEP 3: Menghapus Application Pools..." -ForegroundColor Yellow
Write-Host ""

# Remove Application Pools
Remove-AppPool "iPalmsAccess.ApiGateway.Proxy"
Remove-AppPool "iPalmsAccess.AuthService.Proxy"
Remove-AppPool "iPalmsAccess.MapService.Proxy"

Write-Host ""
Write-Host "STEP 4: Membersihkan direktori deployment..." -ForegroundColor Yellow
Write-Host ""

# Clean deployment directories
$deployPaths = @(
    "C:\inetpub\wwwroot\iPalmsAccess.AuthService.Proxy",
    "C:\inetpub\wwwroot\iPalmsAccess.ApiGateway.Proxy",
    "C:\inetpub\wwwroot\iPalmsAccess.MapService.Proxy"
)

foreach ($path in $deployPaths) {
    if (Test-Path $path) {
        Write-Host "Removing directory: $path" -ForegroundColor Yellow
        try {
            Remove-Item -Path $path -Recurse -Force
            Write-Host "Directory removed: $path" -ForegroundColor Green
        } catch {
            Write-Host "Failed to remove directory ${path}: $($_.Exception.Message)" -ForegroundColor Red
        }
    } else {
        Write-Host "Directory not found: $path" -ForegroundColor Gray
    }
}

Write-Host ""
Write-Host "=================================================================" -ForegroundColor Green
Write-Host "                PEMBERSIHAN SELESAI                           " -ForegroundColor Green
Write-Host "=================================================================" -ForegroundColor Green
Write-Host ""
Write-Host "Infrastruktur iPalmsAccess telah dibersihkan." -ForegroundColor Green
Write-Host "Sekarang Anda dapat menjalankan setup-infrastructure.ps1" -ForegroundColor Yellow
Write-Host ""
