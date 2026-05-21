# BusinessRequest Cleanup Guide

## Overview
This document lists files and code sections that should be removed or cleaned up after the project rename to remove BusinessRequest-specific implementations while preserving JCC and ProjectTracker functionality.

---

## Files/Folders to Delete (if exist)

### Controllers
Based on the current analysis, the following BusinessRequest-specific controllers should be removed if they exist:
- `Controllers/BusinessRequestsController.cs` (if exists)
- `Controllers/BusinessRequestApprovalController.cs` (if exists)
- Any controllers with "BusinessRequest" in the name

**Controllers to KEEP:**
- ? AuthController.cs
- ? UsersController.cs
- ? RolesController.cs
- ? RolePermissionsController.cs
- ? FunctionsController.cs
- ? LocationsController.cs
- ? UnitsController.cs
- ? DocumentsController.cs
- ? JCCsController.cs
- ? JCCRatingQuestionsAndResponsesController.cs
- ? ProjectTrackerController.cs

### Core Layer - Entities

**Review and delete from `BusinessRequestsBackend.Data/Entities/`:**
- Any entity classes with "BusinessRequest" in the name
- BusinessRequest-specific workflow entities

**Entities to KEEP:**
- ? AppUser.cs
- ? Role.cs
- ? RolePermission.cs
- ? Permission.cs
- ? UserRole.cs
- ? Location.cs
- ? Unit.cs
- ? Function.cs
- ? LoginToken.cs
- ? ConfirmationToken.cs
- ? PasswordHistory.cs
- ? LoginAttemptLog.cs
- ? EmailLog.cs
- ? JCC/* (all JCC entities)
- ? ProjectTracker/* (all ProjectTracker entities)
- ? Vendors.cs
- ? VendorsCategory.cs

### Core Layer - DTOs

**Review and delete from `BusinessRequestsBackend.Core/DTOs/`:**
- Any DTO classes with "BusinessRequest" in the name
- BusinessRequest workflow DTOs

**DTOs to KEEP:**
- ? AppUserDto.cs
- ? RoleDto.cs
- ? RolePermissionDto.cs
- ? PermissionDto.cs
- ? UserRoleDto.cs
- ? LocationDto.cs
- ? UnitDto.cs
- ? FunctionDto.cs
- ? LoginTokenDto.cs
- ? ConfirmationTokenDto.cs
- ? PasswordHistoryDto.cs
- ? LoginAttemptLogDto.cs
- ? EmailLogDto.cs
- ? JCC/* (all JCC DTOs)
- ? ProjectTracker/* (all ProjectTracker DTOs)
- ? VendorsDto.cs
- ? VendorsCategoryDto.cs

### Core Layer - Managers

**Review and delete from `BusinessRequestsBackend.Core/Managers/`:**
- Any manager classes with "BusinessRequest" in the name
- BusinessRequest workflow managers

**Managers to KEEP:**
- ? AccountManager.cs
- ? UserManager.cs
- ? RoleManager.cs
- ? RolePermissionManager.cs
- ? PermissionManager.cs
- ? UserRoleManager.cs
- ? LocationManager.cs
- ? UnitManager.cs
- ? FunctionManager.cs
- ? EmailManager.cs
- ? JCC/JCCManager.cs
- ? ProjectTracker/ProjectTrackerManager.cs
- ? NGInterfaceDataManager.cs

### Core Layer - Interfaces

**Review and delete from `BusinessRequestsBackend.Core/Interfaces/Managers/`:**
- Any interfaces with "BusinessRequest" in the name

**Interfaces to KEEP:**
- ? IAccountManager.cs
- ? IUserManager.cs
- ? IRoleManager.cs
- ? IRolePermissionManager.cs
- ? IPermissionManager.cs
- ? IUserRoleManager.cs
- ? ILocationManager.cs
- ? IUnitManager.cs
- ? IFunctionManager.cs
- ? IEmailManager.cs
- ? JCC/IJCCManager.cs
- ? ProjectTracker/IProjectTrackerManager.cs

### Data Layer - Repositories

**Review and delete from `BusinessRequestsBackend.Data/Repositories/`:**
- Any repository classes with "BusinessRequest" in the name
- BusinessRequest workflow repositories

**Repositories to KEEP:**
- ? UserRepository.cs
- ? RoleRepository.cs
- ? RolePermissionRepository.cs
- ? PermissionRepository.cs
- ? UserRoleRepository.cs
- ? LocationRepository.cs
- ? UnitRepository.cs
- ? FunctionRepository.cs
- ? LoginTokenRepository.cs
- ? ConfirmationTokenRepository.cs
- ? PasswordHistoryRepository.cs
- ? LoginAttemptLogRepository.cs
- ? EmailLogRepository.cs
- ? JCC/* (all JCC repositories)
- ? ProjectTracker/* (all ProjectTracker repositories)
- ? ServicesRepository.cs

### API Layer - Request Models

**Review and delete from `BusinessRequestsBackend.Api/RequestModels/`:**
- Any request model classes with "BusinessRequest" in the name
- BusinessRequest workflow request models

**Request Models to KEEP:**
- ? LoginVm.cs
- ? UserVm.cs
- ? RoleVm.cs
- ? RolePermissionVm.cs
- ? LocationVm.cs
- ? UnitVM.cs
- ? FunctionVM.cs
- ? UploadDocumentVm.cs
- ? JCC*.cs (all JCC request models)
- ? ProjectTracker*.cs (all ProjectTracker request models)

---

## Files to Update - Code Cleanup

### 1. APPContext.cs

**Location:** `BusinessRequestsBackend.Data/APPContext.cs`

**Action:** Remove any DbSet properties specific to BusinessRequest workflow

**Check for and remove:**
```csharp
// Remove if these exist:
public DbSet<BusinessRequest> BusinessRequests { get; set; }
public DbSet<BusinessRequestApproval> BusinessRequestApprovals { get; set; }
public DbSet<BusinessRequestWorkflow> BusinessRequestWorkflows { get; set; }
// etc.
```

**Keep:**
```csharp
// All JCC DbSets
public DbSet<JCCRequest> JCCRequests { get; set; }
public DbSet<JCCRatingQuestion> JCCRatingQuestions { get; set; }
// etc. (see line 80+ in current file)

// All ProjectTracker DbSets
public DbSet<Stream> Streams { get; set; }
public DbSet<StreamFlow> StreamFlows { get; set; }
// etc.

// User/Role/Permission DbSets
public DbSet<AppUser> Users { get; set; }
public DbSet<Role> Roles { get; set; }
// etc.
```

### 2. Startup.cs

**Location:** `BusinessRequestsBackend.Api/Startup.cs`

**Action:** Review dependency injection registrations and remove BusinessRequest-specific service registrations

**Check for and remove:**
```csharp
// Remove if these exist in ConfigureServices:
services.AddScoped<IBusinessRequestManager, BusinessRequestManager>();
services.AddScoped<IBusinessRequestRepository, BusinessRequestRepository>();
// etc.
```

**Keep:**
```csharp
// All existing JCC, User, Role, etc. registrations
// All ProjectTracker registrations
// All authentication registrations
```

### 3. Migrations

**Location:** `BusinessRequestsBackend.Data/Migrations/`

**Action:** Review migrations for BusinessRequest-specific database schema

**Strategy:**
- Keep existing migrations as-is (they are historical)
- Create new migration if needed after cleanup: `dotnet ef migrations add CleanupBusinessRequest`
- Remove only the BusinessRequest columns/tables in the new migration

---

## Cleanup Checklist

- [ ] Run refactor.ps1 script (dry run first)
- [ ] Verify all namespaces updated
- [ ] Delete BusinessRequest-specific entities
- [ ] Delete BusinessRequest-specific DTOs
- [ ] Delete BusinessRequest-specific managers
- [ ] Delete BusinessRequest-specific repositories
- [ ] Delete BusinessRequest-specific controllers
- [ ] Update APPContext.cs (remove BusinessRequest DbSets)
- [ ] Update Startup.cs (remove BusinessRequest DI registrations)
- [ ] Search codebase for remaining "BusinessRequest" references
- [ ] Build solution: `dotnet build`
- [ ] Fix any remaining compilation errors
- [ ] Run unit tests (if available)
- [ ] Test API endpoints
- [ ] Commit changes to git

---

## Search & Replace Commands

Use these to identify remaining BusinessRequest references:

### Visual Studio Find & Replace
```
Find: BusinessRequest
Replace: (leave empty to find all)
```

### PowerShell grep equivalent
```powershell
Get-ChildItem -Recurse -Include "*.cs" | 
    Select-String -Pattern "BusinessRequest" | 
    Select-Object Path, LineNumber, Line
```

---

## Verification Steps After Cleanup

1. **Build Solution**
   ```bash
   dotnet build
   ```

2. **Check for compilation errors** - Fix any remaining references

3. **Search for "BusinessRequest" strings**
   ```bash
   grep -r "BusinessRequest" --include="*.cs" --include="*.json" .
   ```

4. **Verify API functionality**
   - Test authentication endpoints
   - Test user management endpoints
   - Test JCC endpoints
   - Test ProjectTracker endpoints
   - Test role management endpoints

5. **Database Consistency**
   ```bash
   dotnet ef migrations add "Cleanup"
   dotnet ef database update
   ```

---

## Rollback Strategy

If issues occur:

```bash
# Revert last commit
git reset --hard HEAD~1

# Or revert to backup branch
git checkout refactor/backup
```

---

## Notes

- The refactor.ps1 script automates Phase 1-3 (renaming and namespace updates)
- Manual cleanup (Phase 4) requires reviewing the files listed above
- JCC and ProjectTracker functionality should remain untouched
- All user/role/permission/auth functionality should be preserved
- Test thoroughly before committing to main branch
