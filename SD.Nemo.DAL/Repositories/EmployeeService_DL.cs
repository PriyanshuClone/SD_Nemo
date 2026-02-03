using EFCore.BulkExtensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class EmployeeService_DL : IEmployeeService_DL
    {
        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public EmployeeService_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }

        /// <summary>
        /// Automatically allocate the default shift (first active shift for the employee's branch)
        /// when a new employee is created. If the employee already has a shift allocation, or the
        /// branch has no active shifts, this becomes a no-op.
        /// </summary>
        private async Task AssignDefaultShiftAsync(EmployeeBasicDetail employee)
        {
            if (employee == null || employee.EmployeeId == Guid.Empty || employee.CompanyBranchId == Guid.Empty)
                return;

            // Skip if an allocation already exists for this employee
            var alreadyAllocated = await _SD_NemoDbContext.ShiftAllocations
                .AnyAsync(sa => sa.EmployeeId == employee.EmployeeId);
            if (alreadyAllocated)
                return;

            // Pick the earliest created shift for the employee's branch (acts as the default)
            var defaultShift = await _SD_NemoDbContext.Shifts
                .AsNoTracking()
                .Where(s => s.CompanyBranchId == employee.CompanyBranchId)
                .OrderBy(s => s.CreatedDate)
                .FirstOrDefaultAsync();

            if (defaultShift == null)
                return; // No shift configured for the branch yet

            var allocation = new ShiftAllocation
            {
                ShiftAllocationID = Guid.NewGuid(),
                EmployeeId = employee.EmployeeId,
                ShiftID = defaultShift.ShiftID,
                EffectiveDate = (employee.DateOfJoining ?? DateTime.UtcNow).Date,
                Status = 1,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(employee.CreatedBy) ? "system" : employee.CreatedBy,
                ModifiedBy = string.IsNullOrWhiteSpace(employee.ModifiedBy) ? "system" : employee.ModifiedBy
            };

            await _SD_NemoDbContext.ShiftAllocations.AddAsync(allocation);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Automatically create an EmployeeAttendanceSource for the employee using the first active
        /// attendance source of the employee's branch. BiometricCode is left null.
        /// </summary>
        private async Task CreateDefaultAttendanceSourceAsync(EmployeeBasicDetail employee)
        {
            if (employee == null || employee.EmployeeId == Guid.Empty || employee.CompanyBranchId == Guid.Empty)
                return;

            var alreadyExists = await _SD_NemoDbContext.EmployeeAttendanceSources
                .AnyAsync(eas => eas.EmployeeId == employee.EmployeeId);
            if (alreadyExists)
                return;

            var defaultSource = await _SD_NemoDbContext.AttendenceSources
                .AsNoTracking()
                .Where(s => s.CompanyBranchId == employee.CompanyBranchId && s.Status == 1)
                .OrderBy(s => s.CreatedDate)
                .FirstOrDefaultAsync();

            if (defaultSource == null)
                return;

            var attendanceSource = new EmployeeAttendanceSource
            {
                EmployeeAttendanceSouceId = Guid.NewGuid(),
                EmployeeId = employee.EmployeeId,
                SourceID = defaultSource.SourceID,
                BiometricCode = null,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(employee.CreatedBy) ? "system" : employee.CreatedBy,
                ModifiedBy = string.IsNullOrWhiteSpace(employee.ModifiedBy) ? "system" : employee.ModifiedBy
            };

            await _SD_NemoDbContext.EmployeeAttendanceSources.AddAsync(attendanceSource);
            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            // Let callers coordinate a single transaction across all employee inserts.
            return await _SD_NemoDbContext.Database.BeginTransactionAsync();
        }

        //Employee common..............x....................x.....................x.................x......................................x.......................x.............x
        //public async Task<EmployeeBasicDetail> CreateEmployeeCommon(EmployeeBasicDetail tblEmployeeBasicDetail)
        //{
        //    var result = await _SD_NemoDbContext.AddAsync(tblEmployeeBasicDetail);
        //    _SD_NemoDbContext.SaveChanges();
        //    return tblEmployeeBasicDetail;
        //}
        private string GenerateDepartmentCode(string name)
        {
            // Example: take first 3 letters + random number
            var prefix = new string(name.Where(char.IsLetter).Take(3).ToArray()).ToUpper();
            if (string.IsNullOrWhiteSpace(prefix))
                prefix = "DEPT";
            return $"{prefix}-{Guid.NewGuid().ToString().Substring(0, 4)}";
        }
        public async Task<Dictionary<string, Guid>> ResolveAndCreateDepartments(List<string> departmentNames)
        {
            // Get all existing departments
            var allExisting = await _SD_NemoDbContext.Departments.ToListAsync();
            
            // Create a case-insensitive lookup: normalized name -> (actual DB name, ID)
            var existingLookup = new Dictionary<string, (string ActualName, Guid Id)>(StringComparer.OrdinalIgnoreCase);
            foreach (var dept in allExisting)
            {
                var normalizedKey = dept.DepartmentName.ToLowerInvariant();
                if (!existingLookup.ContainsKey(normalizedKey))
                {
                    existingLookup[normalizedKey] = (dept.DepartmentName, dept.DepartmentId);
                }
            }

            var resultDict = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
            var departmentsToAdd = new List<Department>();
            var normalizedToGuid = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase); // normalized -> Guid mapping

            // First pass: resolve all unique normalized names
            foreach (var inputName in departmentNames)
            {
                if (string.IsNullOrWhiteSpace(inputName))
                    continue;

                var normalizedInput = inputName.ToLowerInvariant();

                // Skip if we already processed this normalized name
                if (normalizedToGuid.ContainsKey(normalizedInput))
                    continue;

                // Check if department exists in DB (case-insensitive)
                if (existingLookup.TryGetValue(normalizedInput, out var existing))
            {
                    // Use existing department ID
                    normalizedToGuid[normalizedInput] = existing.Id;
                }
                else
                {
                    // Need to create new department - use the first occurrence's exact casing
                var newDept = new Department
                {
                    DepartmentId = Guid.NewGuid(),
                        DepartmentName = inputName,
                        DepartmentCode = GenerateDepartmentCode(inputName),
                        Status = 1
                };
                    departmentsToAdd.Add(newDept);
                    normalizedToGuid[normalizedInput] = newDept.DepartmentId;
                }
            }

            // Second pass: populate result dictionary with all input variations mapped to their normalized Guid
            foreach (var inputName in departmentNames)
            {
                if (string.IsNullOrWhiteSpace(inputName))
                    continue;

                var normalizedInput = inputName.ToLowerInvariant();
                if (normalizedToGuid.TryGetValue(normalizedInput, out var guid))
                {
                    resultDict[inputName] = guid; // Case-insensitive dictionary, so "Accounts" and "accounts" both work
                }
            }

            // Bulk insert new departments only if any
            if (departmentsToAdd.Any())
            {
                await _SD_NemoDbContext.Departments.AddRangeAsync(departmentsToAdd);
            await _SD_NemoDbContext.SaveChangesAsync();
            }

            // Return a case-insensitive dictionary so lookups work regardless of casing
            return new Dictionary<string, Guid>(resultDict, StringComparer.OrdinalIgnoreCase);
        }

        public async Task<Dictionary<string, Guid>> ResolveAndCreateDesignations(List<string> designationNames)
        {
            // Get all existing designations and use case-insensitive comparison
            var allExisting = await _SD_NemoDbContext.Designations.ToListAsync();

            var resultDict = new Dictionary<string, Guid>();
            var designationsToAdd = new List<Designation>();

            foreach (var inputName in designationNames)
            {
                // Check if designation exists (case-insensitive)
                var existingDesg = allExisting.FirstOrDefault(d => 
                    string.Equals(d.DesignationName, inputName, StringComparison.OrdinalIgnoreCase));

                if (existingDesg != null)
                {
                    // Use existing designation ID
                    resultDict[inputName] = existingDesg.Id;
                }
                else
                {
                    // Check if we already have this in our "to add" list (case-insensitive)
                    var existingToAdd = designationsToAdd.FirstOrDefault(d => 
                        string.Equals(d.DesignationName, inputName, StringComparison.OrdinalIgnoreCase));

                    if (existingToAdd != null)
                    {
                        resultDict[inputName] = existingToAdd.Id;
                    }
                    else
                    {
                        // Create new designation
                var newDesg = new Designation
                {
                    Id = Guid.NewGuid(),
                            DesignationName = inputName,
                            Status = 1
                };
                        designationsToAdd.Add(newDesg);
                        resultDict[inputName] = newDesg.Id;
                    }
                }
            }

            // Bulk insert new designations
            if (designationsToAdd.Any())
            {
                await _SD_NemoDbContext.Designations.AddRangeAsync(designationsToAdd);
            await _SD_NemoDbContext.SaveChangesAsync();
            }

            // Return a case-insensitive dictionary so lookups work regardless of casing
            return new Dictionary<string, Guid>(resultDict, StringComparer.OrdinalIgnoreCase);
        }

        public async Task<Dictionary<string, Guid>> ResolveAndCreateMinimumWages(List<string> wageNames)
        {
            // Get all existing minimum wages and use case-insensitive comparison
            var allExisting = await _SD_NemoDbContext.MinimumWagesCategories.ToListAsync();

            var resultDict = new Dictionary<string, Guid>();
            var wagesToAdd = new List<MinimumWagesCategory>();

            foreach (var inputName in wageNames)
            {
                // Check if minimum wage exists (case-insensitive)
                var existingWage = allExisting.FirstOrDefault(w => 
                    string.Equals(w.MinimumWagesCategoryName, inputName, StringComparison.OrdinalIgnoreCase));

                if (existingWage != null)
                {
                    // Use existing minimum wage ID
                    resultDict[inputName] = existingWage.Id;
                }
                else
                {
                    // Check if we already have this in our "to add" list (case-insensitive)
                    var existingToAdd = wagesToAdd.FirstOrDefault(w => 
                        string.Equals(w.MinimumWagesCategoryName, inputName, StringComparison.OrdinalIgnoreCase));

                    if (existingToAdd != null)
                    {
                        resultDict[inputName] = existingToAdd.Id;
                    }
                    else
                    {
                        // Create new minimum wage
                var newWage = new MinimumWagesCategory
                {
                    Id = Guid.NewGuid(),
                            MinimumWagesCategoryName = inputName,
                            Status = 1
                };
                        wagesToAdd.Add(newWage);
                        resultDict[inputName] = newWage.Id;
                    }
                }
            }

            // Bulk insert new minimum wages
            if (wagesToAdd.Any())
            {
                await _SD_NemoDbContext.MinimumWagesCategories.AddRangeAsync(wagesToAdd);
            await _SD_NemoDbContext.SaveChangesAsync();
            }

            // Return a case-insensitive dictionary so lookups work regardless of casing
            return new Dictionary<string, Guid>(resultDict, StringComparer.OrdinalIgnoreCase);
        }

        public async Task<Dictionary<string, Guid>> ResolveAndCreateLocations(List<string> names, int locationTypeId, Dictionary<string, Guid>? parentDict = null)
        {
            var result = new Dictionary<string, Guid>();

            // Determine LocationType name based on locationTypeId
            string locationTypeName = locationTypeId switch
            {
                1 => "Country",
                2 => "State",
                3 => "City",
                _ => $"LocationType_{locationTypeId}"
            };

            // Find LocationType by name first (more reliable than ID)
            var locationType = await _SD_NemoDbContext.LocationTypes
                .FirstOrDefaultAsync(lt => lt.LocationTypeName == locationTypeName);

            int actualLocationTypeId = locationTypeId;

            if (locationType == null)
            {
                // Try to find by ID as fallback
                locationType = await _SD_NemoDbContext.LocationTypes
                    .FirstOrDefaultAsync(lt => lt.Id == locationTypeId);

                if (locationType == null)
                {
                    // Create the LocationType if it doesn't exist
                    // Note: Since Id is auto-generated, we can't set it manually
                    // We'll create it and use the generated ID
                    locationType = new LocationType
                    {
                        LocationTypeName = locationTypeName,
                        Status = 1,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow,
                        CreatedBy = "system",
                        ModifiedBy = "system"
                    };

                    _SD_NemoDbContext.LocationTypes.Add(locationType);
                    await _SD_NemoDbContext.SaveChangesAsync();
                }
            }

            // Use the actual LocationType ID (either found or newly created)
            actualLocationTypeId = locationType.Id;

            // Batch query existing locations
            var existingLocations = await _SD_NemoDbContext.Locations
                .Where(l => names.Contains(l.LocationName) && l.LocationTypeId == actualLocationTypeId)
                .ToListAsync();

            var existingDict = existingLocations.ToDictionary(l => l.LocationName, l => l.Id);

            var locationsToAdd = new List<Location>();

            foreach (var name in names)
            {
                if (existingDict.ContainsKey(name))
                {
                    result[name] = existingDict[name];
                    continue;
                }

                var newLoc = new Location
                {
                    LocationName = name,
                    LocationTypeId = actualLocationTypeId,
                    ParentLocationId = parentDict != null && parentDict.ContainsKey(name) ? parentDict[name] : null,
                    Status = 1,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = "system",
                    ModifiedBy = "system",
                };

                locationsToAdd.Add(newLoc);
                result[name] = newLoc.Id; // Will be updated after save
            }

            // Batch insert new locations
            if (locationsToAdd.Any())
            {
                await _SD_NemoDbContext.Locations.AddRangeAsync(locationsToAdd);
                await _SD_NemoDbContext.SaveChangesAsync();

                // Update result dictionary with actual IDs after save
                foreach (var loc in locationsToAdd)
                {
                    result[loc.LocationName] = loc.Id;
                }
            }

            return result;
        }

        public async Task<List<Guid>> ValidateLocationIdsExist(List<Guid> locationIds)
        {
            if (locationIds == null || !locationIds.Any())
                return new List<Guid>();

            var existingIds = await _SD_NemoDbContext.Locations
                .Where(l => locationIds.Contains(l.Id))
                .Select(l => l.Id)
                .ToListAsync();

            return existingIds;
        }





        public async Task<EmployeeBasicDetail> CreateEmployeeCommon(EmployeeBasicDetail tblEmployeeBasicDetail)
        {
            await _SD_NemoDbContext.AddAsync(tblEmployeeBasicDetail);
            await _SD_NemoDbContext.SaveChangesAsync();

            await AssignDefaultShiftAsync(tblEmployeeBasicDetail);
            await CreateDefaultAttendanceSourceAsync(tblEmployeeBasicDetail);

            var result = await _SD_NemoDbContext.EmployeeBasicDetails
                .Include(e => e.Designation)
                .Include(e => e.Department)
                .Include(e => e.MinimumWagesCategory)
                .FirstOrDefaultAsync(e => e.EmployeeId == tblEmployeeBasicDetail.EmployeeId);
            return result!;
        }


    public async Task<List<EmployeeBasicDetail>> BulkInsertEmployeeBasicsAsync(List<EmployeeBasicDetail> basics)
    {
        var ownsTransaction = _SD_NemoDbContext.Database.CurrentTransaction == null;
        IDbContextTransaction? transaction = null;

        try
        {
            if (ownsTransaction)
            {
                transaction = await _SD_NemoDbContext.Database.BeginTransactionAsync();
            }

            // CRITICAL: Insert WITHOUT IncludeGraph to prevent relationship mixing
            // Nested collections will be inserted separately after parent entities
            await _SD_NemoDbContext.BulkInsertAsync(basics, new BulkConfig { IncludeGraph = false });

            // Auto-assign default shift and attendance source for each inserted employee
            var branchIds = basics.Select(b => b.CompanyBranchId).Distinct().ToList();

            // Get all shifts for the branches, then process in memory to get the first by CreatedDate
            var allShifts = await _SD_NemoDbContext.Shifts
                .AsNoTracking()
                .Where(s => branchIds.Contains(s.CompanyBranchId))
                .ToListAsync();

            var defaultShifts = allShifts
                .GroupBy(s => s.CompanyBranchId)
                .Select(g => g.OrderBy(s => s.CreatedDate).First())
                .ToDictionary(s => s.CompanyBranchId, s => s);

            // Get all attendance sources for the branches, then process in memory to get the first by CreatedDate
            var allAttendanceSources = await _SD_NemoDbContext.AttendenceSources
                .AsNoTracking()
                .Where(a => branchIds.Contains(a.CompanyBranchId) && a.Status == 1)
                .ToListAsync();

            var defaultAttendanceSources = allAttendanceSources
                .GroupBy(a => a.CompanyBranchId)
                .Select(g => g.OrderBy(a => a.CreatedDate).First())
                .ToDictionary(a => a.CompanyBranchId, a => a);

            var allocationsToAdd = new List<ShiftAllocation>();
            var attendanceSourcesToAdd = new List<EmployeeAttendanceSource>();

            foreach (var basic in basics)
            {
                // Shift allocation
                if (defaultShifts.TryGetValue(basic.CompanyBranchId, out var shift))
                {
                    allocationsToAdd.Add(new ShiftAllocation
                    {
                        ShiftAllocationID = Guid.NewGuid(),
                        EmployeeId = basic.EmployeeId,
                        ShiftID = shift.ShiftID,
                        EffectiveDate = (basic.DateOfJoining ?? DateTime.UtcNow).Date,
                        Status = 1,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow,
                        CreatedBy = string.IsNullOrWhiteSpace(basic.CreatedBy) ? "system" : basic.CreatedBy,
                        ModifiedBy = string.IsNullOrWhiteSpace(basic.ModifiedBy) ? "system" : basic.ModifiedBy
                    });
                }

                // Attendance source
                if (defaultAttendanceSources.TryGetValue(basic.CompanyBranchId, out var source))
                {
                    attendanceSourcesToAdd.Add(new EmployeeAttendanceSource
                    {
                        EmployeeAttendanceSouceId = Guid.NewGuid(),
                        EmployeeId = basic.EmployeeId,
                        SourceID = source.SourceID,
                        BiometricCode = null,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow,
                        CreatedBy = string.IsNullOrWhiteSpace(basic.CreatedBy) ? "system" : basic.CreatedBy,
                        ModifiedBy = string.IsNullOrWhiteSpace(basic.ModifiedBy) ? "system" : basic.ModifiedBy
                    });
                }
            }

            // Use BulkInsertAsync instead of AddRangeAsync + SaveChangesAsync to work properly with transactions
            if (allocationsToAdd.Any())
                await _SD_NemoDbContext.BulkInsertAsync(allocationsToAdd);

            if (attendanceSourcesToAdd.Any())
                await _SD_NemoDbContext.BulkInsertAsync(attendanceSourcesToAdd);

            if (ownsTransaction && transaction != null)
            {
                await transaction.CommitAsync();
            }
        }
        catch
        {
            if (ownsTransaction && transaction != null)
            {
                await transaction.RollbackAsync();
            }
            throw;
        }

        return basics;
    }

    public async Task BulkInsertEmployeePersonalsAsync(List<EmployeePersonalDetail> personals)
    {
        await _SD_NemoDbContext.BulkInsertAsync(personals);
    }

    public async Task BulkInsertEmployeeContactsAsync(List<EmployeeContactDetail> contacts)
    {
        await _SD_NemoDbContext.BulkInsertAsync(contacts);
    }


    public async Task<List<EmployeedataDto>> GetAllEmployeeReportsAsync(Guid? companyBranchId = null)
        {
            var dtoList = await _SD_NemoDbContext.EmployeeBasicDetails
                .AsNoTracking()
                .Where(e => (companyBranchId == null || e.CompanyBranchId == companyBranchId) && e.Status == 1 && e.CompanyBranch.Status == 1)
                .Select(employee => new EmployeedataDto
                {
                    EmployeeId = employee.EmployeeId,
                    CompanyId = employee.CompanyId,
                    CompanyBranchId = employee.CompanyBranchId,
                    Branchname = employee.CompanyBranch.CompanyBranchName,
                    EmployeeCode = employee.EmployeeCode,
                    EmployeeFirstName = employee.EmployeeFirstName,
                    EmployeeMiddleName = employee.EmployeeMiddleName,
                    EmployeeLastName = employee.EmployeeLastName,
                    DateOfJoining = employee.DateOfJoining,
                    DateOfExit = employee.DateOfExit,
                    DesignationId = employee.DesignationId,
                    DesignationName = employee.Designation.DesignationName,
                    DepartmentId = employee.DepartmentId,
                    DepartmentName = employee.Department.DepartmentName,
                    MinimumWagesCategoryId = employee.MinimumWagesCategoryId,
                    MinimumWagesCategoryName = employee.MinimumWagesCategory.MinimumWagesCategoryName,
                    Status = employee.Status,

                    employepersonaldetailsdtos = employee.EmployeePersonalDetails
                        .Select(p => new Employepersonaldetailsdto
                        {
                            EmployeePersonalDetailsId = p.EmployeePersonalDetailsId,
                            EmployeeDob = p.EmployeeDob,
                            GenderId = p.GenderId.ToString(),
                            MaritalStatus = p.MaritalStatus,
                            EmployeeNationality = p.EmployeeNationality,
                            EmployeeBloodGroup = p.EmployeeBloodGroup,
                            EmployeePhoto = p.EmployeePhoto
                        }).ToList(),

                    Employees = employee.EmployeeContactDetails
                        .Select(c => new EmployeecontactReportsDto
                        {
                            WorkEmail = c.Email,
                            PersonalEmail = c.PersonalEmailId,
                            PrimaryMobileNo = c.PrimaryMobileNo,
                            SecondaryMobileNo = c.SecondaryMobileNo,
                            WorkPhoneNo = c.WorkPhoneNo,
                            ExtensionNo = c.ExtensionNo
                        }).ToList(),

                    employeeAddresssdtos = employee.AddressDetailes
                        .Select(a => new EmployeeAddresssdto
                        {
                            AddressType = a.AddressType,
                            Country = a.Country != null ? a.Country.LocationName : null,
                            State = a.State != null ? a.State.LocationName : null,
                            City = a.City != null ? a.City.LocationName : null,
                            Address = a.AddressLine,
                            Pincode = a.PinCode
                        }).ToList(),

                    EmployeeBankDetails = employee.EmployeeBankDetails
                        .Select(b => new EmployeeBankDetaillsdto
                        {
                            AccountNumber = b.AccountNumber,
                            Bank = b.Bank, 
                            IfscCode = b.Ifsccode,
                            AccountType = b.AccountType,
                            AccountHolderName = b.AccountHolderName,
                            BranchName = b.BranchName,
                            BranchAddress = b.BranchAddress,
                            MicrCode = b.MicrCode,
                            PaymentType = b.PaymentType
                        }).ToList(),

                    FamilyDetails = employee.EmployeeFamilyDetails
                        .Select(f => new EmployeeFamilyDetaielDto
                        {
                            EmployeeFamilyId = f.EmployeeFamilyId,
                            MemberName = f.MemberName,
                            MemberRelation = f.MemberRelation,
                            MemberDob = f.MemberDob
                        }).ToList(),

                    employeeEducationreports = employee.EmployeeEducationDetails
                        .Select(ed => new EmployeeEducationreport
                        {
                            Qualification = ed.EmployeeQualification,
                            YearOfPassing = ed.EmployeeYearOfPassing,
                            BoardOrUniversity = ed.EmployeeBoardOrUniversity,
                            Percentage = ed.EmployeePercentageSecured,
                            Cgpa = ed.EmployeePercentageSecured
                        }).ToList(),

                    EmployeeStatutoryIdentityNos = employee.EmployeeStatutoryIdentityNo
                        .Select(s => new Employeestuatory
                        {
                            PanNo = s.EmployeePanno,
                            PfNo = s.EmployeePfno,
                            UanNo = s.EmployeeUanno,
                            EsiNo = s.EmployeeEsino
                        }).ToList(),

                    itPreviousEmploymentDtos = employee.ItPreviousEmployments
                        .Select(pe => new ItPreviousEmploymentsDto
                        {
                            UtilityFinancialYearId = pe.UtilityFinancialYearId,
                            EmployeeId = pe.EmployeeId,
                            IncomeAfterExemptions = pe.IncomeAfterExemptions,
                            IncomeTaxAmount = pe.IncomeTaxAmount,
                            ProfessionalTaxAmount = pe.ProfessionalTaxAmount,
                            EmployeePfamount = pe.EmployeePfamount,
                            LeaveEncashmentAmountExemptions = pe.LeaveEncashmentAmountExemptions
                        }).ToList(),

                    Employeepfdetail = employee.EmployeePfDetails
                        .Select(pf => new EmployeePfDetailsDto
                        {
                            EmployeePfApplicable = pf.EmployeePfApplicable,
                            EmployeePfEffectiveDate = pf.EmployeePfEffectiveDate,
                            IncludeEdliInCtcOverruleCompanyValue = pf.IncludeEdliInCtcOverruleCompanyValue,
                            IncludePfAdminChargesInCtcOverruleCompanyValue = pf.IncludePfAdminChargesInCtcOverruleCompanyValue,
                            IncludePfEmployerContributionInCtcOverruleCompanyValue = pf.IncludePfEmployerContributionInCtcOverruleCompanyValue,
                            PfCalculationOn = pf.PfCalculationOn,
                            PfOverridableEmployee = pf.PfOverridableEmployee,
                            EmployerContributionCalculate = pf.EmployerContributionCalculate,
                            EmployeeContributionCalculate = pf.EmployeeContributionCalculate
                        }).ToList(),

                    employeeVpfDetailDtos = employee.EmployeeVpfDetails
                        .Select(v => new EmployeeVpfDetailsDto
                        {
                            EmployeeVpfEffectiveDate = v.EmployeeVpfEffectiveDate,
                            EmployeeVpfFixedOrPercent = v.EmployeeVpfFixedOrPercent,
                            EmployeeVpfAmount = v.EmployeeVpfAmount,
                            EmployeeVpfPercent = v.EmployeeVpfPercent
                        }).ToList(),

                    employeeEsiDetailRequestDtos = employee.EmployeeEsiDetails
                        .Select(esi => new EmployeeEsiDetailRequestsDto
                        {
                            EmployeeEsiEffectiveDate = esi.EmployeeEsiEffectiveDate,
                            IncludeEsiEmployerContributionInCtcOverruleCompanyValue = esi.IncludeEsiEmployerContributionInCtcOverruleCompanyValue
                        }).ToList(),

                    pfPreviousEmployeeDetaillDtos = employee.PfPreviousEmployeeDetails
                        .Select(pp => new PfPreviousEmployeeDetaillDto
                        {
                            PfPreviousEmployeeDetailId = pp.PfPreviousEmployeeDetailId,
                            EmployeeId = pp.EmployeeId,
                            CompanyName = pp.CompanyName,
                            UANnumber = pp.UANnumber,
                            DateOfJoining = pp.DateOfJoining,
                            DateOfExit = pp.DateOfExit,
                            IsEPFapplicable = pp.IsEPFapplicable,
                            TotalWorkingExperience = pp.TotalWorkingExperience,
                            Status = pp.Status
                        }).ToList()
                })
                .ToListAsync();

            return dtoList;
        }




        public async Task<List<EmployeeSelectResponseDto>> GetAllEmployeeBankAndStatutoryAsync()
        {
            var employees = await _SD_NemoDbContext.EmployeeBasicDetails
                .Include(x => x.EmployeeBankDetails)
                .Include(x => x.EmployeeStatutoryIdentityNo)
                .Where(e => e.Status == 1 && e.CompanyBranch.Status == 1)
                .ToListAsync();

            var result = employees.Select(employee => new EmployeeSelectResponseDto
            {
                EmployeeId = employee.EmployeeId,
                EmployeeBankDetails = employee.EmployeeBankDetails?.Select(b => new EmployeeBankDetailDtos
                {
                    AccountNumber = b.AccountNumber,
                    Ifsccode = b.Ifsccode,
                    AccountHolderName = b.AccountHolderName,
                    BranchName = b.BranchName
                }).ToList(),

                EmployeeStatutoryIdentityNos = employee.EmployeeStatutoryIdentityNo?.Select(s => new EmployeeStatutoryIdentityNoDtos
                {
                    EmployeePanno = s.EmployeePanno,
                    EmployeePfno = s.EmployeePfno,
                    EmployeeUanno = s.EmployeeUanno,
                    EmployeeEsino = s.EmployeeEsino
                }).ToList()
            }).ToList();

            return result;
        }




        public async Task<List<string>> GetAllEmployeeColumnNamesAsync()
        {
            var columns = new List<string>
         {
        nameof(EmployeeBankDetailDtos.AccountNumber),
        nameof(EmployeeBankDetailDtos.Ifsccode),
        nameof(EmployeeBankDetailDtos.AccountHolderName),
        nameof(EmployeeBankDetailDtos.BranchName),
        nameof(EmployeeBankDetailDtos.BranchAddress),
        nameof(EmployeeBankDetailDtos.IBANNumber),
        nameof(EmployeeBankDetailDtos.MicrCode),
        nameof(EmployeeBankDetailDtos.Bank),
        nameof(EmployeeBankDetailDtos.AccountType),
        nameof(EmployeeStatutoryIdentityNoDtos.EmployeePanno),
        nameof(EmployeeStatutoryIdentityNoDtos.EmployeePfno),
        nameof(EmployeeStatutoryIdentityNoDtos.EmployeeUanno),
        nameof(EmployeeStatutoryIdentityNoDtos.EmployeeEsino)
        };

            return columns;
        }

        public async Task<List<string>> GetAllEmployeeEmailsAsync()
        {
            // Query emails only for active employees in active branches
            return await _SD_NemoDbContext.Employees
                .AsNoTracking()
                .Where(e => !string.IsNullOrWhiteSpace(e.Email) && 
                            e.EmployeeContactDetailes.Any(ecd => ecd.EmployeeBasicDetail.Status == 1 && ecd.EmployeeBasicDetail.CompanyBranch.Status == 1))
                .Select(e => e.Email!.Trim())
                .Distinct()
                .OrderBy(email => email)
                .ToListAsync();
        }

        public async Task<List<EmployeeCodeName>> GetEmployeeNamesWithCodesAsync()
        {
            var employees = await _SD_NemoDbContext.EmployeeBasicDetails
                .AsNoTracking()
                .Where(e => e.Status == 1 && e.CompanyBranch.Status == 1)
                .Select(e => new
                {
                    e.EmployeeId,
                    e.EmployeeCode,
                    e.EmployeeFirstName,
                    e.EmployeeMiddleName,
                    e.EmployeeLastName
                })
                .ToListAsync();

            return employees
                .Select(e => new EmployeeCodeName
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeCode = e.EmployeeCode,
                    EmployeeName = string.Join(" ", new[]
                    {
                        e.EmployeeFirstName,
                        e.EmployeeMiddleName,
                        e.EmployeeLastName
                    }.Where(part => !string.IsNullOrWhiteSpace(part)))
                })
                .OrderBy(e => e.EmployeeName)
                .ToList();
        }





        //EmployeePersonal common..............x....................x.....................x.................x......................................x.......................x.............x

        public async Task<EmployeePersonalDetail> CreateEmployeeCommon(EmployeePersonalDetail tblEmployeePersonalDetail)
        {
            await _SD_NemoDbContext.AddAsync(tblEmployeePersonalDetail);
            await _SD_NemoDbContext.SaveChangesAsync();
            return tblEmployeePersonalDetail;
        }



        public async Task<List<EmployeePersonalDetail>> BulkInsertPersonalDetails(List<EmployeePersonalDetail> personalEntities)
        {
            await _SD_NemoDbContext.EmployeePersonalDetails.AddRangeAsync(personalEntities);
            await _SD_NemoDbContext.SaveChangesAsync();
            return personalEntities;
        }



        public async Task<List<EmployeePersonalDetail>> EmployeeBasicDetailAndPersonalListAsync()
        {
            // Optimized query with split query to avoid cartesian explosion
            // Note: For maximum performance, consider using EmployeeBasicDetailAndPersonalListOptimizedAsync()
            // which projects directly to DTOs, avoiding entity materialization and mapping overhead
            
            return await _SD_NemoDbContext.EmployeePersonalDetails
                .Where(E => E.EmployeeBasicDetail != null && E.EmployeeBasicDetail.Status == 1)
                .Include(E => E.EmployeeBasicDetail)
                    .ThenInclude(D => D.Designation)
                .Include(E => E.EmployeeBasicDetail)
                    .ThenInclude(D => D.Department)
                .Include(E => E.EmployeeBasicDetail)
                    .ThenInclude(D => D.CompanyBranch)
                .Include(E => E.EmployeeBasicDetail)
                    .ThenInclude(D => D.Company)
                .Include(E => E.EmployeeBasicDetail)
                    .ThenInclude(B => B.EmployeeBankDetails!)
                        .ThenInclude(BM => BM.BankMaster)
                .Include(E => E.EmployeeBasicDetail)
                    .ThenInclude(A => A.AddressDetailes!)
                        .ThenInclude(C => C.Country)
                .Include(E => E.EmployeeBasicDetail)
                    .ThenInclude(A => A.AddressDetailes!)
                        .ThenInclude(S => S.State)
                .Include(E => E.EmployeeBasicDetail)
                    .ThenInclude(A => A.AddressDetailes!)
                        .ThenInclude(C => C.City)
                .Include(E => E.EmployeeBasicDetail)
                    .ThenInclude(C => C.EmployeeContactDetails)
                .Include(E => E.EmployeeBasicDetail)
                    .ThenInclude(S => S.EmployeeStatutoryIdentityNo)
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task CreateEmployeeContacts(List<EmployeeContactDetail> contacts)
        {
            await _SD_NemoDbContext.EmployeeContactDetails.AddRangeAsync(contacts);
            await _SD_NemoDbContext.SaveChangesAsync();
        }


        public async Task<List<EmployeeContactDetail>> BulkInsertContactDetails(List<EmployeeContactDetail> contacts)
        {
            await _SD_NemoDbContext.EmployeeContactDetails.AddRangeAsync(contacts);
            await _SD_NemoDbContext.SaveChangesAsync();
            return contacts;
        }

        public async Task<List<EmployeeContactDetail>> BulkUpdateContactDetails(List<EmployeeContactDetail> contacts)
        {
            if (contacts == null || !contacts.Any())
                return new List<EmployeeContactDetail>();

            // Get all unique employee IDs and contact IDs from the incoming contacts
            var employeeIds = contacts.Select(c => c.EmployeeId).Distinct().ToList();
            var contactIds = contacts.Where(c => c.EmployeeContactDetailsId != Guid.Empty)
                .Select(c => c.EmployeeContactDetailsId)
                .Distinct()
                .ToList();

            // Fetch existing contacts for these employees
            var existingContacts = await _SD_NemoDbContext.EmployeeContactDetails
                .Where(c => employeeIds.Contains(c.EmployeeId) || contactIds.Contains(c.EmployeeContactDetailsId))
                .ToListAsync();

            var contactsToInsert = new List<EmployeeContactDetail>();
            var contactsToUpdate = new List<EmployeeContactDetail>();

            foreach (var newContact in contacts)
            {
                EmployeeContactDetail? existingContact = null;

                // Match by EmployeeContactDetailsId (required for updates)
                if (newContact.EmployeeContactDetailsId != Guid.Empty)
                {
                    existingContact = existingContacts.FirstOrDefault(ec => ec.EmployeeContactDetailsId == newContact.EmployeeContactDetailsId);
                }

                if (existingContact != null)
                {
                    // Update existing contact (Email and PrimaryMobileNo are not updated)
                    existingContact.PersonalEmailId = newContact.PersonalEmailId;
                    existingContact.SecondaryMobileNo = newContact.SecondaryMobileNo;
                    existingContact.WorkPhoneNo = newContact.WorkPhoneNo;
                    existingContact.FloorNumber = newContact.FloorNumber;
                    existingContact.SeatingType = newContact.SeatingType;
                    existingContact.ExtensionNo = newContact.ExtensionNo;
                    existingContact.Remark = newContact.Remark;
                    existingContact.Status = newContact.Status;
                    existingContact.ModifiedDate = DateTime.UtcNow;
                    existingContact.ModifiedBy = !string.IsNullOrWhiteSpace(newContact.ModifiedBy) ? newContact.ModifiedBy : "System";
                    contactsToUpdate.Add(existingContact);
                }
                else
                {
                    // Insert new contact - ensure audit fields are set
                    if (newContact.EmployeeContactDetailsId == Guid.Empty)
                        newContact.EmployeeContactDetailsId = Guid.NewGuid();
                    if (string.IsNullOrWhiteSpace(newContact.CreatedBy))
                        newContact.CreatedBy = "System";
                    if (string.IsNullOrWhiteSpace(newContact.ModifiedBy))
                        newContact.ModifiedBy = "System";
                    if (newContact.CreatedDate == default(DateTime))
                        newContact.CreatedDate = DateTime.UtcNow;
                    if (newContact.ModifiedDate == default(DateTime))
                        newContact.ModifiedDate = DateTime.UtcNow;

                    contactsToInsert.Add(newContact);
                }
            }

            // Update existing contacts
            if (contactsToUpdate.Any())
            {
                _SD_NemoDbContext.EmployeeContactDetails.UpdateRange(contactsToUpdate);
            }

            // Insert new contacts using BulkInsertAsync for better performance
            if (contactsToInsert.Any())
            {
                await _SD_NemoDbContext.BulkInsertAsync(contactsToInsert);
            }

            // Save changes for updates (BulkInsertAsync handles its own save)
            if (contactsToUpdate.Any())
            {
                await _SD_NemoDbContext.SaveChangesAsync();
            }

            // Return all contacts (both updated and newly inserted)
            return contactsToUpdate.Concat(contactsToInsert).ToList();
        }



        public async Task InsertTenantEmployee(Employee identityEmployee, string tenantSchema)
        {
            var sql = $@"
            INSERT INTO [{tenantSchema}].Employees 
            (Id, FirstName, LastName, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed,
             PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled,
             LockoutEnd, LockoutEnabled, AccessFailedCount, TenantSchema)
            VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12,@p13,@p14,@p15,@p16,@p17)";

            await _SD_NemoDbContext.Database.ExecuteSqlRawAsync(sql,
                identityEmployee.Id,
                identityEmployee.FirstName,
                identityEmployee.LastName,
                identityEmployee.UserName,
                identityEmployee.NormalizedUserName,
                identityEmployee.Email,
                identityEmployee.NormalizedEmail,
                identityEmployee.EmailConfirmed,
                identityEmployee.PasswordHash,
                identityEmployee.SecurityStamp,
                identityEmployee.ConcurrencyStamp,
                identityEmployee.PhoneNumber,
                identityEmployee.PhoneNumberConfirmed,
                identityEmployee.TwoFactorEnabled,
                identityEmployee.LockoutEnd,
                identityEmployee.LockoutEnabled,
                identityEmployee.AccessFailedCount,
                identityEmployee.TenantSchema
            );
        }

        //Employee..................x...................x.................x...........................x.............................x.....................x......................x


        public async Task<EmployeeBasicDetail> CreateEmployeeBasicDetail(EmployeeBasicDetail tblEmployeeBasicDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeBasicDetail);
            _SD_NemoDbContext.SaveChanges();

            await AssignDefaultShiftAsync(tblEmployeeBasicDetail);
            await CreateDefaultAttendanceSourceAsync(tblEmployeeBasicDetail);

            return tblEmployeeBasicDetail;
        }


        public async Task<List<EmployeeBasicDetail>> BulkInsertBasicDetails(List<EmployeeBasicDetail> basics)
        {
            await _SD_NemoDbContext.EmployeeBasicDetails.AddRangeAsync(basics);
            await _SD_NemoDbContext.SaveChangesAsync();
            return basics;
        }








        //// Employe Contact Detail.................x......x...........x..............x......x.........x..


        public async Task<EmployeeContactDetail> CreateEmployeeContactDetail(EmployeeContactDetail tblEmployeeContactDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeContactDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeContactDetail;
        }

         
        public async Task<int?> GetRetentionYearsAsync(string tableName)
        {
            var setting = await _SD_NemoDbContext.DataRetentionSettings
                .FirstOrDefaultAsync(x => x.TableName == tableName);
            return setting?.RetentionYears;
        }


        public async Task<DataRetentionSetting> GetRetentionSettingAsync(string tableName)
        {
            var data = await _SD_NemoDbContext.DataRetentionSettings
                .FirstOrDefaultAsync(x => x.TableName == tableName);
            return data;
        }



        public async Task<List<EmployeeContactDetail>> GetOldEmployeeContactsAsync(DateTime cutoffDate)
        {
            return await _SD_NemoDbContext.EmployeeContactDetails
                .Where(e => e.CreatedDate < cutoffDate)
                .ToListAsync();
        }




        public async Task AddHistoryRecordsAsync(List<Hist_EmployeeContactDetailes> historyData)
        {
            await _SD_NemoDbContext.Hist_EmployeeContactDetailes.AddRangeAsync(historyData);
        }

        public void RemoveOldContacts(List<EmployeeContactDetail> oldContacts)
        {
            _SD_NemoDbContext.EmployeeContactDetails.RemoveRange(oldContacts);
        }

        public async Task SaveChangesAsync()
        {
            await _SD_NemoDbContext.SaveChangesAsync();
        }




        public async Task AddOrUpdateRetentionSettingAsync(string tableName, int years)
        {
            var setting = await _SD_NemoDbContext.DataRetentionSettings
                .FirstOrDefaultAsync(x => x.TableName == tableName);

            if (setting == null)
            {
                setting = new DataRetentionSetting
                {
                    TableName = tableName,
                    RetentionYears = years
                };
                _SD_NemoDbContext.DataRetentionSettings.Add(setting);
            }
            else
            {
                setting.RetentionYears = years;
                setting.UpdatedOn = DateTime.UtcNow;
                _SD_NemoDbContext.DataRetentionSettings.Update(setting);
            }

            await _SD_NemoDbContext.SaveChangesAsync();
        }





        public List<EmployeeContactDetail> EmployeeContactDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeContactDetails.ToList();
        }

        public List<EmployeeContactDetail> EmployeeContactDetailListByEmployeeId(Guid EmployeeId)
        {
            var EmployeeContactDetail = _SD_NemoDbContext.EmployeeContactDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return EmployeeContactDetail;
        }




        public async Task<EmployeeContactDetail> EmployeeContactDetailById(Guid GuidEmployeeContactDetailsId)
        {

            var employee = await _SD_NemoDbContext.EmployeeContactDetails.FindAsync(GuidEmployeeContactDetailsId);

            return employee;

        }
        public async Task<EmployeeContactDetail> EmployeeContactDetailUpdate(EmployeeContactDetail tblEmployeeContactDetail)
        {
            _SD_NemoDbContext.Entry(tblEmployeeContactDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeContactDetail;
        }

        public async Task<bool> DeleteEmployeeContactDetail(Guid GuidEmployeeContactDetailsId)
        {
            var EmployeeToDelet = await _SD_NemoDbContext.EmployeeContactDetails.FirstOrDefaultAsync(x => x.EmployeeContactDetailsId == GuidEmployeeContactDetailsId);
            var result = _SD_NemoDbContext.EmployeeContactDetails.Remove(EmployeeToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


        //// Employe family Contact Detail.................x......x...........x..............x......x.........x..


        public async Task<EmployeeContactDetailsFamily> CreateEmployeeFamilyContactDetail(EmployeeContactDetailsFamily tblEmployeeContactDetailsFamily)
        {
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeContactDetailsFamily);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeContactDetailsFamily;
        }


        public async Task<List<EmployeeContactDetailsFamily>> BulkInsertContactFamilyDetails(List<EmployeeContactDetailsFamily> contactFamilies)
        {
            await _SD_NemoDbContext.EmployeeFamilyContactDetails.AddRangeAsync(contactFamilies);
            await _SD_NemoDbContext.SaveChangesAsync();
            return contactFamilies;
        }



        public List<EmployeeContactDetailsFamily> EmployeeFamilyContactDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeFamilyContactDetails.ToList();
        }


        public List<EmployeeContactDetailsFamily> EmployeeFamilyConatctDetailListbyEmployeeFamilyId(Guid EmployeeFamilyId)
        {
            var employeeFamilyDetail = _SD_NemoDbContext.EmployeeFamilyContactDetails.Where(x => x.EmployeeFamilyId == EmployeeFamilyId).ToList();
            return employeeFamilyDetail;
        }


        public async Task<EmployeeContactDetailsFamily> EmployeeFamilyContactDetailById(Guid GuidEmployeeContactDetailsFamilyId)
        {

            var employeeFamily = await _SD_NemoDbContext.EmployeeFamilyContactDetails.FindAsync(GuidEmployeeContactDetailsFamilyId);

            return employeeFamily;

        }
        public async Task<EmployeeContactDetailsFamily> EmployeeFamilyContactDetailUpdate(EmployeeContactDetailsFamily tblEmployeeContactDetailsFamily)
        {
            _SD_NemoDbContext.Entry(tblEmployeeContactDetailsFamily).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeContactDetailsFamily;
        }

        public async Task<bool> DeleteEmployeeFamilyContactDetail(Guid GuidEmployeeContactDetailsFamilyId)
        {
            var EmployeeFamilyToDelet = await _SD_NemoDbContext.EmployeeFamilyContactDetails.FirstOrDefaultAsync(x => x.Id == GuidEmployeeContactDetailsFamilyId);
            var result = _SD_NemoDbContext.EmployeeFamilyContactDetails.Remove(EmployeeFamilyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<object>> GetFamilyDetailsAsync(Guid employeeId)
        {
            var result = await _SD_NemoDbContext.EmployeeFamilyDetails
                .Where(f => f.EmployeeId == employeeId)
                .Select(f => new
                {
                    f.EmployeeFamilyId,
                    f.MemberName,
                    f.MemberRelation,
                    f.MemberDob,
                    f.EmployeeId,
                    f.Status,
                    ContactDetails = _SD_NemoDbContext.EmployeeFamilyContactDetails
                        .Where(c => c.EmployeeFamilyId == f.EmployeeFamilyId && c.Status == 1)
                        .Select(c => new
                        {
                            c.Id,
                            c.WorkEmailId,
                            c.PersonalEmailId,
                            c.PrimaryMobileNo,
                            c.SecondaryMobileNo,
                            c.WorkPhoneNo,
                            c.EmergencyContactNumber,
                            c.Remark,
                            c.Status
                        }).ToList()
                })
                .ToListAsync();

            return result.Cast<object>().ToList(); // Convert to object list for generic return
        }


        //// Employe Bank Contact Detail.................x......x...........x..............x......x.........x..



        public async Task<EmployeeBankDetail> CreateEmployeeBankDetail(EmployeeBankDetail tblEmployeeBankDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(tblEmployeeBankDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblEmployeeBankDetail;
        }


        public async Task<List<EmployeeBankDetail>> BulkInsertBankDetails(List<EmployeeBankDetail> bankDetails)
        {
            if (bankDetails == null || !bankDetails.Any())
                return new List<EmployeeBankDetail>();
            
            await _SD_NemoDbContext.BulkInsertAsync(bankDetails);
            return bankDetails;
        }


        public List<EmployeeBankDetail> EmployeeBankDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeBankDetails.ToList();
        }

        public List<EmployeeBankDetail> EmployeeBankDetailListByEmployeeId(Guid EmployeeId)
        {
            var employeeBankDetail = _SD_NemoDbContext.EmployeeBankDetails.Include(B =>B.BankMaster)
                .Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeeBankDetail;
        }




        public async Task<EmployeeBankDetail> EmployeeBankDetailById(Guid GuidEmployeeBankDetailsId)
        {

            var employeeBankDetail = await _SD_NemoDbContext.EmployeeBankDetails.FindAsync(GuidEmployeeBankDetailsId);

            return employeeBankDetail;

        }
        public async Task<EmployeeBankDetail> EmployeeBankDetailUpdate(EmployeeBankDetail tblEmployeeBankDetail)
        {
            _SD_NemoDbContext.Entry(tblEmployeeBankDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeBankDetail;
        }

        public async Task<bool> DeleteEmployeeBankDetail(Guid GuidEmployeeBankDetailsId)
        {
            var EmployeeBankToDelet = await _SD_NemoDbContext.EmployeeBankDetails.FirstOrDefaultAsync(x => x.Id == GuidEmployeeBankDetailsId);
            var result = _SD_NemoDbContext.EmployeeBankDetails.Remove(EmployeeBankToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //// Employe family  Detail.................x......x...........x..............x......x.........x..



        public async Task<EmployeeFamilyDetail> CreateEmployeeFamilyDetail(EmployeeFamilyDetail employeeFamilyDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeFamilyDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeeFamilyDetail;
        }

        public async Task<List<EmployeeFamilyDetail>> BulkInsertFamilyDetails(List<EmployeeFamilyDetail> familyEntities)
        {
            if (familyEntities == null || !familyEntities.Any())
                return new List<EmployeeFamilyDetail>();
            
            // Ensure audit fields are set before bulk insert
            // BulkInsertAsync bypasses EF Core change tracking, so audit fields must be set manually
            foreach (var family in familyEntities)
            {
                if (string.IsNullOrWhiteSpace(family.CreatedBy))
                    family.CreatedBy = "System";
                if (string.IsNullOrWhiteSpace(family.ModifiedBy))
                    family.ModifiedBy = "System";
                if (family.CreatedDate == default(DateTime))
                    family.CreatedDate = DateTime.UtcNow;
                if (family.ModifiedDate == default(DateTime))
                    family.ModifiedDate = DateTime.UtcNow;
            }
            
            await _SD_NemoDbContext.BulkInsertAsync(familyEntities);
            return familyEntities;
        }

        public List<EmployeeFamilyDetail> EmployeeFamilyDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeFamilyDetails.ToList();
        }

        public List<EmployeeFamilyDetail> EmployeeFamilyDetailListbyEmployeeId(Guid EmployeeId)
        {
            var employeeFamilyDetail = _SD_NemoDbContext.EmployeeFamilyDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeeFamilyDetail;
        }


        public async Task<EmployeeFamilyDetail> EmployeeFamilyDetailById(Guid Id)
        {

            var employeeFamilyDetail = await _SD_NemoDbContext.EmployeeFamilyDetails.FindAsync(Id);

            return employeeFamilyDetail;

        }
        public async Task<EmployeeFamilyDetail> EmployeeFamilyDetailUpdate(EmployeeFamilyDetail employeeFamilyDetail)
        {
            _SD_NemoDbContext.Entry(employeeFamilyDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeFamilyDetail;
        }

        public async Task<bool> DeleteEmployeeFamilyDetail(Guid Id)
        {
            var EmployeeFamilyToDelet = await _SD_NemoDbContext.EmployeeFamilyDetails.FirstOrDefaultAsync(x => x.EmployeeFamilyId == Id);
            var result = _SD_NemoDbContext.EmployeeFamilyDetails.Remove(EmployeeFamilyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //// Employe Education  Detail.................x......x...........x..............x......x.........x..




        public async Task<EmployeeEducationDetail> CreateEmployeeEducationDetail(EmployeeEducationDetail employeeEducationDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeEducationDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeeEducationDetail;
        }

        public async Task<List<EmployeeEducationDetail>> BulkInsertEducationDetails(List<EmployeeEducationDetail> educationDetails)
        {
            if (educationDetails == null || !educationDetails.Any())
                return new List<EmployeeEducationDetail>();
            
            // Ensure audit fields are set before bulk insert
            // BulkInsertAsync bypasses EF Core change tracking, so audit fields must be set manually
            foreach (var education in educationDetails)
            {
                if (string.IsNullOrWhiteSpace(education.CreatedBy))
                    education.CreatedBy = "System";
                if (string.IsNullOrWhiteSpace(education.ModifiedBy))
                    education.ModifiedBy = "System";
                if (education.CreatedDate == default(DateTime))
                    education.CreatedDate = DateTime.UtcNow;
                if (education.ModifiedDate == default(DateTime))
                    education.ModifiedDate = DateTime.UtcNow;
            }
            
            await _SD_NemoDbContext.BulkInsertAsync(educationDetails);
            return educationDetails;
        }





        public List<EmployeeEducationDetail> EmployeeEducationDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeEducationDetails.ToList();
        }

        public List<EmployeeEducationDetail> EmployeeEductionDetailListbyEmployeeId(Guid EmployeeId)
        {
            var employeeEducationDetail = _SD_NemoDbContext.EmployeeEducationDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeeEducationDetail;
        }


        public async Task<EmployeeEducationDetail> EmployeeEducationDetailById(Guid Id)
        {

            var employeeEducationDetail = await _SD_NemoDbContext.EmployeeEducationDetails.FindAsync(Id);

            return employeeEducationDetail;

        }
        public async Task<EmployeeEducationDetail> EmployeeEducationDetailUpdate(EmployeeEducationDetail employeeEducationDetail)
        {
            _SD_NemoDbContext.Entry(employeeEducationDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeEducationDetail;
        }

        public async Task<bool> DeleteEmployeeEducationDetail(Guid Id)
        {
            var EmployeeEduactionToDelet = await _SD_NemoDbContext.EmployeeEducationDetails.FirstOrDefaultAsync(x => x.EmployeeEducationDetailsId == Id);
            var result = _SD_NemoDbContext.EmployeeEducationDetails.Remove(EmployeeEduactionToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //// Employe Personal  Detail.................x......x...........x..............x......x.........x..




        public async Task<EmployeePersonalDetail> CreateEmployeePersonalDetail(EmployeePersonalDetail employeePersonalDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeePersonalDetail);
            _SD_NemoDbContext.SaveChanges();
            return employeePersonalDetail;
        }

        public List<EmployeePersonalDetail> EmployeePersonalDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeePersonalDetails.ToList();
        }

        public List<EmployeePersonalDetail> EmployeePersonalDetailFieldDtoListbyEmployeeId(Guid EmployeeId)
        {
            //var employeePersonalDetail = _SD_NemoDbContext.EmployeePersonalDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            var employeePersonalDetail = _SD_NemoDbContext.EmployeePersonalDetails.Include(E => E.EmployeeBasicDetail).Where(x => x.EmployeeId == EmployeeId).ToList();
            //return result.Esirules.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).ToList();

            //var esiruledto = await _SD_NemoDbContext.Esirules.Include(C => C.Company).Include(Cb => Cb.CompanyBranch).FirstOrDefaultAsync(x => x.Id == GuidEsiruleById);

            return employeePersonalDetail;
        }


        public async Task<EmployeePersonalDetail> EmployeePersonalDetailById(Guid Id)
        {

            var employeePersonalDetail = await _SD_NemoDbContext.EmployeePersonalDetails.FindAsync(Id);

            return employeePersonalDetail;

        }
        public async Task<EmployeePersonalDetail> EmployeePersonalDetailUpdate(EmployeePersonalDetail employeePersonalDetail)
        {
            _SD_NemoDbContext.Entry(employeePersonalDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeePersonalDetail;
        }

        public async Task<bool> DeleteEmployeePersonalDetail(Guid Id)
        {
            var EmployeePersonalToDelet = await _SD_NemoDbContext.EmployeePersonalDetails.FirstOrDefaultAsync(x => x.EmployeePersonalDetailsId == Id);
            var result = _SD_NemoDbContext.EmployeePersonalDetails.Remove(EmployeePersonalToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }





        //// Employe Identification  Detail.................x......x...........x..............x......x.........x..


        public async Task<EmployeeIdentificationProof> CreateEmployeeIdentificationDetail(EmployeeIdentificationProof employeeIdentificationProof)
        {
            employeeIdentificationProof.EmployeeIdentificationNo = EncryptDecryptManager.Encrypt(employeeIdentificationProof.EmployeeIdentificationNo);
            var result = await _SD_NemoDbContext.AddAsync(employeeIdentificationProof);
            _SD_NemoDbContext.SaveChanges();
            return employeeIdentificationProof;
        }



        public async Task<List<EmployeeIdentificationProof>> BulkInsertIdentificationProofs(List<EmployeeIdentificationProof> proofs)
        {
            if (proofs == null || !proofs.Any())
                return new List<EmployeeIdentificationProof>();
            
            // Encrypt identification numbers before bulk insert
            foreach (var proof in proofs)
            {
                if (!string.IsNullOrWhiteSpace(proof.EmployeeIdentificationNo))
                {
                    proof.EmployeeIdentificationNo = EncryptDecryptManager.Encrypt(proof.EmployeeIdentificationNo);
                }
            }
            
            await _SD_NemoDbContext.BulkInsertAsync(proofs);
            return proofs;
        }



        public List<EmployeeIdentificationProof> EmployeeIdentificationDetailList()
        {
            var result = _SD_NemoDbContext.EmployeeIdentificationProofs.ToList();
            foreach (var item in result)
            {
                item.EmployeeIdentificationNo = EncryptDecryptManager.Decrypt(item.EmployeeIdentificationNo);
            }
            return result;
        }







        public List<EmployeeIdentificationProof> EmployeeIdentificationDetailListbyEmployeeId(Guid EmployeeId)
        {
            var employeeIdentificationDetail = _SD_NemoDbContext.EmployeeIdentificationProofs
                .AsNoTracking()
                .Where(x => x.EmployeeId == EmployeeId)
                .ToList();
            foreach(var item in employeeIdentificationDetail)
            {
                if (!string.IsNullOrWhiteSpace(item.EmployeeIdentificationNo))
                {
                    try
            {
                item.EmployeeIdentificationNo = EncryptDecryptManager.Decrypt(item.EmployeeIdentificationNo);
                    }
                    catch
                    {
                        // If decryption fails, keep the original value (might already be decrypted or invalid)
                        // This prevents exceptions from breaking the API response
                    }
                }
            }
            return employeeIdentificationDetail;
        }


        public async Task<EmployeeIdentificationProof> EmployeeIdentificationDetailById(Guid Id)
        {

            var employeeIdentificationDetail = await _SD_NemoDbContext.EmployeeIdentificationProofs.FindAsync(Id);
            employeeIdentificationDetail.EmployeeIdentificationNo = EncryptDecryptManager.Decrypt(employeeIdentificationDetail.EmployeeIdentificationNo);
            return employeeIdentificationDetail;

        }
        public async Task<EmployeeIdentificationProof> EmployeeIdentificationDetailUpdate(EmployeeIdentificationProof employeeIdentificationProof)
        {
            employeeIdentificationProof.EmployeeIdentificationNo = EncryptDecryptManager.Encrypt(employeeIdentificationProof.EmployeeIdentificationNo);
            _SD_NemoDbContext.Entry(employeeIdentificationProof).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeIdentificationProof;
        }

        public async Task<bool> DeleteEmployeeIdentificationDetail(Guid Id)
        {
            var EmployeeIdentificationToDelet = await _SD_NemoDbContext.EmployeeIdentificationProofs.FirstOrDefaultAsync(x => x.EmployeeIdentificationProofId == Id);
            var result = _SD_NemoDbContext.EmployeeIdentificationProofs.Remove(EmployeeIdentificationToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }





        //// Employe StatutoryIdentity  Detail.................x......x...........x..............x......x.........x..




        public async Task<EmployeeStatutoryIdentityNo> CreateEmployeeStatutoryIdentityNo(EmployeeStatutoryIdentityNo employeeStatutoryIdentityNo)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeStatutoryIdentityNo);
            _SD_NemoDbContext.SaveChanges();
            return employeeStatutoryIdentityNo;
        }


        public async Task<List<EmployeeStatutoryIdentityNo>> BulkInsertStatutoryIdentities(List<EmployeeStatutoryIdentityNo> identities)
        {
            if (identities == null || !identities.Any())
                return new List<EmployeeStatutoryIdentityNo>();
            
            await _SD_NemoDbContext.BulkInsertAsync(identities);
            return identities;
        }



        public List<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeStatutoryIdentityNos.ToList();
        }

        public List<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityListbyEmployeeId(Guid EmployeeId)
        {
            var employeeStatutoryIdentityNo = _SD_NemoDbContext.EmployeeStatutoryIdentityNos.Where(x => x.EmployeeId == EmployeeId).ToList();
            return employeeStatutoryIdentityNo;
        }


        public async Task<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityById(Guid Id)
        {

            var employeeStatutoryIdentityNo = await _SD_NemoDbContext.EmployeeStatutoryIdentityNos.FindAsync(Id);

            return employeeStatutoryIdentityNo;

        }
        public async Task<EmployeeStatutoryIdentityNo> EmployeeStatutoryIdentityUpdate(EmployeeStatutoryIdentityNo employeeStatutoryIdentityNo)
        {
            _SD_NemoDbContext.Entry(employeeStatutoryIdentityNo).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return employeeStatutoryIdentityNo;
        }

        public async Task<bool> DeleteEmployeeStatutoryIdentity(Guid Id)
        {
            var EmployeeStatutoryIdentityToDelet = await _SD_NemoDbContext.EmployeeStatutoryIdentityNos.FirstOrDefaultAsync(x => x.Id == Id);
            var result = _SD_NemoDbContext.EmployeeStatutoryIdentityNos.Remove(EmployeeStatutoryIdentityToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //// Employe family Identification Detail.................x......x...........x..............x......x.........x..


        public async Task<EmployeeFamilyIdentificationProof> CreateEmployeeFamilyIdentification(EmployeeFamilyIdentificationProof employeeFamilyIdentificationProof)
        {
            var result = await _SD_NemoDbContext.AddAsync(employeeFamilyIdentificationProof);
            _SD_NemoDbContext.SaveChanges();
            return employeeFamilyIdentificationProof;
        }

        public List<EmployeeFamilyIdentificationProof> EmployeeFamilyIdenficationList()
        {
            var result = _SD_NemoDbContext;
            return result.EmployeeFamilyIdentificationProofs.ToList();
        }


        public List<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationListbyEmployeeFamilyId(Guid EmployeeFamilyId)
        {
            var employeeFamilyIdentificationDetail = _SD_NemoDbContext.EmployeeFamilyIdentificationProofs.Where(x => x.EmployeeFamilyId == EmployeeFamilyId).ToList();
            return employeeFamilyIdentificationDetail;
        }


        public async Task<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationById(Guid EmployeeFamilyIdentificationProofId)
        {

            var employeeFamilyIdentification = await _SD_NemoDbContext.EmployeeFamilyIdentificationProofs.FindAsync(EmployeeFamilyIdentificationProofId);

            return employeeFamilyIdentification;

        }
        public async Task<EmployeeFamilyIdentificationProof> EmployeeFamilyIdentificationUpdate(EmployeeFamilyIdentificationProof tblEmployeeFamilyIdentificationProof)
        {
            _SD_NemoDbContext.Entry(tblEmployeeFamilyIdentificationProof).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeFamilyIdentificationProof;
        }

        public async Task<bool> DeleteEmployeeFamilyIdentification(Guid EmployeeFamilyIdentificationProofId)
        {
            var EmployeeFamilyToDelet = await _SD_NemoDbContext.EmployeeFamilyIdentificationProofs.FirstOrDefaultAsync(x => x.EmployeeFamilyIdentificationProofId == EmployeeFamilyIdentificationProofId);
            var result = _SD_NemoDbContext.EmployeeFamilyIdentificationProofs.Remove(EmployeeFamilyToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        ///PfPreviousEmployeeDetail.............................................x.............................x..................................x..................................x


        public async Task<PfPreviousEmployeeDetail> CreatePfPreviousEmployeeDetail(PfPreviousEmployeeDetail pfPreviousEmployeeDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(pfPreviousEmployeeDetail);
            _SD_NemoDbContext.SaveChanges();
            return pfPreviousEmployeeDetail;
        }

        public async Task<List<PfPreviousEmployeeDetail>> BulkInsertPfPreviousEmployeeDetails(List<PfPreviousEmployeeDetail> details)
        {
            if (details == null || !details.Any())
                return new List<PfPreviousEmployeeDetail>();
            
            // Ensure audit fields are set before bulk insert
            // BulkInsertAsync bypasses EF Core change tracking, so audit fields must be set manually
            foreach (var detail in details)
            {
                if (string.IsNullOrWhiteSpace(detail.CreatedBy))
                    detail.CreatedBy = "System";
                if (string.IsNullOrWhiteSpace(detail.ModifiedBy))
                    detail.ModifiedBy = "System";
                if (detail.CreatedDate == default(DateTime))
                    detail.CreatedDate = DateTime.UtcNow;
                if (detail.ModifiedDate == default(DateTime))
                    detail.ModifiedDate = DateTime.UtcNow;
            }
            
            await _SD_NemoDbContext.BulkInsertAsync(details);
            return details;
        }



        public List<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailList()
        {
            var result = _SD_NemoDbContext;
            return result.PfPreviousEmployeeDetails.ToList();
        }


        public List<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailListByEmployeeId(Guid EmployeeId)
        {
            var PfpreiviousEmployeeDetail = _SD_NemoDbContext.PfPreviousEmployeeDetails.Where(x => x.EmployeeId == EmployeeId).ToList();
            return PfpreiviousEmployeeDetail;
        }


        public async Task<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailById(Guid PfPreviousEmployeeDetailId)
        {

            var pfpreiviousEmployeeDetail = await _SD_NemoDbContext.PfPreviousEmployeeDetails.FindAsync(PfPreviousEmployeeDetailId);

            return pfpreiviousEmployeeDetail;

        }
        public async Task<PfPreviousEmployeeDetail> PfPreviousEmployeeDetailUpdate(PfPreviousEmployeeDetail pfPreviousEmployeeDetail)
        {
            _SD_NemoDbContext.Entry(pfPreviousEmployeeDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return pfPreviousEmployeeDetail;
        }

        public async Task<bool> DeletePfPreviousEmployeeDetail(Guid PfPreviousEmployeeDetailId)
        {
            var EmployeePreviusDetailToDelet = await _SD_NemoDbContext.PfPreviousEmployeeDetails.FirstOrDefaultAsync(x => x.PfPreviousEmployeeDetailId == PfPreviousEmployeeDetailId);
            var result = _SD_NemoDbContext.PfPreviousEmployeeDetails.Remove(EmployeePreviusDetailToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }




        public List<EmployeeBasicDetail> GetEmployeeDocumentsbyEmployeeId(Guid EmployeeId)
        {
            var PfpreiviousEmployeeDetail = _SD_NemoDbContext.EmployeeBasicDetails
                                           .Include(x => x.EmployeeEducationDetails)
                                           .Include( x=> x.EmployeeIdentificationProofs)  
                                           .Include(x => x.EmployeeFamilyDetails).ThenInclude(x => x.EmployeeFamilyIdentificationProofs)
                                    .Where(x => x.EmployeeId == EmployeeId).ToList();
            return PfpreiviousEmployeeDetail;
        }



        public async Task<List<AddressDetail>> BulkInsertAddressDetails(List<AddressDetail> details)
        {
            if (details == null || !details.Any())
                return new List<AddressDetail>();

            // Get all unique employee IDs from the incoming addresses
            var employeeIds = details.Select(d => d.EmployeeId).Distinct().ToList();

            // Fetch existing addresses for these employees
            var existingAddresses = await _SD_NemoDbContext.AddressDetails
                .Where(a => employeeIds.Contains(a.EmployeeId))
                .ToListAsync();

            var addressesToInsert = new List<AddressDetail>();
            var addressesToUpdate = new List<AddressDetail>();

            foreach (var newAddress in details)
            {
                AddressDetail? existingAddress = null;

                // First, try to match by ID if provided (and not empty)
                if (newAddress.Id != Guid.Empty)
                {
                    existingAddress = existingAddresses.FirstOrDefault(ea => ea.Id == newAddress.Id);
                }

                // If not found by ID, match by: EmployeeId + AddressType + CityId + StateId + CountryId
                if (existingAddress == null)
                {
                    existingAddress = existingAddresses.FirstOrDefault(ea =>
                        ea.EmployeeId == newAddress.EmployeeId &&
                        ea.AddressType == newAddress.AddressType &&
                        ea.CityId == newAddress.CityId &&
                        ea.StateId == newAddress.StateId &&
                        ea.CountryId == newAddress.CountryId);
                }

                if (existingAddress != null)
                {
                    // Update existing address
                    existingAddress.AddressLine = newAddress.AddressLine;
                    existingAddress.PinCode = newAddress.PinCode;
                    existingAddress.Status = newAddress.Status;
                    existingAddress.ModifiedDate = DateTime.UtcNow;
                    existingAddress.ModifiedBy = !string.IsNullOrWhiteSpace(newAddress.ModifiedBy) ? newAddress.ModifiedBy : "System";
                    addressesToUpdate.Add(existingAddress);
                }
                else
                {
                    // Insert new address - ensure audit fields are set
                    if (string.IsNullOrWhiteSpace(newAddress.CreatedBy))
                        newAddress.CreatedBy = "System";
                    if (string.IsNullOrWhiteSpace(newAddress.ModifiedBy))
                        newAddress.ModifiedBy = "System";
                    if (newAddress.CreatedDate == default(DateTime))
                        newAddress.CreatedDate = DateTime.UtcNow;
                    if (newAddress.ModifiedDate == default(DateTime))
                        newAddress.ModifiedDate = DateTime.UtcNow;
                    
                    addressesToInsert.Add(newAddress);
                }
            }

            // Update existing addresses
            if (addressesToUpdate.Any())
            {
                _SD_NemoDbContext.AddressDetails.UpdateRange(addressesToUpdate);
            }

            // Insert new addresses using BulkInsertAsync for better performance
            if (addressesToInsert.Any())
            {
                await _SD_NemoDbContext.BulkInsertAsync(addressesToInsert);
            }

            // Save changes for updates (BulkInsertAsync handles its own save)
            if (addressesToUpdate.Any())
            {
            await _SD_NemoDbContext.SaveChangesAsync();
            }

            // Return all addresses (both updated and newly inserted)
            return addressesToUpdate.Concat(addressesToInsert).ToList();
        }



        public async Task<List<EmployeeNominee>> BulkInsertNominees(List<EmployeeNominee> nominees)
        {
            if (nominees == null || !nominees.Any())
                return new List<EmployeeNominee>();
            
            await _SD_NemoDbContext.BulkInsertAsync(nominees);
                return nominees;
        }


        public async Task<List<ItPreviousEmployment>> BulkInsertItPreviousEmployments(List<ItPreviousEmployment> previousEmployments)
        {
            if (previousEmployments == null || !previousEmployments.Any())
                return new List<ItPreviousEmployment>();

            // Ensure audit fields are set before bulk insert
            // BulkInsertAsync bypasses EF Core change tracking, so audit fields must be set manually
            foreach (var prev in previousEmployments)
            {
                if (string.IsNullOrWhiteSpace(prev.CreatedBy))
                    prev.CreatedBy = "System";
                if (string.IsNullOrWhiteSpace(prev.ModifiedBy))
                    prev.ModifiedBy = "System";
                if (prev.CreatedDate == default(DateTime))
                    prev.CreatedDate = DateTime.UtcNow;
                if (prev.ModifiedDate == default(DateTime))
                    prev.ModifiedDate = DateTime.UtcNow;
            }

            await _SD_NemoDbContext.BulkInsertAsync(previousEmployments);
            return previousEmployments;
        }



        public async Task<List<EmployeeBasicDetail>> EmployeeBasicDetailList(Guid? companyBranchId = null)
        {
            return await _SD_NemoDbContext.EmployeeBasicDetails
                .AsNoTracking()
                .Include(d => d.Designation)
                .Include(d => d.Department)
                 .Include(e => e.CompanyBranch)
                .Where(e => companyBranchId == null || companyBranchId == Guid.Empty || e.CompanyBranchId == companyBranchId)
                .OrderBy(e => e.EmployeeFirstName)
                .ToListAsync();
        }

        public async Task<List<EmployeeBasicDetailRequestDto>> GetProjectedEmployeeBasicDetailListAsync(Guid? companyBranchId = null)
        {
            return await _SD_NemoDbContext.EmployeeBasicDetails
                .AsNoTracking()
                .Where(e => companyBranchId == null || companyBranchId == Guid.Empty || e.CompanyBranchId == companyBranchId)
                .OrderBy(e => e.EmployeeFirstName)
                .Select(e => new EmployeeBasicDetailRequestDto
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeCode = e.EmployeeCode,
                    EmployeeFirstName = e.EmployeeFirstName,
                    EmployeeMiddleName = e.EmployeeMiddleName,
                    EmployeeLastName = e.EmployeeLastName,
                    DateOfJoining = e.DateOfJoining,
                    DateOfExit = e.DateOfExit,
                    Status = e.Status,
                    CompanyId = e.CompanyId,
                    CompanyBranchId = e.CompanyBranchId,
                    DesignationId = e.DesignationId,
                    DepartmentId = e.DepartmentId,
                    Designation = e.Designation != null ? new Designation
                    {
                        Id = e.Designation.Id,
                        DesignationName = e.Designation.DesignationName,
                        Status = e.Designation.Status
                    } : null,
                    Department = e.Department != null ? new Department
                    {
                        DepartmentId = e.Department.DepartmentId,
                        DepartmentName = e.Department.DepartmentName,
                        DepartmentCode = e.Department.DepartmentCode,
                        Status = e.Department.Status
                    } : null,
                    MinimumWagesCategoryId = e.MinimumWagesCategoryId,
                    IsOnProbation = e.IsOnProbation
                })
                .ToListAsync();
        }

        public async Task<EmployeeBasicDetail> EmployeeBasicDetailById(Guid GuidEmployeeId)
        {

            var employee = await _SD_NemoDbContext.EmployeeBasicDetails.Include(C => C.Company).Include(Cb =>Cb.CompanyBranch).Include(Ds => Ds.Designation).Include(D => D.Department).Include(D => D.Manager)
                .FirstOrDefaultAsync(x => x.EmployeeId == GuidEmployeeId);           
            return employee;

        }
        public async Task<EmployeeBasicDetail> EmployeeBasicDetailUpdate(EmployeeBasicDetail tblEmployeeBasicDetail)
        {
            _SD_NemoDbContext.Entry(tblEmployeeBasicDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeeBasicDetail;
        }

        public async Task<EmployeePersonalDetail> EmployeeBasicDetailUpdate(EmployeePersonalDetail tblEmployeePersonalDetail)
        {
            _SD_NemoDbContext.Entry(tblEmployeePersonalDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();

            return tblEmployeePersonalDetail;
        }

        public async Task<bool> DeleteEmployeeBasicDetail(Guid GuidEmployeeId)
        {
            var EmployeeToDelet = await _SD_NemoDbContext.EmployeeBasicDetails.FirstOrDefaultAsync(x => x.EmployeeId == GuidEmployeeId);
            var result = _SD_NemoDbContext.EmployeeBasicDetails.Remove(EmployeeToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<EmployeePfDetail>> BulkInsertPfdetails(List<EmployeePfDetail> pfDetails)
        {
            if (pfDetails == null || !pfDetails.Any())
                return new List<EmployeePfDetail>();

            await _SD_NemoDbContext.BulkInsertAsync(pfDetails);
            return pfDetails;
        }



        public async Task<List<EmployeeVpfDetail>> BulkInsertVPfdetails(List<EmployeeVpfDetail> vpfDetails)
        {
            if (vpfDetails == null || !vpfDetails.Any())
                return new List<EmployeeVpfDetail>();

            await _SD_NemoDbContext.BulkInsertAsync(vpfDetails);
            return vpfDetails;
        }


        public async Task<List<EmployeeEsiDetail>> BulkInsertVPfdetails(List<EmployeeEsiDetail> vpfDetails)
        {
            if (vpfDetails == null || !vpfDetails.Any())
                return new List<EmployeeEsiDetail>();

            await _SD_NemoDbContext.BulkInsertAsync(vpfDetails);
            return vpfDetails;
        }


        public async Task<List<EmployeeNomineeType>> GetAllNomineeTypesAsync()
        {
            return await _SD_NemoDbContext.EmployeeNomineeTypes.ToListAsync();
        }

        public async Task<List<EmployeeContactDetailsFamily>> GetAllContactDetailsAsync()
        {
            return await _SD_NemoDbContext.EmployeeFamilyContactDetails
                .Include(c => c.EmployeeFamilyDetail)
                 .ThenInclude( c=> c.EmployeeBasicDetail)               
                .ToListAsync();
        }

        public async Task<ActiveEmployeeIdsDto> GetActiveEmployeeIdsAsync(Guid employeeId)
        {
            var ctc = await _SD_NemoDbContext.EmployeeCtcs
               .AsNoTracking()
               .Where(x => x.EmployeeId == employeeId && x.Status == 1)
               .OrderByDescending(x => x.EffectiveDate)
               .FirstOrDefaultAsync();

            List<Guid> detailIds = new List<Guid>();
            if (ctc != null)
            {
                detailIds = await _SD_NemoDbContext.EmployeeCtcDetails
                    .AsNoTracking()
                    .Include(x => x.PayHead)
                    .Where(x => x.EmployeeCtcId == ctc.EmployeeCtcId && x.Status == 1 && (x.PayHead.PayHeadName == "TDS" || x.PayHead.PayHeadName == "tds"))
                    .Select(x => x.EmployeeCtcDetailId)
                    .ToListAsync();
            }

            var statutory = await _SD_NemoDbContext.EmployeeStatutoryIdentityNos
                .AsNoTracking()
                .Where(x => x.EmployeeId == employeeId && x.Status == 1)
                .FirstOrDefaultAsync();

            return new ActiveEmployeeIdsDto
            {
                EmployeeId = employeeId,
                EmployeeCtcId = ctc?.EmployeeCtcId,
                EmployeeCtcDetailIds = detailIds,
                EmployeeStatutoryIdentityNoId = statutory?.Id
            };
        }

        public async Task<List<ActiveEmployeeIdsDto>> GetAllActiveEmployeeIdsAsync()
        {
            // 1. Get All Active Employees
            var employees = await _SD_NemoDbContext.EmployeeBasicDetails
                .AsNoTracking()
                .Where(x => x.Status == 1)
                .Select(x => x.EmployeeId)
                .ToListAsync();

            // 2. Get All Active CTCs (EmployeeId, EmployeeCtcId, EffectiveDate)
            var allActiveCtcs = await _SD_NemoDbContext.EmployeeCtcs
                .AsNoTracking()
                .Where(x => x.Status == 1)
                .Select(x => new { x.EmployeeId, x.EmployeeCtcId, x.EffectiveDate })
                .ToListAsync();

            // Filter for latest CTC per employee in memory (efficient enough for CTCs)
            var latestCtcMap = allActiveCtcs
                .GroupBy(x => x.EmployeeId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.EffectiveDate).First().EmployeeCtcId);

            // Get the list of relevant CTC IDs to filter details query
            var activeCtcIds = latestCtcMap.Values.ToList();

            if (!activeCtcIds.Any())
                return new List<ActiveEmployeeIdsDto>();

            // 3. Get All Active CTC Details for TDS only, FILTERED BY ACTIVE CTC IDs
            var allActiveDetails = await _SD_NemoDbContext.EmployeeCtcDetails
                .AsNoTracking()
                .Include(x => x.PayHead)
                .Where(x => activeCtcIds.Contains(x.EmployeeCtcId) && 
                            x.Status == 1 && 
                            (x.PayHead.PayHeadName == "TDS" || x.PayHead.PayHeadName == "tds"))
                .Select(x => new { x.EmployeeCtcId, x.EmployeeCtcDetailId })
                .ToListAsync();

            // Create lookup for details
            var detailsLookup = allActiveDetails
                .GroupBy(x => x.EmployeeCtcId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.EmployeeCtcDetailId).ToList());

            // 4. Get All Active Statutory IDs
            var statutoryMap = await _SD_NemoDbContext.EmployeeStatutoryIdentityNos
                .AsNoTracking()
                .Where(x => x.Status == 1)
                .Select(x => new { x.EmployeeId, x.Id })
                .ToDictionaryAsync(x => x.EmployeeId, x => x.Id);

            // 5. Build Result
            var result = new List<ActiveEmployeeIdsDto>();
            foreach (var empId in employees)
            {
                Guid? ctcId = latestCtcMap.ContainsKey(empId) ? latestCtcMap[empId] : null;

                // Optimization: Filter out employees with no CTC early
                if (ctcId == null) continue;

                List<Guid>? detailIds = detailsLookup.ContainsKey(ctcId.Value) 
                    ? detailsLookup[ctcId.Value] 
                    : null;

                // Optimization: Filter out employees with no TDS details
                if (detailIds == null || !detailIds.Any()) continue;

                Guid? statId = statutoryMap.ContainsKey(empId) ? statutoryMap[empId] : null;

                result.Add(new ActiveEmployeeIdsDto
                {
                    EmployeeId = empId,
                    EmployeeCtcId = ctcId,
                    EmployeeCtcDetailIds = detailIds,
                    EmployeeStatutoryIdentityNoId = statId
                });
            }

            return result;
        }




    }

}
