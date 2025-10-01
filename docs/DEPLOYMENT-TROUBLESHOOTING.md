# 🚨 Deployment Troubleshooting Guide

## Common Deployment Issues & Solutions

### 1. **Job Failed: "Build and Publish" Step**

**Symptoms:**
- GitHub Actions shows "Job deploy-authservice completed with result: Failed"
- Build errors in dotnet restore/build/publish

**Solutions:**

```powershell
# Check .NET SDK version on runner
dotnet --version
# Should be 8.x or higher

# Manual test build
cd AuthService
dotnet restore
dotnet build --configuration Release
dotnet publish -c Release -o ./_publish
```

**Common Fixes:**
- Install .NET 8.0 SDK on runner machine
- Clear NuGet cache: `dotnet nuget locals all --clear`
- Check project file target framework

### 2. **Job Failed: "Deploy Blue/Green" Step**

**Symptoms:**
- Deploy script fails with permission errors
- NSSM service creation fails
- File copy errors

**Solutions:**

```powershell
# Check runner is running as Administrator
whoami /priv | findstr SeServiceLogonRight

# Check NSSM installation
C:\Tools\nssm\nssm.exe version

# Check target directories exist
Test-Path "C:\app\publish\iPalmsAccess.AuthService\blue"
Test-Path "C:\app\publish\iPalmsAccess.AuthService\green"

# Check services exist
Get-Service "iPalmsAccess.AuthService.*"
```

**Common Fixes:**
- Run GitHub Runner as Administrator
- Install NSSM: `choco install nssm -y`
- Run initial setup: `.\setup-infrastructure.ps1`

### 3. **Job Failed: Missing GitHub Secrets**

**Symptoms:**
- Error: "Required GitHub secret not found: DB_PASSWORD_DEV"
- Environment variable errors

**Solutions:**

Check required secrets at: https://github.com/sochuk/iPalmsAccess/settings/secrets/actions

**Required Secrets:**
```
DB_PASSWORD=your_production_database_password
DB_PASSWORD_DEV=your_development_database_password
JWT_SECRET_KEY=your_production_jwt_key_64_chars
JWT_SECRET_KEY_DEV=your_development_jwt_key_64_chars
ENCRYPTION_KEY=your_production_encryption_key (optional)
ENCRYPTION_KEY_DEV=your_development_encryption_key (optional)
```

**Generate Keys:**
```powershell
Add-Type -AssemblyName System.Web
$jwtProd = [System.Web.Security.Membership]::GeneratePassword(64, 10)
$jwtDev = [System.Web.Security.Membership]::GeneratePassword(64, 10)
Write-Host "JWT_SECRET_KEY: $jwtProd"
Write-Host "JWT_SECRET_KEY_DEV: $jwtDev"
```

### 4. **Job Failed: Health Check Step**

**Symptoms:**
- Service deployed but health check fails
- HTTP 500/503 errors

**Solutions:**

```powershell
# Check service status
Get-Service "iPalmsAccess.AuthService.*"

# Check service logs
& "C:\Tools\nssm\nssm.exe" get "iPalmsAccess.AuthService.Blue" AppStdout
& "C:\Tools\nssm\nssm.exe" get "iPalmsAccess.AuthService.Blue" AppStderr

# Manual health check
Invoke-WebRequest -Uri "http://localhost:5003/health" -UseBasicParsing
Invoke-WebRequest -Uri "http://localhost:5100/api/auth/health" -UseBasicParsing
```

**Common Fixes:**
- Check database connectivity
- Verify appsettings.json configuration
- Check Windows Firewall rules
- Restart IIS: `iisreset`

### 5. **Environment-Specific Issues**

**Development vs Production:**

| Issue | Development | Production |
|-------|------------|------------|
| **Secrets** | Uses `*_DEV` secrets | Uses production secrets |
| **Config** | `appsettings.Development.json` | `appsettings.Production.json` |
| **Environment** | `ASPNETCORE_ENVIRONMENT=Development` | `ASPNETCORE_ENVIRONMENT=Production` |

**Check Environment:**
```powershell
# Verify environment setting
& "C:\Tools\nssm\nssm.exe" get "iPalmsAccess.AuthService.Blue" AppEnvironmentExtra
```

### 6. **Quick Diagnostic Commands**

```powershell
# Check all services
Get-Service "*iPalmsAccess*" | Select-Object Name, Status

# Check IIS sites
Get-IISSite | Where-Object Name -like "*iPalmsAccess*"

# Check running processes
Get-Process | Where-Object ProcessName -like "*iPalmsAccess*"

# Test endpoints
$endpoints = @(
    "http://localhost:5000/health",      # ApiGateway proxy
    "http://localhost:5100/api/auth/health", # AuthService proxy
    "http://localhost:5001/health",      # ApiGateway Blue
    "http://localhost:5002/health",      # ApiGateway Green
    "http://localhost:5003/health",      # AuthService Blue
    "http://localhost:5004/health"       # AuthService Green
)

foreach ($url in $endpoints) {
    try {
        $response = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 5
        Write-Host "✅ $url - Status: $($response.StatusCode)" -ForegroundColor Green
    } catch {
        Write-Host "❌ $url - Error: $($_.Exception.Message)" -ForegroundColor Red
    }
}
```

### 7. **Complete Reset (Last Resort)**

```powershell
# Stop all services
Get-Service "*iPalmsAccess*" | Stop-Service -Force

# Remove services
Get-Service "*iPalmsAccess*" | ForEach-Object {
    & "C:\Tools\nssm\nssm.exe" remove $_.Name confirm
}

# Remove IIS sites
Get-IISSite | Where-Object Name -like "*iPalmsAccess*" | Remove-IISSite -Confirm:$false

# Clean directories
Remove-Item "C:\app\publish\iPalmsAccess.*" -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item "C:\inetpub\wwwroot\iPalmsAccess.*" -Recurse -Force -ErrorAction SilentlyContinue

# Re-run setup
.\setup-infrastructure.ps1 -Force
```

## Getting Help

If issues persist:
1. Check GitHub Actions logs for detailed error messages
2. Verify all prerequisites are installed
3. Ensure runner has Administrator privileges
4. Check Windows Event Logs for system-level errors
