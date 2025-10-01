# 🔐 GitHub Secrets Configuration Guide

## Required Secrets for Production Deployment

### Database Connection Secrets
```
DB_CONNECTION_STRING
Description: SQL Server connection string for production database
Example: Server=10.99.14.89;Database=PMSUAT;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=true;

DB_PASSWORD
Description: Database password for production environment
Example: Your secure production database password

DB_PASSWORD_DEV
Description: Database password for development environment
Example: Your development database password
```

### Application Secrets
```
JWT_SECRET_KEY
Description: Secret key for JWT token generation and validation (Production)
Example: A secure random string (minimum 32 characters)
Generate with: [System.Web.Security.Membership]::GeneratePassword(64, 10)

JWT_SECRET_KEY_DEV
Description: Secret key for JWT token generation and validation (Development)
Example: A secure random string (minimum 32 characters)

ENCRYPTION_KEY
Description: Key for data encryption/decryption
Example: A secure 256-bit key encoded in Base64

API_GATEWAY_SECRET
Description: Secret for API Gateway internal communication
Example: A secure random string for service-to-service authentication
```

### Deployment Secrets
```
DEPLOY_SERVER_HOST
Description: Target deployment server hostname or IP
Example: your-production-server.com or 192.168.1.100

DEPLOY_SERVER_USERNAME
Description: Username for deployment server access
Example: ipalms-deploy

DEPLOY_SERVER_PASSWORD
Description: Password or deploy key for server access
Example: Secure password or private key content

NOTIFICATION_WEBHOOK_URL
Description: Webhook URL for deployment notifications (Teams, Slack, etc.)
Example: https://hooks.slack.com/services/YOUR/WEBHOOK/URL
```

### External Service Secrets
```
SMTP_SERVER
Description: SMTP server for email notifications
Example: smtp.gmail.com

SMTP_USERNAME
Description: Email username for notifications
Example: notifications@yourcompany.com

SMTP_PASSWORD
Description: Email password or app-specific password
Example: Your secure email password

MONITORING_API_KEY
Description: API key for monitoring service (Application Insights, etc.)
Example: Your monitoring service API key
```

## Setting Up Secrets in GitHub

### Via GitHub Web Interface:
1. Navigate to your repository: `https://github.com/sochuk/iPalmsAccess`
2. Go to **Settings** → **Secrets and variables** → **Actions**
3. Click **New repository secret**
4. Add each secret with the exact name and value

### Via GitHub CLI:
```bash
# Install GitHub CLI if not already installed
# Then authenticate: gh auth login

# Set database secrets
gh secret set DB_PASSWORD --body "YOUR_PROD_PASSWORD"
gh secret set DB_PASSWORD_DEV --body "YOUR_DEV_PASSWORD"

# Set application secrets
gh secret set JWT_SECRET_KEY --body "$(openssl rand -base64 48)"
gh secret set JWT_SECRET_KEY_DEV --body "$(openssl rand -base64 48)"
gh secret set ENCRYPTION_KEY --body "$(openssl rand -base64 32)"
gh secret set API_GATEWAY_SECRET --body "$(openssl rand -base64 32)"

# Set deployment secrets
gh secret set DEPLOY_SERVER_HOST --body "your-production-server.com"
gh secret set DEPLOY_SERVER_USERNAME --body "ipalms-deploy"
gh secret set DEPLOY_SERVER_PASSWORD --body "YOUR_SECURE_PASSWORD"

# Set notification secrets
gh secret set NOTIFICATION_WEBHOOK_URL --body "YOUR_WEBHOOK_URL"
gh secret set SMTP_SERVER --body "smtp.gmail.com"
gh secret set SMTP_USERNAME --body "notifications@yourcompany.com"
gh secret set SMTP_PASSWORD --body "YOUR_EMAIL_PASSWORD"
```

### Environment-Specific Secrets
For different environments, use environment-specific secret names:
- Production: `DB_PASSWORD`, `JWT_SECRET_KEY`
- Development: `DB_PASSWORD_DEV`, `JWT_SECRET_KEY_DEV`

## Security Best Practices

### Secret Rotation
```yaml
# Add to your workflow for automatic secret validation
- name: Validate Secrets
  run: |
    if [[ -z "${{ secrets.DB_CONNECTION_STRING }}" ]]; then
      echo "❌ DB_CONNECTION_STRING secret is missing"
      exit 1
    fi
    echo "✅ Required secrets are configured"
```

### Secret Usage in Workflows
```yaml
env:
  CONNECTION_STRING: ${{ secrets.DB_CONNECTION_STRING }}
  JWT_SECRET: ${{ secrets.JWT_SECRET_KEY }}
  API_SECRET: ${{ secrets.API_GATEWAY_SECRET }}
```

## Validation Script
Use this PowerShell script to validate secret configuration:

```powershell
# secrets-validator.ps1
$requiredSecrets = @(
    "DB_PASSWORD",
    "DB_PASSWORD_DEV",
    "JWT_SECRET_KEY",
    "JWT_SECRET_KEY_DEV",
    "ENCRYPTION_KEY",
    "API_GATEWAY_SECRET",
    "DEPLOY_SERVER_HOST",
    "NOTIFICATION_WEBHOOK_URL"
)

Write-Host "🔐 Validating GitHub Secrets Configuration..." -ForegroundColor Yellow

foreach ($secret in $requiredSecrets) {
    if ($env:$secret) {
        Write-Host "✅ $secret is configured" -ForegroundColor Green
    } else {
        Write-Host "❌ $secret is missing" -ForegroundColor Red
    }
}
```

---
*Last Updated: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')*
