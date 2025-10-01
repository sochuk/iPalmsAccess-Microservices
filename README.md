# 🚀 iPalmsAccess Platform

**Modern microservices platform with zero-downtime deployment using Blue/Green strategy**

## 📋 Table of Contents
- [Prerequisites](#-prerequisites)
- [Installation Guide](#-installation-guide)
- [Environment Configuration](#-environment-configuration)
- [Deployment Status](#-deployment-status)
- [Architecture Overview](#-architecture-overview)
- [Service Configuration](#-service-configuration)
- [Deployment](#-deployment)
- [Testing](#-testing)
- [Troubleshooting](#-troubleshooting)

## 🚀 Deployment Status

### GitHub Actions Workflows
- **AuthService**: ![Deploy Status](https://img.shields.io/badge/deploy-ready-brightgreen)
- **ApiGateway**: ![Deploy Status](https://img.shields.io/badge/deploy-ready-brightgreen)

### Quick Deployment Test
```powershell
# Test deployment readiness
.\test-deployment.ps1
```

### Manual Deployment
```powershell
# AuthService
cd AuthService
dotnet publish -c Release -o _publish
.\deploy.ps1 -SourcePath "_publish"

# ApiGateway  
cd ApiGateway
dotnet publish -c Release -o _publish
.\deploy.ps1 -SourcePath "_publish"
```

### Health Monitoring
- **ApiGateway**: http://localhost:5000/health
- **AuthService**: http://localhost:5100/api/auth/health

---

## 🔧 Prerequisites

### **System Requirements**
- **Operating System**: Windows Server 2016/2019/2022 atau Windows 10/11
- **RAM**: Minimum 8GB, Recommended 16GB
- **Storage**: 50GB free space
- **Network**: Internet access untuk dependencies
- **PowerShell**: Execution policy RemoteSigned atau Unrestricted

### **Required Tools & Dependencies**
- **IIS (Internet Information Services)**: Web server dan reverse proxy
- **URL Rewrite Module**: Untuk IIS request rewriting
- **Application Request Routing (ARR)**: Load balancing module untuk IIS
- **NSSM (Non-Sucking Service Manager)**: Windows service management
- **.NET 8.0 Runtime**: Required untuk aplikasi
- **SQL Server**: Database server (local atau remote)

### **Required Software**
- ✅ **.NET 8.0 SDK** atau lebih baru
- ✅ **IIS (Internet Information Services)**
- ✅ **Git** dan GitHub access
- ✅ **GitHub Runner** untuk CI/CD
- ✅ **PowerShell 5.1** atau lebih baru
- ✅ **NSSM** (Non-Sucking Service Manager)
- ✅ **URL Rewrite Module** untuk IIS
- ✅ **Application Request Routing (ARR) Module** untuk IIS

### **Optional Components**
- 🔹 **Application Insights** untuk monitoring

---

## 🏆 Windows Server 2016 Setup Guide

### **⚠️ Important Notes for Windows Server 2016**

Windows Server 2016 memerlukan beberapa langkah tambahan karena perbedaan dengan versi yang lebih baru:

#### **1. PowerShell Version**
Windows Server 2016 menggunakan PowerShell 5.1 by default, yang compatible dengan scripts ini.

#### **2. .NET 8.0 Support**
Windows Server 2016 fully supports .NET 8.0, namun memerlukan manual installation.

#### **3. TLS/SSL Configuration**
Server 2016 mungkin memerlukan konfigurasi TLS tambahan untuk GitHub access.

### **🔧 Windows Server 2016 Installation Steps**

#### **Step 1: Enable IIS and Required Features**
```powershell
# Run as Administrator
# Install IIS and required features
Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServerRole
Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServer
Enable-WindowsOptionalFeature -Online -FeatureName IIS-CommonHttpFeatures
Enable-WindowsOptionalFeature -Online -FeatureName IIS-HttpErrors
Enable-WindowsOptionalFeature -Online -FeatureName IIS-HttpRedirect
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

# Restart IIS
iisreset
```

#### **Step 2: Configure Windows Firewall**
```powershell
# Configure Windows Firewall rules for application ports
New-NetFirewallRule -DisplayName "iPalmsAccess - API Gateway" -Direction Inbound -Protocol TCP -LocalPort 5000 -Action Allow
New-NetFirewallRule -DisplayName "iPalmsAccess - AuthService" -Direction Inbound -Protocol TCP -LocalPort 5100 -Action Allow
New-NetFirewallRule -DisplayName "iPalmsAccess - Blue Services" -Direction Inbound -Protocol TCP -LocalPort 5001,5003 -Action Allow
New-NetFirewallRule -DisplayName "iPalmsAccess - Green Services" -Direction Inbound -Protocol TCP -LocalPort 5002,5004 -Action Allow

# Allow HTTP and HTTPS traffic
New-NetFirewallRule -DisplayName "HTTP Traffic" -Direction Inbound -Protocol TCP -LocalPort 80 -Action Allow
New-NetFirewallRule -DisplayName "HTTPS Traffic" -Direction Inbound -Protocol TCP -LocalPort 443 -Action Allow

# Verify firewall rules
Get-NetFirewallRule -DisplayName "*iPalmsAccess*" | Select-Object DisplayName, Direction, Action, Enabled
```

#### **Step 3: Install .NET 8.0 SDK**
```powershell
# Download and install .NET 8.0 SDK
$dotnetUrl = "https://download.visualstudio.microsoft.com/download/pr/5226a5fa-8c0b-474f-b79a-8984ad7c5beb/3113ccbf789c9fd29972835f0f334b7a/dotnet-sdk-8.0.301-win-x64.exe"
$installerPath = "$env:TEMP\dotnet-sdk-8.0.301-win-x64.exe"

# Enable TLS 1.2 for Server 2016
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor [System.Net.SecurityProtocolType]::Tls12

# Download installer
Invoke-WebRequest -Uri $dotnetUrl -OutFile $installerPath

# Install .NET 8.0 SDK
Start-Process -FilePath $installerPath -ArgumentList "/quiet" -Wait

# Verify installation
dotnet --version
```

#### **Step 3: Install URL Rewrite Module**
```powershell
# Download URL Rewrite Module
$urlRewriteUrl = "https://download.microsoft.com/download/1/2/8/128E2E22-C1B9-44A4-BE2A-5859ED1D4592/rewrite_amd64_en-US.msi"
$rewriteInstaller = "$env:TEMP\rewrite_amd64_en-US.msi"

Invoke-WebRequest -Uri $urlRewriteUrl -OutFile $rewriteInstaller

# Install URL Rewrite Module
Start-Process -FilePath "msiexec.exe" -ArgumentList "/i $rewriteInstaller /quiet" -Wait
```

#### **Step 4: Install Application Request Routing (ARR)**
```powershell
# Download ARR
$arrUrl = "https://download.microsoft.com/download/E/9/8/E9849D6A-020E-47E4-9FD0-A023E99B54EB/requestRouter_amd64.msi"
$arrInstaller = "$env:TEMP\requestRouter_amd64.msi"

Invoke-WebRequest -Uri $arrUrl -OutFile $arrInstaller

# Install ARR
Start-Process -FilePath "msiexec.exe" -ArgumentList "/i $arrInstaller /quiet" -Wait
```

#### **Step 5: Install NSSM**
```powershell
# Download NSSM
$nssmUrl = "https://nssm.cc/release/nssm-2.24.zip"
$nssmZip = "$env:TEMP\nssm-2.24.zip"

Invoke-WebRequest -Uri $nssmUrl -OutFile $nssmZip

# Extract NSSM
Expand-Archive -Path $nssmZip -DestinationPath "$env:TEMP\nssm"

# Copy NSSM to Tools directory
New-Item -ItemType Directory -Path "C:\Tools\nssm" -Force
Copy-Item -Path "$env:TEMP\nssm\nssm-2.24\win64\nssm.exe" -Destination "C:\Tools\nssm\nssm.exe"

# Add to PATH
$env:PATH += ";C:\Tools\nssm"
[Environment]::SetEnvironmentVariable("PATH", $env:PATH, [EnvironmentVariableTarget]::Machine)

# Verify installation
& "C:\Tools\nssm\nssm.exe" version
```

#### **Step 6: Install Git**
```powershell
# Download Git
$gitUrl = "https://github.com/git-for-windows/git/releases/download/v2.41.0.windows.3/Git-2.41.0.3-64-bit.exe"
$gitInstaller = "$env:TEMP\Git-2.41.0.3-64-bit.exe"

Invoke-WebRequest -Uri $gitUrl -OutFile $gitInstaller

# Install Git
Start-Process -FilePath $gitInstaller -ArgumentList "/SILENT" -Wait

# Verify installation
git --version
```

#### **Step 7: Configure PowerShell Execution Policy**
```powershell
# Set execution policy for deployment scripts
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope LocalMachine -Force

# Verify
Get-ExecutionPolicy
```

#### **Step 8: Automated Installation (Recommended)**

For easier installation, use the automated script included in the repository:

```powershell
# After cloning the repository
cd iPalmsAccess
.\install-server2016.ps1
```

This script will automatically perform all the above steps in one go:
- ✅ Install all required IIS features
- ✅ Configure Windows Firewall rules  
- ✅ Install .NET 8.0 SDK
- ✅ Install URL Rewrite Module
- ✅ Install Application Request Routing (ARR)
- ✅ Install NSSM
- ✅ Install Git
- ✅ Configure PowerShell execution policy
- ✅ Configure TLS 1.2
- ✅ Create deployment directories
- ✅ Restart IIS

#### **Step 9: Manual Installation Alternative**

If you prefer manual installation, follow steps 1-7 above individually.

#### **Step 10: Restart Server**
```powershell
# Restart server to ensure all components are properly loaded
Restart-Computer -Force
```

### **🔄 Post-Installation Verification**

After server restart, verify all components:

```powershell
# Check IIS
Get-WindowsFeature -Name IIS-* | Where-Object InstallState -eq "Installed"

# Check .NET
dotnet --version

# Check NSSM
& "C:\Tools\nssm\nssm.exe" version

# Check Git
git --version

# Check URL Rewrite (should show in IIS Manager)
Get-WebConfiguration -Filter "system.webServer/rewrite/rules" -PSPath "IIS:\"

# Check ARR
Get-WebConfiguration -Filter "system.webServer/proxy" -PSPath "IIS:\"
```

---

## 🛠️ Installation Guide

### **Step 1: Clone Repository**
```powershell
# Clone repository
git clone https://github.com/PMS-Development/iPalmsAccess.git
cd iPalmsAccess
```

### **Step 2: Install Dependencies**
```powershell
# Install Chocolatey (if not installed)
Set-ExecutionPolicy Bypass -Scope Process -Force
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor 3072
iex ((New-Object System.Net.WebClient).DownloadString('https://community.chocolatey.org/install.ps1'))

# Install NSSM
choco install nssm -y

# Install URL Rewrite Module
choco install urlrewrite -y

# Verify installations
nssm version
Get-WindowsFeature -Name IIS-*
```

### **Step 3: Configure Database**
```powershell
# Update connection strings in appsettings files
# ApiGateway/appsettings.json
# AuthService/appsettings.json

# Example connection string:
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=10.99.14.89;Database=iPalmsAccess;User Id=apppms;Password=your_password;TrustServerCertificate=true;"
  }
}
```

### **Step 4: Setup Infrastructure (One-time)**

#### **4.1 Quick Setup (Default: Development Environment)**
```powershell
# Jalankan sebagai Administrator
.\setup-infrastructure.ps1
```

#### **4.2 Environment-Specific Setup**

**🔧 Development Environment (Default):**
```powershell
# Setup untuk development
.\setup-infrastructure.ps1 -Environment Development
# atau simpelnya:
.\setup-infrastructure.ps1
```

**🚀 Production Environment:**
```powershell
# Setup untuk production
.\setup-infrastructure.ps1 -Environment Production
```

#### **4.3 Perbedaan Environment**

| Environment | ASPNETCORE_ENVIRONMENT | Configuration File | GitHub Secrets |
|-------------|------------------------|-------------------|----------------|
| **Development** | Development | `appsettings.Development.json` | `DB_PASSWORD_DEV`, `JWT_SECRET_KEY_DEV`, `ENCRYPTION_KEY_DEV` |
| **Production** | Production | `appsettings.Production.json` | `DB_PASSWORD`, `JWT_SECRET_KEY`, `ENCRYPTION_KEY` |

#### **4.4 Yang Dilakukan Script Setup:**
- ✅ Install URL Rewrite Module untuk IIS
- ✅ Setup IIS sites dan proxy configurations
- ✅ Install dan configure NSSM services dengan environment yang tepat
- ✅ Setup Blue/Green deployment directories
- ✅ Configure service-specific settings berdasarkan environment

#### **4.5 Verifikasi Environment Setup:**
```powershell
# Check environment variables services
& "C:\Tools\nssm\nssm.exe" get "iPalmsAccess.AuthService.Blue" AppEnvironmentExtra
& "C:\Tools\nssm\nssm.exe" get "iPalmsAccess.ApiGateway.Blue" AppEnvironmentExtra

# Output akan menunjukkan:
# ASPNETCORE_URLS=http://localhost:5003 ASPNETCORE_ENVIRONMENT=Development
# atau
# ASPNETCORE_URLS=http://localhost:5001 ASPNETCORE_ENVIRONMENT=Production
```

### **Step 5: Setup GitHub Actions Runner**

#### **Create Self-Hosted Runner**
1. Go to repository **Settings** → **Actions** → **Runners**
2. Click **"New self-hosted runner"**
3. Select **Windows** dan follow instructions:

```powershell
# Download dan extract runner
mkdir C:\actions-runner; cd C:\actions-runner
Invoke-WebRequest -Uri https://github.com/actions/runner/releases/download/v2.311.0/actions-runner-win-x64-2.311.0.zip -OutFile actions-runner-win-x64-2.311.0.zip
Expand-Archive -Path actions-runner-win-x64-2.311.0.zip -DestinationPath .

# Configure runner
.\config.cmd --url https://github.com/PMS-Development/iPalmsAccess --token YOUR_TOKEN

# Install dan start sebagai service
.\svc.cmd install
.\svc.cmd start
```

#### **Configure GitHub Secrets**
Set these in **Settings** → **Secrets and variables** → **Actions**:

**📋 Required Secrets (Environment-Specific):**

```bash
# Database Secrets
DB_PASSWORD=your_production_database_password      # Production database
DB_PASSWORD_DEV=your_development_database_password # Development database

# JWT Authentication Secrets  
JWT_SECRET_KEY=your_jwt_secret_key_for_production        # Production JWT (64+ chars)
JWT_SECRET_KEY_DEV=your_jwt_secret_key_for_development   # Development JWT (64+ chars)

# Password Encryption Secrets
ENCRYPTION_KEY=your_encryption_key_for_production        # Production encryption (32+ chars)
ENCRYPTION_KEY_DEV=your_encryption_key_for_development   # Development encryption (32+ chars)
```

**🔑 Generate Secure Keys:**
```powershell
# Generate JWT secret keys
Add-Type -AssemblyName System.Web
$prodJwt = [System.Web.Security.Membership]::GeneratePassword(64, 10)
$devJwt = [System.Web.Security.Membership]::GeneratePassword(64, 10)
$prodEncryption = [System.Web.Security.Membership]::GeneratePassword(32, 8)
$devEncryption = [System.Web.Security.Membership]::GeneratePassword(32, 8)

Write-Host "JWT_SECRET_KEY: $prodJwt"
Write-Host "JWT_SECRET_KEY_DEV: $devJwt"
Write-Host "ENCRYPTION_KEY: $prodEncryption"
Write-Host "ENCRYPTION_KEY_DEV: $devEncryption"
```

**🎯 Environment Selection:**
GitHub Actions automatically selects environment based on branch:
- **Branch `main`** → Production environment (uses `DB_PASSWORD`, `JWT_SECRET_KEY`, `ENCRYPTION_KEY`)
- **Other branches** → Development environment (uses `DB_PASSWORD_DEV`, `JWT_SECRET_KEY_DEV`, `ENCRYPTION_KEY_DEV`)
AI_INSTRUMENTATION_KEY=your_application_insights_key
NOTIFICATION_WEBHOOK_URL=https://your-webhook-url
FRONTEND_URL=https://your-frontend-url
```

## 🔧 Environment Configuration

### **Development vs Production**

iPalmsAccess supports environment-specific configurations untuk memisahkan development dan production settings.

#### **🔄 Automatic Environment Detection**

| Branch | Environment | Configuration Files | GitHub Secrets Used |
|--------|-------------|-------------------|---------------------|
| `main` | **Production** | `appsettings.Production.json` | `DB_PASSWORD`, `JWT_SECRET_KEY`, `ENCRYPTION_KEY` |
| `develop`, `feature/*` | **Development** | `appsettings.Development.json` | `DB_PASSWORD_DEV`, `JWT_SECRET_KEY_DEV`, `ENCRYPTION_KEY_DEV` |

#### **🔗 Configuration Structure**

**Development Environment (`appsettings.Development.json`):**
```json
{
  "ConnectionStrings": {
    "MainDb": "...Password=${DB_PASSWORD_DEV}..."
  },
  "Jwt": {
    "Key": "${JWT_SECRET_KEY_DEV}"
  },
  "Encryption": {
    "PasswordKey": "${ENCRYPTION_KEY_DEV}"
  }
}
```

**Production Environment (`appsettings.Production.json`):**
```json
{
  "ConnectionStrings": {
    "MainDb": "...Password=${DB_PASSWORD}..."
  },
  "Jwt": {
    "Key": "${JWT_SECRET_KEY}"
  },
  "Encryption": {
    "PasswordKey": "${ENCRYPTION_KEY}"
  }
}
```

#### **⚙️ Manual Environment Override**

Jika ingin override environment secara manual:

```powershell
# Force setup sebagai Development
.\setup-infrastructure.ps1 -Environment Development

# Force setup sebagai Production  
.\setup-infrastructure.ps1 -Environment Production
```

#### **🔍 Environment Verification**

```powershell
# Check current environment setting
& "C:\Tools\nssm\nssm.exe" get "iPalmsAccess.AuthService.Blue" AppEnvironmentExtra

# Expected output untuk Development:
# ASPNETCORE_URLS=http://localhost:5003 ASPNETCORE_ENVIRONMENT=Development

# Expected output untuk Production:
# ASPNETCORE_URLS=http://localhost:5003 ASPNETCORE_ENVIRONMENT=Production
```

#### **📝 Environment-Specific Features**

**Development Environment:**
- Detailed error logging
- Debug information enabled
- Extended timeouts untuk debugging
- Rate limiting disabled
- Swagger UI enabled

**Production Environment:**
- Optimized logging (Warning and Error only)
- Security hardened
- Production timeouts
- Rate limiting enabled
- Swagger UI disabled

---

## 🏗️ Architecture Overview

### **System Architecture**
```
┌─────────────────────┐
│      Client         │
│  (Web/Mobile App)   │
└─────────┬───────────┘
          │ HTTP/HTTPS
          │
          ▼
┌─────────────────────────────────────────────────────────────┐
│                    Load Balancer / Proxy                    │
│                        (IIS + ARR)                          │
│                       Port 5000                             │
└─────────────────────────┬───────────────────────────────────┘
                          │
                          ▼
┌─────────────────────────────────────────────────────────────┐
│                    ApiGateway (Ocelot)                      │
│                       Port 5000                             │
│                                                             │
│  ┌─────────────────┐              ┌─────────────────┐       │
│  │  Blue Service   │              │  Green Service  │       │
│  │  (Port 5001)    │              │  (Port 5002)    │       │
│  └─────────────────┘              └─────────────────┘       │
│                                                             │
│  • Request Routing                                          │
│  • Load Balancing                                           │
│  • Authentication Gateway                                   │
│  • API Aggregation                                          │
└─────────────────────────┬───────────────────────────────────┘
                          │
                          ▼
          ┌───────────────┴───────────────┐
          │                               │
          ▼                               ▼
┌─────────────────────┐         ┌─────────────────────┐
│    AuthService      │         │  Future Services    │
│   (Port 5100)       │         │    (Port 51XX)      │
│                     │         │                     │
│  ┌─────────────────┐│         │  ┌─────────────────┐│
│  │  Blue Service   ││         │  │  Blue Service   ││
│  │  (Port 5003)    ││         │  │  (Port 52XX)    ││
│  └─────────────────┘│         │  └─────────────────┘│
│                     │         │                     │
│  ┌─────────────────┐│         │  ┌─────────────────┐│
│  │  Green Service  ││         │  │  Green Service  ││
│  │  (Port 5004)    ││         │  │  (Port 53XX)    ││
│  └─────────────────┘│         │  └─────────────────┘│
│                     │         │                     │
│  • User Management  │         │  • Future Features  │
│  • Authentication   │         │  • Additional APIs  │
│  • Authorization    │         │  • Domain Services  │
└─────────────────────┘         └─────────────────────┘
          │                               │
          └───────────────┬───────────────┘
                          │
                          ▼
                ┌─────────────────────┐
                │   SQL Server        │
                │ (10.99.14.89)       │
                │                     │
                │ - User Management   │
                │ - Authentication    │
                │ - Application Data  │
                │ - Audit Logs        │
                └─────────────────────┘
```

### **Service Architecture Details**

#### **Request Flow**
1. **Client** → Makes HTTP/HTTPS requests to the system
2. **Load Balancer (IIS + ARR)** → Receives client requests on port 5000
3. **ApiGateway (Ocelot)** → Routes requests to appropriate microservices
4. **Microservices** → Process business logic and return responses
5. **Database** → Stores and retrieves application data

#### **ApiGateway (Ocelot)**
- **Purpose**: Central entry point untuk semua client requests
- **Technology**: ASP.NET Core dengan Ocelot
- **Responsibilities**:
  - Request routing ke microservices
  - Load balancing between Blue/Green services
  - Authentication dan authorization gateway
  - API aggregation dan composition
  - Rate limiting dan throttling
  - Request/response transformation
- **Ports**: 
  - External: `5000` (IIS Proxy - Client entry point)
  - Blue: `5001` (NSSM Service)
  - Green: `5002` (NSSM Service)
- **Configuration**: `ocelot.json` untuk routing rules

#### **AuthService**
- **Purpose**: Authentication dan authorization microservice
- **Technology**: ASP.NET Core dengan JWT tokens
- **Responsibilities**:
  - User authentication dan login
  - JWT token generation dan validation
  - User management dan profiles
  - Role-based access control (RBAC)
  - Password management dan security
- **Ports**: 
  - External: `5100` (IIS Proxy - Internal service communication)
  - Blue: `5003` (NSSM Service)
  - Green: `5004` (NSSM Service)
- **Database**: SQL Server untuk user management
- **API Access**: Via ApiGateway at `http://localhost:5000/api/auth`

#### **Future Microservices**
- **Purpose**: Additional domain-specific services
- **Technology**: ASP.NET Core
- **Port Range**: `51XX` series (e.g., 5110, 5120, 5130)
- **Examples**:
  - UserService: User profile management
  - NotificationService: Email/SMS notifications
  - ReportService: Report generation
  - FileService: File upload/download
- **Integration**: All accessible via ApiGateway routing

### **Blue/Green Deployment Strategy**

#### **Flow Overview**
1. **🔍 Detect Active**: Identify currently active service (Blue/Green)
2. **📦 Deploy Inactive**: Deploy new version to inactive service
3. **🏥 Health Check**: Verify service health dengan multiple endpoints
4. **🔄 Switch Traffic**: Update IIS proxy rules untuk traffic switching
5. **✅ Verify**: Confirm deployment success through proxy
6. **🛑 Stop Old**: Stop previous version service
7. **🎯 Zero Downtime**: Achieved through seamless traffic switching

#### **Advantages**
- ✅ **Zero Downtime**: Seamless deployments
- ✅ **Instant Rollback**: Switch back immediately if issues
- ✅ **Production Testing**: Test in production environment before switch
- ✅ **Safe Deployments**: Minimal risk to live traffic

## ⚙️ Service Configuration

### **ApiGateway Configuration**
File: `ApiGateway/ocelot.json`

```json
{
  "Routes": [
    {
      "DownstreamScheme": "http",
      "SwaggerKey": "auth",
      "DownstreamPathTemplate": "/{everything}",
      "DownstreamHostAndPorts": [
        {
          "Host": "localhost",
          "Port": 5100
        }
      ],
      "UpstreamPathTemplate": "/api/{everything}",
      "UpstreamHttpMethod": [ "GET", "POST", "PUT", "DELETE", "OPTIONS" ]
    }
  ],
  "SwaggerEndPoints": [
    {
      "Key": "auth",
      "Config": [
        {
          "Name": "AUTH API",
          "Version": "v1",
          "Url": "http://localhost:5100/swagger/v1/swagger.json"
        }
      ]
    }
  ],
  "GlobalConfiguration": {
    "BaseUrl": "http://localhost:5000"
  }
}
```

### **Service URLs**

#### **Client Access Points**
- **Main Entry Point**: `http://localhost:5000` (ApiGateway via Load Balancer)
- **Swagger Documentation**: `http://localhost:5000/swagger`

#### **API Routes via ApiGateway**
- **Authentication API**: `http://localhost:5000/api/auth/*`
- **Future APIs**: `http://localhost:5000/api/{service}/*`

#### **Direct Service Access (Internal)**
- **AuthService Direct**: `http://localhost:5100` (untuk testing/debugging)
- **ApiGateway Direct**: `http://localhost:5000` (same as client entry point)

#### **Service-to-Service Communication**
- **ApiGateway → AuthService**: `http://localhost:5100`
- **Future Services**: `http://localhost:51XX`

#### **Request Flow Examples**
```bash
# Client authentication request
Client → http://localhost:5000/api/auth/login
       ↓
LoadBalancer → http://localhost:5000/api/auth/login
       ↓
ApiGateway → http://localhost:5100/login
       ↓
AuthService → Process & Response

# Future service request
Client → http://localhost:5000/api/users/profile
       ↓
LoadBalancer → http://localhost:5000/api/users/profile
       ↓
ApiGateway → http://localhost:5110/profile
       ↓
UserService → Process & Response
```

### **Environment-Specific Settings**
```json
// appsettings.Development.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=10.99.14.89;Database=iPalmsAccess_Dev;User Id=apppms;Password=dev_password;TrustServerCertificate=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  }
}

// appsettings.Production.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=10.99.14.89;Database=iPalmsAccess;User Id=apppms;Password=prod_password;TrustServerCertificate=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

## 🚀 Deployment

### **Automatic Deployment (Recommended)**
```bash
# AuthService - Push changes to trigger Blue/Green deployment
git add AuthService/
git commit -m "Update AuthService: Add new features"
git push origin develop

# ApiGateway - Push changes to trigger Blue/Green deployment
git add ApiGateway/
git commit -m "Update ApiGateway: Update routing rules"
git push origin develop
```

### **Manual Deployment via GitHub Actions**
1. Go to **Actions** tab in GitHub repository
2. Select workflow:
   - **"Deploy AuthService Blue/Green"**
   - **"Deploy ApiGateway Blue/Green"**
3. Click **"Run workflow"**
4. Select branch dan parameters
5. Click **"Run workflow"**

### **Local Manual Deployment**
```powershell
# AuthService
cd AuthService
.\setup.ps1           # Setup (one-time)
.\deploy.ps1          # Deploy to inactive service
.\switch.ps1 -TargetService Blue    # Switch to Blue
.\switch.ps1 -TargetService Green   # Switch to Green

# ApiGateway
cd ApiGateway
.\setup.ps1           # Setup (one-time)
.\deploy.ps1          # Deploy to IIS
```

### **Project Structure**
```
iPalmsAccess/
├── 📁 ApiGateway/
│   ├── 📄 ApiGateway.csproj
│   ├── 📄 ocelot.json          # Routing configuration
│   ├── 📄 setup.ps1            # Setup IIS website
│   ├── 📄 deploy.ps1           # Deploy to IIS
│   └── 📄 switch.ps1           # Switch between Blue/Green
├── 📁 AuthService/
│   ├── 📄 AuthService.csproj
│   ├── 📄 setup.ps1            # Setup Blue/Green infrastructure
│   ├── 📄 deploy.ps1           # Deploy to inactive service
│   └── 📄 switch.ps1           # Switch traffic between services
├── 📁 .github/workflows/
│   ├── 📄 deploy-authservice.yml    # AuthService Blue/Green workflow
│   └── 📄 deploy-apigateway.yml     # ApiGateway IIS workflow
├── 📁 docs/
│   ├── 📄 PRODUCTION-SETUP.md
│   └── 📄 GITHUB-SECRETS.md
├── 📁 Shared/
│   ├── 📁 Monitoring/
│   └── 📁 Notifications/
└── 📄 setup-infrastructure.ps1      # One-time setup script
```

## 🔄 Deployment Flow Details

### **AuthService Blue/Green Deployment**
1. **🔍 Detect Active**: Identify currently active service (Blue/Green)
2. **📦 Build & Publish**: Compile application dan create deployment package
3. **🚀 Deploy Inactive**: Deploy to inactive service (Blue atau Green)
4. **🏥 Health Check**: Multi-endpoint verification:
   - Basic health: `/health`
   - Detailed status: `/health/detailed`
   - Readiness: `/health/readiness`
   - Liveness: `/health/liveness`
5. **🔄 Switch Traffic**: Update IIS proxy rules untuk traffic switching
6. **✅ Verify Proxy**: Confirm proxy health through multiple endpoints
7. **🛑 Stop Old**: Stop previous version service
8. **🎯 Result**: Zero downtime deployment achieved

### **ApiGateway Direct IIS Deployment**
1. **🛑 Stop IIS**: Stop IIS website temporarily
2. **📦 Build & Publish**: Compile dan create deployment package
3. **🚀 Deploy**: Deploy new files to IIS directory
4. **▶️ Start IIS**: Start IIS website
5. **🏥 Health Check**: Comprehensive verification:
   - Basic health: `/health`
   - Detailed status: `/health/detailed`
   - Readiness: `/health/readiness`
   - Liveness: `/health/liveness`
6. **🔗 Integration Test**: Verify swagger accessibility
7. **🎯 Result**: Direct IIS deployment dengan brief downtime

## 🧪 Testing

### **Health Check Endpoints**

#### **AuthService (http://localhost:5100)**
- **`/api/auth/health`** - Basic health status
- **`/api/auth/health/detailed`** - Detailed service info dengan database & process metrics
- **`/api/auth/health/readiness`** - Readiness check untuk deployment verification
- **`/api/auth/health/liveness`** - Liveness check untuk monitoring

#### **ApiGateway (http://localhost:5000)**
- **`/health`** - Basic health status
- **`/health/detailed`** - Service details dengan dependencies info
- **`/health/readiness`** - Readiness check dengan ocelot config validation
- **`/health/liveness`** - Simple liveness check

### **Automated Testing Scripts**
```powershell
# Test AuthService Health
curl http://localhost:5100/api/auth/health
curl http://localhost:5100/api/auth/health/detailed
curl http://localhost:5100/api/auth/health/readiness
curl http://localhost:5100/api/auth/health/liveness

# Test ApiGateway Health
curl http://localhost:5000/health
curl http://localhost:5000/health/detailed
curl http://localhost:5000/health/readiness
curl http://localhost:5000/health/liveness

# Test Swagger Accessibility
curl http://localhost:5100/swagger
curl http://localhost:5000/swagger

# Test Routing through ApiGateway
curl http://localhost:5000/api/auth/health
```

### **Integration Testing**
```powershell
# Full integration test script
function Test-iPalmsAccess {
    Write-Host "Testing iPalmsAccess Platform..." -ForegroundColor Yellow
    
    # Test AuthService
    $authHealth = Invoke-RestMethod -Uri "http://localhost:5100/api/auth/health"
    if ($authHealth.status -eq "Healthy") {
        Write-Host "✅ AuthService is healthy" -ForegroundColor Green
    } else {
        Write-Host "❌ AuthService is unhealthy" -ForegroundColor Red
    }
    
    # Test ApiGateway
    $gatewayHealth = Invoke-RestMethod -Uri "http://localhost:5000/health"
    if ($gatewayHealth.status -eq "Healthy") {
        Write-Host "✅ ApiGateway is healthy" -ForegroundColor Green
    } else {
        Write-Host "❌ ApiGateway is unhealthy" -ForegroundColor Red
    }
    
    # Test Routing
    $routingHealth = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/health"
    if ($routingHealth.status -eq "Healthy") {
        Write-Host "✅ Routing through ApiGateway is working" -ForegroundColor Green
    } else {
        Write-Host "❌ Routing through ApiGateway is not working" -ForegroundColor Red
    }
}

# Run test
Test-iPalmsAccess
```

## � Monitoring & Logging

### **Application Insights Integration**
```json
{
  "ApplicationInsights": {
    "InstrumentationKey": "your-instrumentation-key",
    "EnableDependencyTracking": true,
    "EnablePerformanceCounterCollection": true,
    "EnableRequestTracking": true
  }
}
```

### **Logging Configuration**
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    },
    "ApplicationInsights": {
      "LogLevel": {
        "Default": "Information"
      }
    }
  }
}
```

### **Performance Metrics**
- **Response Times**: Monitor API response times
- **Error Rates**: Track 4xx and 5xx errors
- **Database Performance**: Monitor SQL queries
- **Memory Usage**: Track memory consumption
- **CPU Usage**: Monitor processor utilization

## �🔄 GitHub Actions Workflows

### **deploy-authservice.yml**
- **🔄 Trigger**: Push to `AuthService/` folder
- **📦 Process**: Build → Deploy to inactive → Health check → Switch traffic → Stop old
- **🏥 Health Checks**: Multiple endpoints (liveness, readiness, detailed)
- **🎯 Result**: Zero downtime deployment dengan enhanced verification

### **deploy-apigateway.yml**
- **🔄 Trigger**: Push to `ApiGateway/` folder  
- **📦 Process**: Build → Stop IIS → Deploy → Start IIS → Health check
- **🏥 Health Checks**: Liveness, readiness, detailed status, swagger accessibility
- **🎯 Result**: Direct IIS deployment dengan comprehensive validation

### **Workflow Features**
- ✅ **Automated Building**: Compile dan publish applications
- ✅ **Environment Variables**: Inject secrets dan configuration
- ✅ **Health Verification**: Multi-endpoint health checks
- ✅ **Rollback Capability**: Automatic rollback on failure
- ✅ **Notifications**: Teams/Slack notifications on deployment
- ✅ **Artifact Management**: Store build artifacts untuk rollback

## 🆘 Troubleshooting

### **Common Issues**

#### **🔴 Services Not Found**
```powershell
# Solution: Run initial setup
.\setup-infrastructure.ps1 -Force
```

#### **🔴 Permission Denied**
```powershell
# Solution: Run as Administrator
Start-Process PowerShell -Verb RunAs
```

#### **🔴 Health Check Fails**
```powershell
# Check service logs
Get-EventLog -LogName Application -Source "iPalmsAccess*" -Newest 10

# Check IIS logs
Get-Content "C:\inetpub\logs\LogFiles\W3SVC1\*.log" | Select-Object -Last 20
```

#### **🔴 NSSM Service Issues**
```powershell
# Check NSSM service status
nssm status iPalmsAccess.AuthService.Blue
nssm status iPalmsAccess.AuthService.Green
nssm status iPalmsAccess.ApiGateway.Blue
nssm status iPalmsAccess.ApiGateway.Green

# Restart NSSM service
nssm restart iPalmsAccess.AuthService.Blue
```

#### **🔴 IIS Configuration Issues**
```powershell
# Check IIS sites
Get-IISSite
Get-IISApplication

# Check URL Rewrite rules
Get-WebConfiguration -Filter "system.webServer/rewrite/rules" -PSPath "IIS:\Sites\iPalmsAccess.AuthService.Proxy"
```

### **Health Check Debugging**
```powershell
# Detailed health status
$authDetailed = Invoke-RestMethod -Uri "http://localhost:5100/api/auth/health/detailed"
$authDetailed | ConvertTo-Json -Depth 10

$gatewayDetailed = Invoke-RestMethod -Uri "http://localhost:5000/health/detailed"
$gatewayDetailed | ConvertTo-Json -Depth 10

# Check readiness
try {
    $authReadiness = Invoke-RestMethod -Uri "http://localhost:5100/api/auth/health/readiness"
    Write-Host "AuthService Readiness: $($authReadiness.status)" -ForegroundColor Green
} catch {
    Write-Host "AuthService Readiness Failed: $($_.Exception.Message)" -ForegroundColor Red
}

# Check liveness
try {
    $authLiveness = Invoke-RestMethod -Uri "http://localhost:5100/api/auth/health/liveness"
    Write-Host "AuthService Liveness: $($authLiveness.status)" -ForegroundColor Green
} catch {
    Write-Host "AuthService Liveness Failed: $($_.Exception.Message)" -ForegroundColor Red
}
```

### **Database Connection Issues**
```powershell
# Test database connection
$connectionString = "Server=10.99.14.89;Database=iPalmsAccess;User Id=apppms;Password=your_password;TrustServerCertificate=true;"
$connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
try {
    $connection.Open()
    Write-Host "✅ Database connection successful" -ForegroundColor Green
    $connection.Close()
} catch {
    Write-Host "❌ Database connection failed: $($_.Exception.Message)" -ForegroundColor Red
}
```

### **Network & Firewall Issues**
```powershell
# Check if ports are listening
netstat -an | findstr "5000"
netstat -an | findstr "5100"
netstat -an | findstr "5001"
netstat -an | findstr "5002"
netstat -an | findstr "5003"
netstat -an | findstr "5004"

# Test port connectivity
Test-NetConnection -ComputerName localhost -Port 5000
Test-NetConnection -ComputerName localhost -Port 5100
```

---

## 🔧 Windows Server 2016 Troubleshooting

### **Common Issues and Solutions**

#### **1. TLS/SSL Certificate Issues**
```powershell
# Enable TLS 1.2 (required for GitHub access)
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.ServicePointManager]::SecurityProtocol -bor [System.Net.SecurityProtocolType]::Tls12

# Make this permanent
New-ItemProperty -Path "HKLM:\SOFTWARE\Microsoft\.NETFramework\v4.0.30319" -Name "SchUseStrongCrypto" -Value 1 -PropertyType DWORD -Force
New-ItemProperty -Path "HKLM:\SOFTWARE\Wow6432Node\Microsoft\.NETFramework\v4.0.30319" -Name "SchUseStrongCrypto" -Value 1 -PropertyType DWORD -Force
```

#### **2. .NET 8.0 Compatibility Issues**
```powershell
# Verify .NET installation
dotnet --list-runtimes
dotnet --list-sdks

# Check if ASP.NET Core Runtime is installed
dotnet --list-runtimes | findstr "Microsoft.AspNetCore.App"

# If missing, install ASP.NET Core Runtime
$runtimeUrl = "https://download.visualstudio.microsoft.com/download/pr/a4d8ae79-5a4e-4696-8042-5a4b896f2a87/5e9b8b4f91e569026ef7b33b2c9d1cf6/aspnetcore-runtime-8.0.7-win-x64.exe"
$runtimeInstaller = "$env:TEMP\aspnetcore-runtime-8.0.7-win-x64.exe"
Invoke-WebRequest -Uri $runtimeUrl -OutFile $runtimeInstaller
Start-Process -FilePath $runtimeInstaller -ArgumentList "/quiet" -Wait
```

#### **3. IIS Module Registration Issues**
```powershell
# Re-register URL Rewrite Module
$rewriteModule = "$env:ProgramFiles\IIS\Microsoft Web Platform Installer\WebpiCmd-x64.exe"
if (Test-Path $rewriteModule) {
    & $rewriteModule /Install /Products:UrlRewrite2 /AcceptEULA
}

# Verify URL Rewrite Module
Get-WebConfiguration -Filter "system.webServer/rewrite" -PSPath "IIS:\"

# Re-register ARR Module
$arrModule = Get-WindowsFeature -Name "IIS-ApplicationRequestRouting"
if ($arrModule.InstallState -ne "Installed") {
    Enable-WindowsOptionalFeature -Online -FeatureName "IIS-ApplicationRequestRouting"
}
```

#### **4. PowerShell Execution Policy Issues**
```powershell
# Check current execution policy
Get-ExecutionPolicy -List

# Set execution policy for all scopes
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope LocalMachine -Force
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser -Force

# Verify
Get-ExecutionPolicy -List
```

#### **5. Service Registration Issues**
```powershell
# Check NSSM installation
& "C:\Tools\nssm\nssm.exe" version

# If NSSM commands fail, re-add to PATH
$env:PATH += ";C:\Tools\nssm"
[Environment]::SetEnvironmentVariable("PATH", $env:PATH, [EnvironmentVariableTarget]::Machine)

# Verify NSSM can create services
& "C:\Tools\nssm\nssm.exe" install test-service "C:\Windows\System32\cmd.exe"
& "C:\Tools\nssm\nssm.exe" remove test-service confirm
```

#### **6. GitHub Actions Runner Issues**
```powershell
# Check GitHub Actions Runner service
Get-Service -Name "actions.runner.*" | Format-Table Name, Status, StartType

# Restart GitHub Actions Runner
$runnerService = Get-Service -Name "actions.runner.*" | Select-Object -First 1
if ($runnerService) {
    Restart-Service -Name $runnerService.Name -Force
}

# Check runner logs
Get-Content "C:\actions-runner\_diag\Runner_*.log" -Tail 50
```

#### **7. Memory and Performance Issues**
```powershell
# Check available memory
Get-CimInstance -ClassName Win32_OperatingSystem | Select-Object TotalVisibleMemorySize, FreePhysicalMemory

# Check .NET process memory usage
Get-Process -Name "dotnet" | Select-Object Name, Id, WorkingSet64, PagedMemorySize64

# Monitor CPU usage
Get-Counter -Counter "\Processor(_Total)\% Processor Time" -SampleInterval 2 -MaxSamples 5
```

#### **8. Database Connection Issues on Server 2016**
```powershell
# Install SQL Server Native Client (may be required)
$sqlncliUrl = "https://download.microsoft.com/download/B/E/D/BED73AAC-3C8A-43F5-AF4F-EB4FEA6C8F3A/ENU/x64/sqlncli.msi"
$sqlncliInstaller = "$env:TEMP\sqlncli.msi"
Invoke-WebRequest -Uri $sqlncliUrl -OutFile $sqlncliInstaller
Start-Process -FilePath "msiexec.exe" -ArgumentList "/i $sqlncliInstaller /quiet" -Wait

# Test SQL Server connectivity with specific driver
$connectionString = "Server=10.99.14.89;Database=iPalmsAccess;User Id=apppms;Password=your_password;TrustServerCertificate=true;Driver=SQL Server Native Client 11.0;"
# Test connection code here
```

#### **9. Event Log Monitoring**
```powershell
# Check Application Event Log for .NET errors
Get-EventLog -LogName Application -Source ".NET Runtime" -Newest 10

# Check System Event Log for service issues
Get-EventLog -LogName System -Source "Service Control Manager" -Newest 10

# Check IIS Event Log
Get-EventLog -LogName System -Source "IIS*" -Newest 10
```

#### **10. Windows Updates and Compatibility**
```powershell
# Check Windows Update status
Get-HotFix | Sort-Object InstalledOn -Descending | Select-Object -First 10

# Check for specific KB updates that might be needed
Get-HotFix -Id KB3154520  # .NET Framework update
Get-HotFix -Id KB3154521  # .NET Framework update
```

### **Windows Server 2016 Best Practices**

1. **Regular Updates**: Keep Windows Server 2016 updated with latest patches
2. **TLS Configuration**: Ensure TLS 1.2 is enabled for external connections
3. **Memory Management**: Monitor memory usage as Server 2016 may have different memory handling
4. **Service Dependencies**: Verify all Windows services are properly configured
5. **Firewall Rules**: Configure Windows Firewall for application ports
6. **Antivirus Exclusions**: Add application directories to antivirus exclusions

### **Performance Optimization for Server 2016**

```powershell
# Optimize .NET garbage collection
$env:COMPlus_gcServer = "1"
$env:COMPlus_gcConcurrent = "1"

# Set these permanently
[Environment]::SetEnvironmentVariable("COMPlus_gcServer", "1", [EnvironmentVariableTarget]::Machine)
[Environment]::SetEnvironmentVariable("COMPlus_gcConcurrent", "1", [EnvironmentVariableTarget]::Machine)

# Optimize IIS application pools
Import-Module WebAdministration
Set-ItemProperty -Path "IIS:\AppPools\DefaultAppPool" -Name processModel.idleTimeout -Value "00:00:00"
Set-ItemProperty -Path "IIS:\AppPools\DefaultAppPool" -Name recycling.periodicRestart.time -Value "00:00:00"
```

---

## 🎯 Best Practices

### **Security**
- 🔒 **Use HTTPS** in production environments
- 🔐 **Rotate JWT secrets** regularly
- 🛡️ **Implement rate limiting** pada API endpoints
- 🔑 **Use secure connection strings** dengan encrypted passwords
- 🚫 **Disable development features** in production

### **Performance**
- ⚡ **Enable response caching** untuk static content
- 📊 **Monitor performance metrics** continuously
- 🗄️ **Optimize database queries** dan indexes
- 🔄 **Use connection pooling** untuk database connections
- 📈 **Implement horizontal scaling** when needed

### **Monitoring**
- 📊 **Set up Application Insights** untuk detailed monitoring
- 🚨 **Configure alerts** untuk critical issues
- 📝 **Implement structured logging** with correlation IDs
- 🔍 **Monitor health endpoints** continuously
- 📈 **Track deployment metrics** dan success rates

### **Deployment**
- 🧪 **Test in staging** before production deployment
- 🔄 **Use Blue/Green deployment** untuk zero downtime
- 📦 **Version your deployments** dengan proper tagging
- 🔙 **Have rollback plans** ready
- 📋 **Document deployment procedures** dan runbooks

---

## 📞 Support

**🚀 Ready for production deployment with zero downtime!**

Untuk support dan questions:
- **📧 Email**: support@ipalmsaccess.com
- **📚 Documentation**: `/docs` folder
- **🐛 Issues**: GitHub Issues
- **💬 Discussions**: GitHub Discussions

**📝 Note**: All deployments use GitHub Actions - no manual script running required!
