# PANDUAN SETUP IPALMSACCESS DARI AWAL

## PERSIAPAN AWAL

### 1. Pastikan Server Requirements
- Windows Server 2016/2019/2022 atau Windows 10/11
- IIS sudah diinstall dan diaktifkan
- .NET 8.0 Runtime sudah diinstall
- PowerShell 5.1 atau lebih baru
- Akses internet untuk download dependencies

### 2. Pastikan IIS Features Aktif
Jalankan sebagai Administrator:
```powershell
Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServerRole
Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServer
Enable-WindowsOptionalFeature -Online -FeatureName IIS-CommonHttpFeatures
Enable-WindowsOptionalFeature -Online -FeatureName IIS-HttpErrors
Enable-WindowsOptionalFeature -Online -FeatureName IIS-HttpLogging
Enable-WindowsOptionalFeature -Online -FeatureName IIS-ApplicationDevelopment
Enable-WindowsOptionalFeature -Online -FeatureName IIS-NetFxExtensibility45
Enable-WindowsOptionalFeature -Online -FeatureName IIS-HealthAndDiagnostics
Enable-WindowsOptionalFeature -Online -FeatureName IIS-HttpLogging
Enable-WindowsOptionalFeature -Online -FeatureName IIS-Security
Enable-WindowsOptionalFeature -Online -FeatureName IIS-RequestFiltering
Enable-WindowsOptionalFeature -Online -FeatureName IIS-Performance
Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServerManagementTools
Enable-WindowsOptionalFeature -Online -FeatureName IIS-ManagementConsole
Enable-WindowsOptionalFeature -Online -FeatureName IIS-IIS6ManagementCompatibility
Enable-WindowsOptionalFeature -Online -FeatureName IIS-Metabase
Enable-WindowsOptionalFeature -Online -FeatureName IIS-ASPNET45
```

## LANGKAH-LANGKAH SETUP

### STEP 1: Bersihkan Infrastructure Yang Ada (Jika Ada)
```powershell
# Buka PowerShell sebagai Administrator
cd d:\EHP\iPalmsAccess
.\clean-infrastructure.ps1
```

### STEP 2: Install Dependencies Manual (Opsional)
Jika ingin install secara manual sebelum menjalankan setup:

#### Install Chocolatey (Opsional - untuk mempermudah instalasi)
```powershell
Set-ExecutionPolicy Bypass -Scope Process -Force
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor 3072
iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))
```

#### Install NSSM
```powershell
# Via Chocolatey
choco install nssm -y

# Atau manual download dari: https://nssm.cc/download
# Extract ke C:\Tools\nssm dan tambahkan ke PATH
```

#### Install URL Rewrite Module
```powershell
# Via Chocolatey
choco install urlrewrite -y

# Atau manual download dari: https://www.iis.net/downloads/microsoft/url-rewrite
```

#### Install Application Request Routing (ARR)
```powershell
# Via Chocolatey
choco install iis-arr -y

# Atau manual download dari: https://www.iis.net/downloads/microsoft/application-request-routing
```

### STEP 3: Jalankan Setup Infrastructure
```powershell
# Buka PowerShell sebagai Administrator
cd d:\EHP\iPalmsAccess
.\setup-infrastructure.ps1 -Force
```

### STEP 4: Verifikasi Setup
```powershell
# Cek services
Get-Service | Where-Object {$_.Name -like "*iPalmsAccess*"}

# Cek IIS sites
Get-IISSite | Where-Object {$_.Name -like "*iPalmsAccess*"}

# Cek app pools
Get-IISAppPool | Where-Object {$_.Name -like "*iPalmsAccess*"}
```

### STEP 5: Test Endpoints
```powershell
# Test ApiGateway
curl http://localhost:5000/health

# Test AuthService
curl http://localhost:5100/health
```

## STRUKTUR YANG AKAN DIBUAT

### NSSM Services:
- `iPalmsAccess.ApiGateway.Blue` (Port 5001)
- `iPalmsAccess.ApiGateway.Green` (Port 5002)
- `iPalmsAccess.AuthService.Blue` (Port 5003)
- `iPalmsAccess.AuthService.Green` (Port 5004)

### IIS Sites:
- `iPalmsAccess.ApiGateway.Proxy` (Port 5000) - Proxy ke Blue/Green services
- `iPalmsAccess.AuthService.Proxy` (Port 5100) - Proxy ke Blue/Green services

### Application Pools:
- `iPalmsAccess.ApiGateway.Proxy`
- `iPalmsAccess.AuthService.Proxy`

### Direktori:
- `C:\inetpub\wwwroot\iPalmsAccess.ApiGateway.Proxy\`
- `C:\inetpub\wwwroot\iPalmsAccess.AuthService.Proxy\`

## TROUBLESHOOTING

### Jika Setup Gagal:
1. Pastikan menjalankan sebagai Administrator
2. Pastikan IIS sudah diinstall dan running
3. Pastikan .NET 6.0 Runtime sudah diinstall
4. Cek Windows Event Log untuk error details
5. Jalankan clean-infrastructure.ps1 kemudian setup ulang

### Jika Service Tidak Start:
```powershell
# Cek status service
nssm status iPalmsAccess.ApiGateway.Blue
nssm status iPalmsAccess.AuthService.Blue

# Cek log service
nssm get iPalmsAccess.ApiGateway.Blue AppStdout
nssm get iPalmsAccess.ApiGateway.Blue AppStderr
```

### Jika Health Check Gagal:
```powershell
# Cek apakah port sudah terbuka
netstat -an | findstr :5000
netstat -an | findstr :5100

# Test direct ke service
curl http://localhost:5001/health  # ApiGateway Blue
curl http://localhost:5002/health  # ApiGateway Green
curl http://localhost:5003/health  # AuthService Blue
curl http://localhost:5004/health  # AuthService Green
```

## SETELAH SETUP BERHASIL

### 1. Setup GitHub Actions Runner
- Install GitHub Actions self-hosted runner di server
- Configure runner untuk repository iPalmsAccess

### 2. Test Deployment
- Push changes ke repository
- Atau trigger manual deployment via GitHub Actions

### 3. Monitor Services
- Cek Windows Services regularly
- Monitor IIS sites
- Check aplikasi logs di C:\Logs\

## KONFIGURASI DATABASE

Pastikan connection string di appsettings.json sudah benar:
```json
{
  "ConnectionStrings": {
    "MainDb": "Server=10.99.14.89;Database=iPalmsAccess;Integrated Security=false;User ID=sa;Password=123456789;TrustServerCertificate=true;"
  }
}
```

## KEAMANAN

### Firewall Rules (Jika Diperlukan):
```powershell
# Buka port untuk local testing
New-NetFirewallRule -DisplayName "iPalmsAccess ApiGateway" -Direction Inbound -Protocol TCP -LocalPort 5000
New-NetFirewallRule -DisplayName "iPalmsAccess AuthService" -Direction Inbound -Protocol TCP -LocalPort 5100
```

### SSL/HTTPS Setup (Production):
- Install SSL certificate di IIS
- Update IIS bindings untuk HTTPS
- Update konfigurasi services untuk HTTPS

## BACKUP & RECOVERY

### Backup Configuration:
```powershell
# Backup IIS configuration
Export-WebConfiguration -OutputPath "C:\Backup\iis-config.xml"

# Backup NSSM services configuration
nssm dump iPalmsAccess.ApiGateway.Blue > "C:\Backup\apigateway-blue-config.txt"
nssm dump iPalmsAccess.AuthService.Blue > "C:\Backup\authservice-blue-config.txt"
```
