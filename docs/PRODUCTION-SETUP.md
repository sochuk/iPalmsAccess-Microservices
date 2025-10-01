# 🚀 Production-Ready iPalmsAccess Setup Guide

## Overview
This guide covers the complete setup for production-ready deployment of iPalmsAccess with monitoring, notifications, and environment-specific configurations.

## 📋 Prerequisites Checklist

### Required Software
- [ ] .NET 6.0 SDK or later
- [ ] SQL Server (accessible at 10.99.14.89)
- [ ] Git and GitHub access
- [ ] PowerShell 5.1 or later
- [ ] Windows Server or Windows 10/11 for hosting

### Optional Monitoring Tools
- [ ] Application Insights account
- [ ] Redis for caching
- [ ] SMTP server for email notifications
- [ ] Teams/Slack webhook for notifications

## 🔐 Step 1: GitHub Secrets Configuration

### Required Secrets
Set these in your GitHub repository (Settings → Secrets and variables → Actions):

```bash
# Production Database Secrets
DB_PASSWORD=your_production_database_password
DB_USER=apppms

# Development Database Secrets  
DB_PASSWORD_DEV=your_development_database_password

# Application Secrets
JWT_SECRET_KEY=your_jwt_secret_key_for_production
JWT_SECRET_KEY_DEV=your_jwt_secret_key_for_development

# Optional Secrets
REDIS_CONNECTION=localhost:6379
AI_INSTRUMENTATION_KEY=your_application_insights_key
NOTIFICATION_WEBHOOK_URL=https://your-webhook-url
FRONTEND_URL=https://your-frontend-url
```

### Generate Secure Keys
```powershell
# Generate JWT secret keys for both environments
$prodJwt = [System.Web.Security.Membership]::GeneratePassword(64, 10)
$devJwt = [System.Web.Security.Membership]::GeneratePassword(64, 10)

Write-Host "Production JWT Key: $prodJwt"
Write-Host "Development JWT Key: $devJwt"

# Generate encryption key
$encryptionKey = [System.Convert]::ToBase64String([System.Security.Cryptography.RNGCryptoServiceProvider]::new().GetBytes(32))
Write-Host "Encryption Key: $encryptionKey"
```

## 🛠 Step 2: Environment-Specific Configuration

### Current Configuration Files
```
AuthService/appsettings.json              ✅ Base configuration
AuthService/appsettings.Development.json  ✅ Development-specific settings
AuthService/appsettings.Production.json   ✅ Production-specific settings

ApiGateway/appsettings.json               ✅ Base configuration  
ApiGateway/appsettings.Development.json   ✅ Development-specific settings
ApiGateway/appsettings.Production.json    ✅ Production-specific settings
```

### Environment Differences
| Setting | Development | Production |
|---------|-------------|------------|
| **Logging Level** | Debug | Information |
| **Database** | PMSUAT_DEV | PMSUAT |
| **JWT Expiry** | 120 minutes | 60 minutes |
| **Rate Limiting** | Disabled | Enabled |
| **CORS** | Permissive | Restrictive |
| **Health Check Details** | Enabled | Disabled |
| **File Retention** | 7 days | 30 days |

### Token Replacement
The deployment process automatically replaces these tokens based on environment:

**Production Environment:**
- `#{DB_PASSWORD}#` → `DB_PASSWORD` secret
- `#{JWT_SECRET_KEY}#` → `JWT_SECRET_KEY` secret

**Development Environment:**
- `#{DB_PASSWORD_DEV}#` → `DB_PASSWORD_DEV` secret
- `#{JWT_SECRET_KEY_DEV}#` → `JWT_SECRET_KEY_DEV` secret

**Common Tokens:**
- `#{AI_INSTRUMENTATION_KEY}#` → Application Insights key
- `#{FRONTEND_URL}#` → Frontend URL for CORS

## 📊 Step 3: Application Performance Monitoring

### Monitoring Features
- ✅ **Performance Metrics**: CPU, Memory, GC stats
- ✅ **Health Checks**: Service availability monitoring
- ✅ **Application Insights**: Detailed telemetry
- ✅ **Background Monitoring**: Continuous metrics collection
- ✅ **Alert Thresholds**: Configurable performance alerts

### Monitoring Configuration
```json
{
  "Monitoring": {
    "ApplicationInsights": {
      "InstrumentationKey": "your-key",
      "EnableAdaptiveSampling": true,
      "EnableHeartbeat": true
    },
    "HealthCheckIntervalSeconds": 30
  }
}
```

### Key Metrics Monitored
- **CPU Usage**: Alert if > 80%
- **Memory**: Alert if < 512MB available
- **Response Time**: Log slow requests > 1000ms
- **Health Status**: Monitor all endpoints
- **GC Performance**: Track garbage collection

## 🔔 Step 4: Deployment Notifications

### Notification Channels
- ✅ **Teams**: Adaptive card notifications
- ✅ **Slack**: Rich message notifications
- ✅ **Email**: SMTP-based notifications
- ✅ **Webhooks**: Generic webhook support

### Notification Types
- 🚀 **Deployment Started**: When deployment begins
- ✅ **Deployment Success**: When deployment completes
- ❌ **Deployment Failure**: When deployment fails
- 🔴 **Health Check Failure**: When services go down
- ⚠️ **Performance Alerts**: When thresholds exceeded

### Sample Notification Setup
```json
{
  "Notifications": {
    "TeamsWebhookUrl": "https://hooks.office.com/...",
    "SlackWebhookUrl": "https://hooks.slack.com/...",
    "EmailSmtpServer": "smtp.gmail.com",
    "EmailUsername": "notifications@company.com"
  }
}
```

## 🚀 Step 5: Smart Deployment System

### Deployment Commands
```powershell
# Check service status (Development)
.\deploy-smart.ps1 -Action Status -Environment Development

# Check service status (Production)
.\deploy-smart.ps1 -Action Status -Environment Production

# Check for updates
.\deploy-smart.ps1 -Action Check -Environment Production

# Deploy only changed services to production
.\deploy-smart.ps1 -Action Deploy -Environment Production

# Deploy to development environment
.\deploy-smart.ps1 -Action Deploy -Environment Development

# Force deploy all services
.\deploy-smart.ps1 -Action Deploy -Environment Production -Force -Verbose
```

### GitHub Actions Integration
```yaml
# Manual deployment with options
workflow_dispatch:
  inputs:
    environment: production/development
    deploy_all: true/false
    force_auth: true/false
    force_api: true/false
```

### Environment-Specific Deployment
- **Development**: Deploys to development environment with debug logging
- **Production**: Deploys to production environment with optimized settings

## 📈 Step 6: Production Checklist

### Pre-Deployment
- [ ] All GitHub secrets configured
- [ ] Database connectivity verified
- [ ] Application Insights configured
- [ ] Notification webhooks tested
- [ ] Environment-specific configs updated

### Deployment Verification
- [ ] Services start successfully
- [ ] Health checks pass
- [ ] Monitoring metrics appear
- [ ] Notifications received
- [ ] Performance within thresholds

### Post-Deployment
- [ ] Monitor metrics for 30 minutes
- [ ] Verify all endpoints responding
- [ ] Check logs for errors
- [ ] Test core functionality
- [ ] Document deployment in changelog

## 🎯 Current Status

### ✅ Completed Features
- Smart deployment with change detection
- Blue-green deployment strategy
- Comprehensive monitoring service
- Multi-channel notification system
- Environment-specific configurations
- GitHub Actions workflow with notifications
- Production-ready logging
- Health check automation

### 🔄 Services Status
```
AuthService:  [RUNNING] Port 5001
ApiGateway:   [RUNNING] Port 5000
Health:       [HEALTHY] All endpoints responding
Monitoring:   [ACTIVE] Metrics being collected
Notifications:[CONFIGURED] Ready for alerts
```

## 🚨 Troubleshooting

### Common Issues
1. **Deployment Failures**: Check GitHub secrets are set correctly
2. **Health Check Failures**: Verify service ports and endpoints
3. **Notification Issues**: Validate webhook URLs and credentials
4. **Performance Issues**: Monitor logs and metrics dashboards

### Debug Commands
```powershell
# Check service logs
Get-Content "C:\Logs\AuthService\*.log" -Tail 50

# Check deployment status
.\deploy-smart.ps1 -Action Status -Verbose

# Test health endpoints
Invoke-WebRequest http://localhost:5001/health
Invoke-WebRequest http://localhost:5000/health
```

## 📚 Additional Resources

### Documentation Files
- `docs/GITHUB-SECRETS.md` - Detailed secrets configuration
- `SETUP.md` - Complete setup and operational guide
- `DEPLOYMENT-SUCCESS.md` - Successful deployment validation

### Monitoring Files
- `Shared/Monitoring/PerformanceMonitoringService.cs` - Performance monitoring
- `Shared/Notifications/NotificationService.cs` - Notification system

---
*Production-Ready Setup Complete* 🎉
*Last Updated: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')*
