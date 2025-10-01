# 🏗️ iPalmsAccess Architecture Verification

## ✅ VERIFIED ARCHITECTURE

### **Final Port Allocation:**

#### **ApiGateway (Ocelot)**
- **External**: `5000` (IIS Proxy - Client Entry Point)
- **Blue**: `5001` (NSSM Service - iPalmsAccess.ApiGateway.Blue)
- **Green**: `5002` (NSSM Service - iPalmsAccess.ApiGateway.Green)
- **Proxy Site**: `iPalmsAccess.ApiGateway.Proxy`

#### **AuthService**
- **External**: `5100` (IIS Proxy - Internal Communication)
- **Blue**: `5003` (NSSM Service - iPalmsAccess.AuthService.Blue)
- **Green**: `5004` (NSSM Service - iPalmsAccess.AuthService.Green)
- **Proxy Site**: `iPalmsAccess.AuthService.Proxy`

### **Service Names Convention:**
- **Services**: `iPalmsAccess.{ServiceName}.{Environment}`
- **Proxy Sites**: `iPalmsAccess.{ServiceName}.Proxy`
- **App Pools**: Same as proxy site names

### **Request Flow:**
```
Client (Port 80/443)
    ↓
IIS + ARR Load Balancer (Port 5000)
    ↓
ApiGateway Proxy (iPalmsAccess.ApiGateway.Proxy)
    ↓
ApiGateway Blue/Green (Port 5001/5002)
    ↓ (routes /api/auth/*)
AuthService Proxy (Port 5100)
    ↓
AuthService Blue/Green (Port 5003/5004)
    ↓
SQL Server Database (10.99.14.89)
```

### **Deployment Paths:**
- **ApiGateway Blue**: `C:\app\publish\iPalmsAccess.ApiGateway\blue`
- **ApiGateway Green**: `C:\app\publish\iPalmsAccess.ApiGateway\green`
- **AuthService Blue**: `C:\app\publish\iPalmsAccess.AuthService\blue`
- **AuthService Green**: `C:\app\publish\iPalmsAccess.AuthService\green`

### **IIS Proxy Paths:**
- **ApiGateway Proxy**: `C:\inetpub\wwwroot\iPalmsAccess.ApiGateway.Proxy`
- **AuthService Proxy**: `C:\inetpub\wwwroot\iPalmsAccess.AuthService.Proxy`

### **Health Check Endpoints:**
- **ApiGateway**: `http://localhost:5000/api/gateway/health`
- **AuthService via Gateway**: `http://localhost:5000/api/auth/health`
- **AuthService Direct**: `http://localhost:5100/api/auth/health`

### **Runtime & Database:**
- **.NET Version**: 8.0
- **Database Server**: `10.99.14.89`
- **Database**: `iPalmsAccess`
- **Database Auth**: SQL Server Authentication (sa/123456789)

### **Configuration Files:**
- **Ocelot Routing**: `ApiGateway/ocelot.json` ✅
- **ApiGateway Config**: `ApiGateway/appsettings.json` ✅
- **AuthService Config**: `AuthService/appsettings.json` ✅

## ✅ VERIFIED SCRIPTS

### **Setup Scripts:**
- ✅ `setup-infrastructure.ps1` - Main setup with correct dependencies
- ✅ `AuthService/setup.ps1` - Service names: iPalmsAccess.AuthService.*
- ✅ `ApiGateway/setup.ps1` - Service names: iPalmsAccess.ApiGateway.*

### **Deployment Scripts:**
- ✅ `AuthService/deploy.ps1` - Blue/Green deployment with correct naming
- ✅ `ApiGateway/deploy.ps1` - Blue/Green deployment with correct naming

### **Traffic Switching:**
- ✅ `AuthService/switch.ps1` - URL Rewrite rules switching
- ✅ `ApiGateway/switch.ps1` - URL Rewrite rules switching

### **Cleanup Scripts:**
- ✅ `clean-infrastructure.ps1` - Removes all services with correct naming

### **GitHub Workflows:**
- ✅ `.github/workflows/deploy-authservice.yml` - Service names updated
- ✅ `.github/workflows/deploy-apigateway.yml` - Service names updated

## 🚀 READY FOR DEPLOYMENT

All scripts are now consistent with the architecture:
- ✅ **Port allocation** matches across all components (5000-5004, 5100)
- ✅ **Service naming** consistent throughout (iPalmsAccess.{Service}.{Environment})
- ✅ **Configuration files** properly configured (.NET 8.0, SQL Server)
- ✅ **Deployment paths** standardized (C:\app\publish\iPalmsAccess.{Service})
- ✅ **Health checks** properly configured
- ✅ **GitHub workflows** updated
- ✅ **Database connection** configured for 10.99.14.89

**Next Step**: Run `.\setup-infrastructure.ps1` as Administrator to setup the complete infrastructure.

### **Key Commands:**
```powershell
# Setup complete infrastructure
.\setup-infrastructure.ps1

# Verify services
Get-Service | Where-Object {$_.Name -like "*iPalmsAccess*"}

# Test endpoints
curl http://localhost:5000/api/gateway/health
curl http://localhost:5100/api/auth/health
```
