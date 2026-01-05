# Fix for Swagger "Could not render _t" Error

## Problem Summary
The Swagger UI was showing the error **"Could not render _t"** when trying to display the `/api1/Report/SalaryReportList` endpoint. This error occurred because the `SalaryReportFieldDto` contained direct references to entity models (`EmployeeBasicDetail`, `EmployeeAttendance`, `EmployeeBankDetail`, `LeaveTypeMaster`, `EmployeeleaveDetail`) which have circular references in their navigation properties.

## Root Cause
Entity models in Entity Framework typically have bidirectional navigation properties. For example:
- `EmployeeBasicDetail` → `Salaries` → `EmployeeBasicDetail` (circular)
- `EmployeeBasicDetail` → `EmployeeAttendances` → `EmployeeBasicDetail` (circular)

When Swagger tries to generate the OpenAPI schema for these entities, it encounters these circular references and fails to render the schema, resulting in the "_t" rendering error.

## Solution Implemented
We implemented **Option 1: Replace Entity Models with DTOs** by creating simplified Data Transfer Objects (DTOs) that contain only the necessary data without navigation properties.

### Files Created
1. **`SD.Nemo.BAL\DtoModels\SalaryReportSimpleDtos.cs`**
   - `EmployeeAttendanceSimpleDto` - Simplified attendance data
   - `LeaveTypeMasterSimpleDto` - Simplified leave type data
   - `EmployeeleaveDetailSimpleDto` - Simplified employee leave details
   - `EmployeeBasicDetailForSalaryReportDto` - Simplified employee basic details for salary reports

### Files Modified
1. **`SD.Nemo.BAL\DtoModels\SalaryReportFieldDto.cs`**
   - Changed `EmployeeBasicDetail` property from entity to `EmployeeBasicDetailForSalaryReportDto`
   - Changed `EmployeeAttendance` property from entity to `EmployeeAttendanceSimpleDto`
   - Changed `EmployeeBankDetail` property from entity to `EmployeeBankDetailSimpleDto` (already existed)
   - Changed `LeaveTypeMaster` property from entity to `LeaveTypeMasterSimpleDto`
   - Changed `EmployeeleaveDetails` collection from entity to `ICollection<EmployeeleaveDetailSimpleDto>`

2. **`SD.Nemo.BAL\Mapper\MappingProfile.cs`**
   - Updated `Salary` → `SalaryReportFieldDto` mapping to include all new properties
   - Added `EmployeeBasicDetail` → `EmployeeBasicDetailForSalaryReportDto` mapping
   - Added `EmployeeAttendance` → `EmployeeAttendanceSimpleDto` mapping
   - Added `LeaveTypeMaster` → `LeaveTypeMasterSimpleDto` mapping
   - Added `EmployeeleaveDetail` → `EmployeeleaveDetailSimpleDto` mapping

## Benefits
✅ **Eliminates circular references** - DTOs don't have navigation properties
✅ **Swagger renders correctly** - OpenAPI schema generation succeeds
✅ **Better performance** - Smaller payload size (only necessary data)
✅ **Improved API design** - Clear separation between data layer and API layer
✅ **Maintainability** - Explicit control over what data is exposed

## Testing
After deploying these changes:
1. Navigate to the Swagger UI
2. Find the `GET /api1/Report/SalaryReportList` endpoint
3. The endpoint should now display properly without the "_t" error
4. Execute the endpoint to verify the response structure is correct

## Build Status
✅ Build succeeded with no compilation errors

## Notes
- The existing `EmployeeBankDetailSimpleDto` was already defined in `EmployeePersonalDetailFieldDto.cs`, so we reused it
- All mappings use AutoMapper's projection capabilities for efficient data transformation
- The simplified DTOs include computed properties (like `LeaveTypeName`, `DesignationName`, etc.) for better API usability
