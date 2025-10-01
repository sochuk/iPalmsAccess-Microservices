# NSSM Path Issue Fix

## Problem
The deployment was failing with "Illegal characters in path" error when NSSM tried to install or configure Windows services.

## Root Cause
The issue was caused by improper path quoting in NSSM commands. When PowerShell variables containing paths are expanded, they need to be properly quoted to handle:
- Spaces in paths
- Special characters
- Long paths
- Environment variable expansion

## Fixed Files
1. `ApiGateway\setup.ps1` - Fixed NSSM install commands
2. `AuthService\setup.ps1` - Fixed NSSM install commands
3. `MapService\setup.ps1` - Fixed NSSM install commands
4. `ApiGateway\deploy.ps1` - Fixed environment variable arrays
5. `AuthService\deploy.ps1` - Fixed environment variable arrays
6. `MapService\deploy.ps1` - Fixed environment variable arrays

## Changes Made

### 1. Path Quoting in NSSM Install Commands
**Before:**
```powershell
& $nssmPath install iPalmsAccess.ApiGateway.Blue "dotnet" "$bluePath\iPalmsAccess.ApiGateway.dll"
& $nssmPath set iPalmsAccess.ApiGateway.Blue AppDirectory $bluePath
```

**After:**
```powershell
& $nssmPath install iPalmsAccess.ApiGateway.Blue "dotnet" "`"$bluePath\iPalmsAccess.ApiGateway.dll`""
& $nssmPath set iPalmsAccess.ApiGateway.Blue AppDirectory "`"$bluePath`""
```

### 2. Environment Variable Arrays
**Before:**
```powershell
$envVars = "ASPNETCORE_URLS=http://localhost:$servicePort", "ASPNETCORE_ENVIRONMENT=$($env:ASPNETCORE_ENVIRONMENT)"
```

**After:**
```powershell
$envVars = @("ASPNETCORE_URLS=http://localhost:$servicePort", "ASPNETCORE_ENVIRONMENT=$($env:ASPNETCORE_ENVIRONMENT)")
```

### 3. Copy-Item Path Quoting
**Before:**
```powershell
Copy-Item -Path "$SourcePath\*" -Destination $targetPath -Recurse -Force
```

**After:**
```powershell
Copy-Item -Path "$SourcePath\*" -Destination "$targetPath" -Recurse -Force
```

## Testing
1. Run the repair script to check current service configurations:
   ```powershell
   .\repair-services.ps1
   ```

2. Apply repairs if needed:
   ```powershell
   .\repair-services.ps1 -Force
   ```

3. Test deployment:
   ```powershell
   cd ApiGateway
   .\deploy.ps1
   ```

## Prevention
- Always quote paths when passing them to external commands
- Use proper PowerShell array syntax with `@()` for multiple values
- Test deployment scripts locally before pushing to production
- Use the repair script to verify service configurations

## Additional Notes
- The GitHub Actions deployment should now work without the "Illegal characters in path" error
- All services (ApiGateway, AuthService, MapService) have been updated with the same fixes
- The repair script can be used to diagnose and fix similar issues in the future

## Troubleshooting
If you still encounter path issues:
1. Check if NSSM is installed at `C:\Tools\nssm\nssm.exe`
2. Verify that the target directories exist
3. Check Windows service permissions
4. Review the service configuration using the repair script
