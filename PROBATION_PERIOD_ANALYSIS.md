# Probation Period Analysis - Complete Logic and Conditions

## Overview
The probation period system in SD_Nemo manages employee probation status, affects leave accrual, and restricts certain actions during the probation period.

---

## 1. Data Models

### 1.1 BranchProbationSetting
**Location:** `SD.Nemo.DAL/Models/BranchProbationSetting.cs`

**Fields:**
- `BranchProbationSettingId` (Guid) - Primary key
- `CompanyBranchId` (Guid) - Foreign key to CompanyBranch
- `ProbationPeriodDays` (int) - Number of days for probation period
- `IsProbationMandatory` (bool) - Whether probation is mandatory for the branch

**Purpose:** Stores branch-level probation configuration settings.

### 1.2 EmployeeBasicDetail
**Location:** `SD.Nemo.DAL/Models/EmployeeBasicDetail.cs`

**Relevant Fields:**
- `IsOnProbation` (byte) - Indicates if employee is currently on probation (0 = No, 1 = Yes)
- `DateOfJoining` (DateTime?) - Used to calculate probation end date
- `CompanyBranchId` (Guid) - Links to branch probation settings

### 1.3 LeaveTypeMaster
**Location:** `SD.Nemo.DAL/Models/LeaveTypeMaster.cs`

**Relevant Fields:**
- `RegularLeaveAccrual` (decimal) - Leave accrual rate for regular employees
- `ProbationLeaveAccrual` (decimal) - Leave accrual rate for employees on probation

**Purpose:** Different leave accrual rates are applied based on probation status.

---

## 2. Probation Period Calculation

### 2.1 Current Implementation (Has Bug)
**Location:** `SD.Nemo.BAL/Service/AttendenceSource_BL.cs` (Lines 964-970)

```csharp
// Probation check
var branchProbationSetting = new BranchProbationSetting();  // ❌ BUG: Creates empty object
var probationEndDate = employee.DateOfJoining.Value.AddMonths(branchProbationSetting.ProbationPeriodDays);
if (DateTime.Today < probationEndDate)
{
    leave.RequestStatus = "Rejected (Probation Period)";
}
```

**Issue:** 
- Creates a new empty `BranchProbationSetting` object instead of fetching from database
- `ProbationPeriodDays` will always be 0 (default int value)
- Probation check will never work correctly
- Should fetch by `CompanyBranchId` from employee's branch

**Correct Logic Should Be:**
```csharp
// Fetch probation setting for employee's branch
var branchProbationSetting = await _branchProbationSettingRepository
    .GetBranchProbationSettingByCompanyBranchIdAsync(employee.CompanyBranchId);
    
if (branchProbationSetting != null && branchProbationSetting.IsProbationMandatory)
{
    var probationEndDate = employee.DateOfJoining.Value
        .AddDays(branchProbationSetting.ProbationPeriodDays); // Note: Days, not Months
    if (DateTime.Today < probationEndDate)
    {
        leave.RequestStatus = "Rejected (Probation Period)";
    }
}
```

**Note:** Current code uses `AddMonths()` but `ProbationPeriodDays` suggests days, not months. This is another potential bug.

---

## 3. Probation Conditions and Restrictions

### 3.1 Leave Application Restrictions
**Location:** `SD.Nemo.BAL/Service/AttendenceSource_BL.cs` (Lines 943-977)

**Conditions:**
1. If employee is within probation period:
   - Leave request status is set to `"Rejected (Probation Period)"`
   - Leave application is still saved but marked as rejected

2. If employee is past probation period:
   - Leave request status is set to `"Pending"` (if not already set)

**Status Values:**
- `"Pending"` - Normal pending status
- `"Pending (Probation Period)"` - Pending but employee is on probation
- `"Rejected (Probation Period)"` - Rejected due to probation

### 3.2 Attendance Regularization Restrictions
**Location:** `SD.Nemo.DAL/Repositories/AttendenceSource_DL.cs` (Lines 2906-2916, 3013-3023)

**Behavior:**
- Regularization requests can have status: `"Pending (Probation Period)"`
- When attendance is frozen/approved, all pending regularization requests with probation status are automatically rejected

**Code:**
```csharp
var pendingRegularizations = await _context.AttendanceRegularizationRequests
    .Where(r => r.EmployeeId == employeeId &&
        (r.RequestStatus == "Pending" || r.RequestStatus == "Pending (Probation Period)"))
    .ToListAsync();

foreach (var reg in pendingRegularizations)
{
    reg.RequestStatus = "Rejected";
    reg.ModifiedBy = "System";
    reg.ModifiedDate = DateTime.UtcNow;
}
```

### 3.3 Leave Request Auto-Rejection on Attendance Freeze
**Location:** `SD.Nemo.DAL/Repositories/AttendenceSource_DL.cs` (Lines 2896-2904, 3002-3011)

**Behavior:**
- When attendance is frozen/approved for an employee, all pending leave requests (including probation period ones) are automatically rejected

**Code:**
```csharp
var pendingLeaves = await _context.LeaveApplys
    .Where(l => l.EmployeeId == employeeId &&
        (l.RequestStatus == "Pending" || l.RequestStatus == "Pending (Probation Period)"))
    .ToListAsync();

foreach (var leave in pendingLeaves)
{
    leave.RequestStatus = "Rejected";
}
```

---

## 4. Leave Accrual Logic

### 4.1 Leave Type Configuration
**Location:** `SD.Nemo.DAL/Models/LeaveTypeMaster.cs`

**Fields:**
- `RegularLeaveAccrual` (decimal) - Accrual rate for regular employees
- `ProbationLeaveAccrual` (decimal) - Accrual rate for probation employees

**Purpose:** 
- Different accrual rates can be configured per leave type
- Probation employees typically have lower or zero leave accrual

### 4.2 Accrual Application
**Note:** The actual implementation of how `ProbationLeaveAccrual` vs `RegularLeaveAccrual` is applied based on `IsOnProbation` status needs to be verified in the leave accrual calculation logic (not found in current search results).

**Expected Logic:**
```csharp
if (employee.IsOnProbation == 1)
{
    // Use ProbationLeaveAccrual
    accrualRate = leaveType.ProbationLeaveAccrual;
}
else
{
    // Use RegularLeaveAccrual
    accrualRate = leaveType.RegularLeaveAccrual;
}
```

---

## 5. Probation Status Management

### 5.1 IsOnProbation Field
**Location:** `SD.Nemo.DAL/Models/EmployeeBasicDetail.cs` (Line 62)

- Type: `byte` (0 = Not on probation, 1 = On probation)
- Default: 0 (from migration)

### 5.2 Probation Status Update
**Note:** The logic to automatically update `IsOnProbation` when probation period ends is not found in the current codebase search. This may need to be implemented or may be handled manually.

**Expected Logic:**
```csharp
// Should be run periodically (e.g., daily job)
var employees = await GetEmployeesOnProbation();
foreach (var employee in employees)
{
    var branchProbationSetting = await GetBranchProbationSettingByBranchId(employee.CompanyBranchId);
    if (branchProbationSetting != null)
    {
        var probationEndDate = employee.DateOfJoining.Value
            .AddDays(branchProbationSetting.ProbationPeriodDays);
        
        if (DateTime.Today >= probationEndDate)
        {
            employee.IsOnProbation = 0; // Mark as completed probation
        }
    }
}
```

---

## 6. Repository and Service Layer

### 6.1 BranchProbationSetting Repository
**Location:** `SD.Nemo.DAL/Repositories/BranchProbationSetting_DL.cs`

**Methods:**
- `GetAllBranchProbationSettingAsync()` - Get all settings
- `GetBranchProbationSettingByIdAsync(Guid id)` - Get by ID
- `AddBranchProbationSettingAsync()` - Add new setting
- `UpdateBranchProbationSettingAsync()` - Update existing setting
- `DeleteBranchProbationSettingAsync()` - Delete setting

**Missing Method:**
- `GetBranchProbationSettingByCompanyBranchIdAsync(Guid companyBranchId)` - **NOT IMPLEMENTED** but needed for probation checks

### 6.2 BranchProbationSetting Service
**Location:** `SD.Nemo.BAL/Service/BranchProbationSetting_BL.cs`

**Methods:**
- CRUD operations for probation settings
- Maps between DTOs and entities

### 6.3 API Controller
**Location:** `SD.Nemo.WebAPI/Controllers/BranchProbationSettingController.cs`

**Endpoints:**
- `GET /GetAllBranchProbationSetting` - Get all settings
- `GET /GetBranchProbationSettingById/{id}` - Get by ID
- `POST /AddBranchProbationSetting` - Create new setting
- `PUT /UpdateBranchProbationSetting/{id}` - Update setting
- `DELETE /DeleteBranchProbationSetting/{id}` - Delete setting

---

## 7. Issues and Recommendations

### 7.1 Critical Issues

#### Issue 1: Probation Check Creates Empty Object
**Location:** `SD.Nemo.BAL/Service/AttendenceSource_BL.cs:965`

**Problem:** Creates new empty object instead of fetching from database.

**Impact:** Probation check never works - all employees can apply for leave regardless of probation status.

**Fix Required:**
1. Add method `GetBranchProbationSettingByCompanyBranchIdAsync()` to repository
2. Inject `IBranchProbationSetting_DL` into `AttendenceSource_BL`
3. Fetch actual probation setting before checking

#### Issue 2: Incorrect Date Calculation
**Location:** `SD.Nemo.BAL/Service/AttendenceSource_BL.cs:966`

**Problem:** Uses `AddMonths()` but field is `ProbationPeriodDays` (suggests days).

**Impact:** If probation is set in days (e.g., 90 days), using months will give incorrect results.

**Fix Required:** Use `AddDays()` instead of `AddMonths()`.

#### Issue 3: Missing Probation Check for Regularization
**Location:** Attendance regularization request creation

**Problem:** No probation check found in regularization request creation logic.

**Impact:** Employees on probation may be able to create regularization requests.

**Fix Required:** Add probation check similar to leave application.

### 7.2 Recommendations

1. **Add Probation Status Update Job:**
   - Create a scheduled job to automatically update `IsOnProbation` when probation period ends
   - Run daily to check and update employee probation status

2. **Add GetByBranchId Method:**
   - Implement `GetBranchProbationSettingByCompanyBranchIdAsync()` in repository
   - Add to interface and service layer

3. **Consolidate Probation Check Logic:**
   - Create a shared method to check if employee is on probation
   - Reuse in leave, regularization, and other relevant features

4. **Add Probation End Date Calculation Helper:**
   - Create utility method to calculate probation end date
   - Handle null checks and edge cases

5. **Add Validation:**
   - Validate that `ProbationPeriodDays` is positive
   - Validate that `DateOfJoining` is not null before probation checks

6. **Documentation:**
   - Document whether `ProbationPeriodDays` is in days or months
   - Clarify expected behavior when `IsProbationMandatory` is false

---

## 8. Summary of Probation Logic Flow

### 8.1 Leave Application Flow
1. Employee applies for leave
2. System checks if employee is within probation period
3. If on probation → Set status to "Rejected (Probation Period)"
4. If past probation → Set status to "Pending"
5. Save leave application

### 8.2 Attendance Freeze Flow
1. Attendance is frozen/approved for employee
2. System finds all pending leave requests (including probation status)
3. System finds all pending regularization requests (including probation status)
4. All pending requests are automatically rejected

### 8.3 Leave Accrual Flow
1. System checks employee's `IsOnProbation` status
2. If on probation → Use `ProbationLeaveAccrual` from `LeaveTypeMaster`
3. If not on probation → Use `RegularLeaveAccrual` from `LeaveTypeMaster`
4. Calculate and apply accrual based on configured rate

---

## 9. Database Schema

### 9.1 BranchProbationSettings Table
- `BranchProbationSettingId` (uniqueidentifier, PK)
- `CompanyBranchId` (uniqueidentifier, FK)
- `ProbationPeriodDays` (int)
- `IsProbationMandatory` (bit)
- `CreatedDate`, `ModifiedDate`, `CreatedBy`, `ModifiedBy` (BaseClass fields)

### 9.2 EmployeeBasicDetailes Table
- `IsOnProbation` (tinyint) - Added in migration `20251013112628_TableBranchProbationSettingtbl`

### 9.3 LeaveTypeMasters Table
- `ProbationLeaveAccrual` (decimal(18,2))
- `RegularLeaveAccrual` (decimal(18,2))

---

## 10. Related Files

### Models
- `SD.Nemo.DAL/Models/BranchProbationSetting.cs`
- `SD.Nemo.DAL/Models/EmployeeBasicDetail.cs`
- `SD.Nemo.DAL/Models/LeaveTypeMaster.cs`
- `SD.Nemo.DAL/Models/AttendanceRegularizationRequest.cs`

### Repositories
- `SD.Nemo.DAL/Repositories/BranchProbationSetting_DL.cs`
- `SD.Nemo.DAL/Repositories/AttendenceSource_DL.cs`

### Services
- `SD.Nemo.BAL/Service/BranchProbationSetting_BL.cs`
- `SD.Nemo.BAL/Service/AttendenceSource_BL.cs`

### Controllers
- `SD.Nemo.WebAPI/Controllers/BranchProbationSettingController.cs`
- `SD.Nemo.WebAPI/Controllers/AttendenceSourceController.cs`

### Migrations
- `20251013112628_TableBranchProbationSettingtbl.cs` - Created probation settings table and IsOnProbation column

---

## End of Analysis

