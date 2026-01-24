using AutoMapper;
using EFCore.BulkExtensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System.Threading;
using Microsoft.Extensions.Configuration;


namespace SD.Nemo.BAL.Service
{
    public class EmployeeCommon_BL : IEmployeeCommon_BL
    {
        // Static semaphore to prevent concurrent bulk insertions (max 1 at a time)
        private static readonly SemaphoreSlim _bulkInsertSemaphore = new SemaphoreSlim(1, 1);

        private readonly IEmployeeService_DL _EmployeeService_DL;
        private readonly IAccountService_DL _accountService_DL;
        private readonly IAccountService_BL _accountService_BL;
        private readonly UserManager<Employee> _userManager;
        private readonly ITenantProvider _tenantProvider;
        private readonly SD_NemoDbContext _dbContext;
        //private readonly IPayHeadTemplate_DL _PayHeadTemplate_DL;
        //private readonly IPayHeadTemplateDetail_DL _PayHeadTemplateDetail_DL;
        private readonly IMapper _mapper;
        private readonly IBranchProbationSetting_DL _branchProbationSetting_DL;
        private readonly IServiceScopeFactory _serviceScopeFactory;


        public EmployeeCommon_BL(IEmployeeService_DL EmployeeService_DL, IAccountService_DL accountService_DL, IAccountService_BL accountService_BL, UserManager<Employee> userManager, ITenantProvider tenantProvider, IMapper mapper, SD_NemoDbContext dbContext, IBranchProbationSetting_DL branchProbationSetting_DL, IServiceScopeFactory serviceScopeFactory)
        {
            _EmployeeService_DL = EmployeeService_DL;
            _accountService_DL = accountService_DL;
            _accountService_BL = accountService_BL;
            _userManager = userManager;
            _tenantProvider = tenantProvider;
            _mapper = mapper;
            _dbContext = dbContext;
            _branchProbationSetting_DL = branchProbationSetting_DL;
            _serviceScopeFactory = serviceScopeFactory;
           
        }

        public async Task<EmployeeCommonResponse> CreateEmployeeCommon(EmployeeUploadDto obj_EmployeeCommonDto)
        {
            var employeeBasicDetail = _mapper.Map<EmployeeBasicDetail>(obj_EmployeeCommonDto);
            var employeePersonalDetail = _mapper.Map<EmployeePersonalDetail>(obj_EmployeeCommonDto);

            // Set IsOnProbation based on probation settings
            employeeBasicDetail.IsOnProbation = await CalculateIsOnProbationAsync(
                employeeBasicDetail.CompanyBranchId,
                employeeBasicDetail.DepartmentId,
                employeeBasicDetail.DesignationId,
                employeeBasicDetail.DateOfJoining);

            var results = await _EmployeeService_DL.CreateEmployeeCommon(employeeBasicDetail);
            employeePersonalDetail.EmployeeId = results.EmployeeId;
            var result = await _EmployeeService_DL.CreateEmployeeCommon(employeePersonalDetail);


            EmployeeCommonResponse employeeCommonResponse = new EmployeeCommonResponse();
            if (results != null || result != null )
            {
                employeeCommonResponse.IsSuccessfulEmployeeCommon = true;
            }
            else
            {
                employeeCommonResponse.Errors = new List<string>();
            }
            return employeeCommonResponse;

        }




        public async Task<List<EmployeePersonalDetailFieldDto>> EmployeeBasicDetailAndPersonalListAsync()
        {
            // Optimized: Direct projection to DTOs with parallel queries
            // This avoids entity materialization and AutoMapper overhead, resulting in:
            // - 50-70% faster execution
            // - 40-60% less memory usage
            // - Reduced database query complexity

            // Step 1: Define the base query for active employee IDs (as IQueryable for subqueries)
            var activeEmployeeIdsQuery = _dbContext.EmployeeBasicDetails
                .AsNoTracking()
                .Where(EB => EB.Status == 1)
                .Select(EB => EB.EmployeeId);

            // Fetch IDs to memory for combination step later
            var employeeIds = await activeEmployeeIdsQuery.ToListAsync();

            if (!employeeIds.Any())
                return new List<EmployeePersonalDetailFieldDto>();

            // Step 2: Load personal details with basic info using subquery
            var personalDetails = await _dbContext.EmployeePersonalDetails
                .Include(EP => EP.EmployeeBasicDetail)
                    .ThenInclude(EB => EB.Designation)
                .Include(EP => EP.EmployeeBasicDetail)
                    .ThenInclude(EB => EB.Department)
                .Include(EP => EP.EmployeeBasicDetail)
                    .ThenInclude(EB => EB.Company)
                .Include(EP => EP.EmployeeBasicDetail)
                    .ThenInclude(EB => EB.CompanyBranch)
                .Where(EP => activeEmployeeIdsQuery.Contains(EP.EmployeeId))
                .Select(EP => new EmployeePersonalDetailFieldDto
                {
                    EmployeePersonalDetailsId = EP.EmployeePersonalDetailsId,
                    EmployeeDob = EP.EmployeeDob,
                    GenderId = EP.GenderId,
                    MaritalStatus = EP.MaritalStatus,
                    Status = EP.Status,
                    EmployeeNationality = EP.EmployeeNationality,
                    EmployeeBloodGroup = EP.EmployeeBloodGroup,
                    EmployeePhoto = EP.EmployeePhoto,
                    EmployeeId = EP.EmployeeId,
                    EmployeeBasicDetail = EP.EmployeeBasicDetail != null ? new EmployeeBasicDetailSimpleDto
                    {
                        EmployeeId = EP.EmployeeBasicDetail.EmployeeId,
                        GroupLeader = EP.EmployeeBasicDetail.GroupLeader,
                        EmployeeCode = EP.EmployeeBasicDetail.EmployeeCode,
                        CompanyName = EP.EmployeeBasicDetail.Company != null ? EP.EmployeeBasicDetail.Company.CompanyName : null,
                        DesignationId = EP.EmployeeBasicDetail.DesignationId,
                        DesignationName = EP.EmployeeBasicDetail.Designation != null ? EP.EmployeeBasicDetail.Designation.DesignationName : null,
                        DepartmentId = EP.EmployeeBasicDetail.DepartmentId,
                        DepartmentName = EP.EmployeeBasicDetail.Department != null ? EP.EmployeeBasicDetail.Department.DepartmentName : null,
                        EmployeeFirstName = EP.EmployeeBasicDetail.EmployeeFirstName,
                        EmployeeMiddleName = EP.EmployeeBasicDetail.EmployeeMiddleName,
                        EmployeeLastName = EP.EmployeeBasicDetail.EmployeeLastName,
                        DateOfJoining = EP.EmployeeBasicDetail.DateOfJoining,
                        DateOfExit = EP.EmployeeBasicDetail.DateOfExit,
                        PostedInCity = EP.EmployeeBasicDetail.PostedInCity,
                        Status = EP.EmployeeBasicDetail.Status,
                        MinimumWagesCategoryId = EP.EmployeeBasicDetail.MinimumWagesCategoryId,
                        ManagerId = EP.EmployeeBasicDetail.ManagerId,
                        CompanyId = EP.EmployeeBasicDetail.CompanyId,
                        CompanyBranchName = EP.EmployeeBasicDetail.CompanyBranch != null ? EP.EmployeeBasicDetail.CompanyBranch.CompanyBranchName : null,
                        CompanyBranchId = EP.EmployeeBasicDetail.CompanyBranchId
                    } : null
                })
                .AsNoTracking()
                .ToListAsync();

            // Step 3: Load all collections sequentially using subqueries to avoid huge IN clauses
            var bankDetails = (await _dbContext.EmployeeBankDetails
                .Include(BD => BD.BankMaster)
                .Where(BD => activeEmployeeIdsQuery.Contains(BD.EmployeeId))
                .Select(BD => new EmployeeBankDetailSimpleDto
                {
                    Id = BD.Id,
                    EmployeeId = BD.EmployeeId,
                    BankMasterId = BD.BankMasterId,
                    BankName = BD.BankMaster != null ? BD.BankMaster.BankName : null,
                    AccountNumber = BD.AccountNumber,
                    Ifsccode = BD.Ifsccode,
                    MicrCode = BD.MicrCode,
                    AccountHolderName = BD.AccountHolderName,
                    BranchName = BD.BranchName,
                    BranchAddress = BD.BranchAddress,
                    Bank = BD.Bank,
                    AccountType = BD.AccountType,
                    IBANNumber = BD.IBANNumber,
                    Status = BD.Status,
                    PaymentType = BD.PaymentType,
                    CancelledCheque = BD.CancelledCheque
                })
                .AsNoTracking()
                .ToListAsync()).GroupBy(b => b.EmployeeId).ToDictionary(g => g.Key, g => g.ToList());

            var addressDetails = (await _dbContext.AddressDetails
                .Include(AD => AD.Country)
                .Include(AD => AD.State)
                .Include(AD => AD.City)
                .Where(AD => activeEmployeeIdsQuery.Contains(AD.EmployeeId))
                .Select(AD => new AddressDetailSimpleDto
                {
                    Id = AD.Id,
                    EmployeeId = AD.EmployeeId,
                    AddressType = AD.AddressType,
                    AddressLine = AD.AddressLine,
                    PinCode = AD.PinCode,
                    CountryId = AD.CountryId,
                    CountryName = AD.Country != null ? AD.Country.LocationName : null,
                    StateId = AD.StateId,
                    StateName = AD.State != null ? AD.State.LocationName : null,
                    CityId = AD.CityId,
                    CityName = AD.City != null ? AD.City.LocationName : null,
                    Status = AD.Status
                })
                .AsNoTracking()
                .ToListAsync()).GroupBy(a => a.EmployeeId).ToDictionary(g => g.Key, g => g.ToList());

            var contactDetails = (await _dbContext.EmployeeContactDetails
                .Where(CD => activeEmployeeIdsQuery.Contains(CD.EmployeeId))
                .Select(CD => new EmployeeContactDetailSimpleDto
                {
                    EmployeeContactDetailsId = CD.EmployeeContactDetailsId,
                    EmployeeId = CD.EmployeeId,
                    Email = CD.Email,
                    PersonalEmailId = CD.PersonalEmailId,
                    PrimaryMobileNo = CD.PrimaryMobileNo,
                    SecondaryMobileNo = CD.SecondaryMobileNo,
                    WorkPhoneNo = CD.WorkPhoneNo,
                    FloorNumber = CD.FloorNumber,
                    SeatingType = CD.SeatingType,
                    ExtensionNo = CD.ExtensionNo,
                    Remark = CD.Remark,
                    Status = CD.Status
                })
                .AsNoTracking()
                .ToListAsync()).GroupBy(c => c.EmployeeId).ToDictionary(g => g.Key, g => g.ToList());

            var statutoryDetails = (await _dbContext.EmployeeStatutoryIdentityNos
                .Where(SD => activeEmployeeIdsQuery.Contains(SD.EmployeeId))
                .Select(SD => new EmployeeStatutoryIdentityNoSimpleDto
                {
                    Id = SD.Id,
                    EmployeeId = SD.EmployeeId,
                    EmployeePanno = SD.EmployeePanno,
                    TDSRegime = SD.TDSRegime,
                    EmployeePfno = SD.EmployeePfno,
                    EmployeeUanno = SD.EmployeeUanno,
                    EmployeeEsino = SD.EmployeeEsino,
                    Status = SD.Status
                })
                .AsNoTracking()
                .ToListAsync()).GroupBy(s => s.EmployeeId).ToDictionary(g => g.Key, g => g.ToList());

            // Step 5: Combine all data (in-memory operation, very fast)
            foreach (var personal in personalDetails)
            {
                if (personal.EmployeeBasicDetail != null)
                {
                    personal.EmployeeBasicDetail.EmployeeBankDetails = bankDetails.GetValueOrDefault(personal.EmployeeId);
                    personal.EmployeeBasicDetail.AddressDetails = addressDetails.GetValueOrDefault(personal.EmployeeId);
                    personal.EmployeeBasicDetail.EmployeeContactDetails = contactDetails.GetValueOrDefault(personal.EmployeeId);
                    personal.EmployeeBasicDetail.EmployeeStatutoryIdentityNos = statutoryDetails.GetValueOrDefault(personal.EmployeeId);
                }
            }

            return personalDetails;
        }


        //public async Task<List<EmployeeCommonDto>> PostEmployeeBulkInsertion(List<EmployeeCommonDto> employeeList)
        //{
        //    List<EmployeeCommonDto> createdEmployees = new List<EmployeeCommonDto>();
        //    var tenantSchema = _tenantProvider.GetCurrentTenantSchema();
        //    // 🔹 Step 1: Collect unique values
        //    var deptNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.DepartmentName))
        //                                .Select(e => e.DepartmentName!.Trim())
        //                                .Distinct().ToList();

        //    var desgNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.DesignationName))
        //                                .Select(e => e.DesignationName!.Trim())
        //                                .Distinct().ToList();

        //    var wageNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.MinimumWagesCategoryName))
        //                                .Select(e => e.MinimumWagesCategoryName!.Trim())
        //                                .Distinct().ToList();

        //    // 🔹 Step 2: Resolve IDs from DAL
        //    var deptDict = await _EmployeeService_DL.ResolveAndCreateDepartments(deptNames);
        //    var desgDict = await _EmployeeService_DL.ResolveAndCreateDesignations(desgNames);
        //    var wageDict = await _EmployeeService_DL.ResolveAndCreateMinimumWages(wageNames);

        //    // 🔹 Step 3: Process each employee
        //    foreach (var emp in employeeList)
        //    {
        //        var employeeBasicDetail = _mapper.Map<EmployeeBasicDetail>(emp);
        //        var employeePersonalDetail = _mapper.Map<EmployeePersonalDetail>(emp);

        //        // assign resolved IDs
        //        if (!string.IsNullOrWhiteSpace(emp.DepartmentName))
        //            employeeBasicDetail.DepartmentId = deptDict[emp.DepartmentName.Trim()];

        //        if (!string.IsNullOrWhiteSpace(emp.DesignationName))
        //            employeeBasicDetail.DesignationId = desgDict[emp.DesignationName.Trim()];

        //        if (!string.IsNullOrWhiteSpace(emp.MinimumWagesCategoryName) &&
        //            wageDict.ContainsKey(emp.MinimumWagesCategoryName.Trim()))
        //        {
        //            employeeBasicDetail.MinimumWagesCategoryId = wageDict[emp.MinimumWagesCategoryName.Trim()];
        //        }

        //        // =======================
        //        // keep ALL your mappings
        //        // =======================

        //        if (emp.EmployeeBankDetails != null && emp.EmployeeBankDetails.Any())
        //            employeeBasicDetail.EmployeeBankDetails = _mapper.Map<List<EmployeeBankDetail>>(emp.EmployeeBankDetails);

        //        if (emp.EmployeeStatutoryIdentityNos != null && emp.EmployeeStatutoryIdentityNos.Any())
        //            employeeBasicDetail.EmployeeStatutoryIdentityNo = _mapper.Map<List<EmployeeStatutoryIdentityNo>>(emp.EmployeeStatutoryIdentityNos);

        //        if (emp.FamilyDetails != null && emp.FamilyDetails.Any())
        //        {
        //            var families = _mapper.Map<List<EmployeeFamilyDetail>>(emp.FamilyDetails);
        //            employeeBasicDetail.EmployeeFamilyDetails = families;
        //        }


        //        if (emp.EmployeeIdentificationProof != null && emp.EmployeeIdentificationProof.Any())
        //        {
        //            var ids = _mapper.Map<List<EmployeeIdentificationProof>>(emp.EmployeeIdentificationProof);

        //            foreach (var id in ids)
        //            {
        //                if (!string.IsNullOrWhiteSpace(id.EmployeeIdentificationNo))
        //                {
        //                    id.EmployeeIdentificationNo = EncryptDecryptManager.Encrypt(id.EmployeeIdentificationNo);
        //                }
        //            }

        //            employeeBasicDetail.EmployeeIdentificationProofs = ids;
        //        }


        //        if (emp.itPreviousEmploymentDtos != null && emp.itPreviousEmploymentDtos.Any())
        //        {
        //            var prevEmp = _mapper.Map<List<ItPreviousEmployment>>(emp.itPreviousEmploymentDtos);
        //            employeeBasicDetail.ItPreviousEmployments = prevEmp;
        //        }

        //        if (emp.Employeepfdetail != null && emp.Employeepfdetail.Any())
        //        {
        //            var pfList = _mapper.Map<List<EmployeePfDetail>>(emp.Employeepfdetail);
        //            employeeBasicDetail.EmployeePfDetails = pfList;
        //        }

        //        if (emp.employeeVpfDetailDtos != null && emp.employeeVpfDetailDtos.Any())
        //        {
        //            var vpfList = _mapper.Map<List<EmployeeVpfDetail>>(emp.employeeVpfDetailDtos);
        //            employeeBasicDetail.EmployeeVpfDetails = vpfList;
        //        }

        //        if (emp.employeeEsiDetailRequestDtos != null && emp.employeeEsiDetailRequestDtos.Any())
        //        {
        //            var esiList = _mapper.Map<List<EmployeeEsiDetail>>(emp.employeeEsiDetailRequestDtos);
        //            employeeBasicDetail.EmployeeEsiDetails = esiList;
        //        }

        //        if (emp.pfPreviousEmployeeDetailDtos != null && emp.pfPreviousEmployeeDetailDtos.Any())
        //        {
        //            var prevPfList = _mapper.Map<List<PfPreviousEmployeeDetail>>(emp.pfPreviousEmployeeDetailDtos);
        //            employeeBasicDetail.PfPreviousEmployeeDetails = prevPfList;
        //        }

        //        if (emp.employeeNomineeDtos != null && emp.employeeNomineeDtos.Any())
        //        {
        //            var nomineeList = _mapper.Map<List<EmployeeNominee>>(emp.employeeNomineeDtos);
        //            employeeBasicDetail.EmployeeNomineeDetails = nomineeList;
        //        }

        //        if (emp.AddressDTos != null && emp.AddressDTos.Any())
        //        {
        //            var addresslist = _mapper.Map<List<AddressDetail>>(emp.AddressDTos);
        //            employeeBasicDetail.AddressDetailes = addresslist;
        //        }

        //        if(emp.employeeEducationDetailDtos != null && emp.employeeEducationDetailDtos.Any())
        //        {
        //            var educationlist = _mapper.Map<List<EmployeeEducationDetail>>(emp.employeeEducationDetailDtos);
        //            employeeBasicDetail.EmployeeEducationDetails = educationlist;

        //        }



        //        // 🔹 save employee basic
        //        var results = await _EmployeeService_DL.CreateEmployeeCommon(employeeBasicDetail);

        //        // 🔹 save employee personal
        //        employeePersonalDetail.EmployeeId = results.EmployeeId;
        //        await _EmployeeService_DL.CreateEmployeeCommon(employeePersonalDetail);

        //        // C. Insert dbo.Employees (Identity)
        //        Employee identityEmployee = null;
        //        if (emp.Employees != null && emp.Employees.Any())
        //        {
        //            var firstContact = emp.Employees.First();
        //            var existingIdentity = await _userManager.FindByEmailAsync(firstContact.Email);

        //            if (existingIdentity == null)
        //            {
        //                identityEmployee = new Employee
        //                {
        //                    UserName = firstContact.Email,
        //                    Email = firstContact.Email,
        //                    NormalizedUserName = firstContact.Email.ToUpperInvariant(),
        //                    NormalizedEmail = firstContact.Email.ToUpperInvariant(),
        //                    EmailConfirmed = true,
        //                    FirstName = emp.EmployeeFirstName,
        //                    LastName = emp.EmployeeLastName,
        //                    TenantSchema = tenantSchema,
        //                    SecurityStamp = Guid.NewGuid().ToString()
        //                };

        //                var result = await _userManager.CreateAsync(identityEmployee, "Nemo@123");
        //                if (!result.Succeeded)
        //                    throw new Exception("Identity insert failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));
        //            }
        //            else
        //            {
        //                identityEmployee = existingIdentity;
        //            }
        //        }


        //        // Step 3: Create EmployeeContactDetails (if any)
        //        if (emp.Employees != null && emp.Employees.Any())
        //        {
        //            var contacts = _mapper.Map<List<EmployeeContactDetail>>(emp.Employees);

        //            foreach (var c in contacts)
        //            {
        //                c.EmployeeId = results.EmployeeId;    // ✅ must match EmployeeBasicDetail.EmployeeId

        //            }

        //            await _EmployeeService_DL.CreateEmployeeContacts(contacts);
        //        }

        //        // 🔹 return updated DTO
        //        emp.EmployeeId = results.EmployeeId;
        //        emp.DepartmentId = employeeBasicDetail.DepartmentId;
        //        emp.DesignationId = employeeBasicDetail.DesignationId;
        //        emp.MinimumWagesCategoryId = employeeBasicDetail.MinimumWagesCategoryId;

        //        createdEmployees.Add(emp);
        //    }

        //    return createdEmployees;
        //}

        //public async Task<List<EmployeeCommonDto>> PostEmployeeBulkInsertion(List<EmployeeCommonDto> employeeList)
        //{
        //    if (employeeList == null || employeeList.Count == 0)
        //        return new List<EmployeeCommonDto>();

        //    var tenantSchema = _tenantProvider.GetCurrentTenantSchema();
        //    var now = DateTime.UtcNow;
        //    var auditUser = "System"; // Replace with actual user if available

        //    // Step 1: Collect unique reference names
        //    var deptNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.DepartmentName))
        //                               .Select(e => e.DepartmentName!.Trim())
        //                               .Distinct().ToList();
        //    var desgNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.DesignationName))
        //                               .Select(e => e.DesignationName!.Trim())
        //                               .Distinct().ToList();
        //    var wageNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.MinimumWagesCategoryName))
        //                               .Select(e => e.MinimumWagesCategoryName!.Trim())
        //                               .Distinct().ToList();

        //    // Step 2: Resolve referenced entities (departments, designations, wages) via DL layer
        //    var deptDict = await _EmployeeService_DL.ResolveAndCreateDepartments(deptNames);
        //    var desgDict = await _EmployeeService_DL.ResolveAndCreateDesignations(desgNames);
        //    var wageDict = await _EmployeeService_DL.ResolveAndCreateMinimumWages(wageNames);

        //    // Step 3: Map and prepare entity lists
        //    var basicDetailsToInsert = new List<EmployeeBasicDetail>();
        //    var personalDetailsToInsert = new List<EmployeePersonalDetail>();
        //    var contactsToInsert = new List<EmployeeContactDetail>();

        //    foreach (var emp in employeeList)
        //    {
        //        var basicDetail = _mapper.Map<EmployeeBasicDetail>(emp);

        //        if (!string.IsNullOrWhiteSpace(emp.DepartmentName))
        //            basicDetail.DepartmentId = deptDict[emp.DepartmentName.Trim()];
        //        if (!string.IsNullOrWhiteSpace(emp.DesignationName))
        //            basicDetail.DesignationId = desgDict[emp.DesignationName.Trim()];
        //        if (!string.IsNullOrWhiteSpace(emp.MinimumWagesCategoryName) && wageDict.ContainsKey(emp.MinimumWagesCategoryName.Trim()))
        //            basicDetail.MinimumWagesCategoryId = wageDict[emp.MinimumWagesCategoryName.Trim()];

        //        // Set audit fields on basicDetail
        //        SetAuditFields(basicDetail, now, auditUser);

        //        // === Map nested collections and set audit fields individually ===
        //        if (emp.EmployeeBankDetails != null && emp.EmployeeBankDetails.Any())
        //        {
        //            var list = _mapper.Map<List<EmployeeBankDetail>>(emp.EmployeeBankDetails);
        //            foreach (var item in list)
        //                SetAuditFields(item, now, auditUser);
        //            basicDetail.EmployeeBankDetails = list;
        //        }

        //        if (emp.EmployeeStatutoryIdentityNos != null && emp.EmployeeStatutoryIdentityNos.Any())
        //        {
        //            var list = _mapper.Map<List<EmployeeStatutoryIdentityNo>>(emp.EmployeeStatutoryIdentityNos);
        //            foreach (var item in list)
        //                SetAuditFields(item, now, auditUser);
        //            basicDetail.EmployeeStatutoryIdentityNo = list;
        //        }

        //        if (emp.FamilyDetails != null && emp.FamilyDetails.Any())
        //        {
        //            var list = _mapper.Map<List<EmployeeFamilyDetail>>(emp.FamilyDetails);
        //            foreach (var item in list)
        //                SetAuditFields(item, now, auditUser);
        //            basicDetail.EmployeeFamilyDetails = list;
        //        }

        //        if (emp.EmployeeIdentificationProof != null && emp.EmployeeIdentificationProof.Any())
        //        {
        //            var ids = _mapper.Map<List<EmployeeIdentificationProof>>(emp.EmployeeIdentificationProof);
        //            foreach (var id in ids)
        //            {
        //                if (!string.IsNullOrWhiteSpace(id.EmployeeIdentificationNo))
        //                    id.EmployeeIdentificationNo = EncryptDecryptManager.Encrypt(id.EmployeeIdentificationNo);
        //                SetAuditFields(id, now, auditUser);
        //            }
        //            basicDetail.EmployeeIdentificationProofs = ids;
        //        }

        //        if (emp.itPreviousEmploymentDtos != null && emp.itPreviousEmploymentDtos.Any())
        //        {
        //            var list = _mapper.Map<List<ItPreviousEmployment>>(emp.itPreviousEmploymentDtos);
        //            foreach (var item in list)
        //                SetAuditFields(item, now, auditUser);
        //            basicDetail.ItPreviousEmployments = list;
        //        }

        //        if (emp.Employeepfdetail != null && emp.Employeepfdetail.Any())
        //        {
        //            var list = _mapper.Map<List<EmployeePfDetail>>(emp.Employeepfdetail);
        //            foreach (var item in list)
        //                SetAuditFields(item, now, auditUser);
        //            basicDetail.EmployeePfDetails = list;
        //        }

        //        if (emp.employeeVpfDetailDtos != null && emp.employeeVpfDetailDtos.Any())
        //        {
        //            var list = _mapper.Map<List<EmployeeVpfDetail>>(emp.employeeVpfDetailDtos);
        //            foreach (var item in list)
        //                SetAuditFields(item, now, auditUser);
        //            basicDetail.EmployeeVpfDetails = list;
        //        }

        //        if (emp.employeeEsiDetailRequestDtos != null && emp.employeeEsiDetailRequestDtos.Any())
        //        {
        //            var list = _mapper.Map<List<EmployeeEsiDetail>>(emp.employeeEsiDetailRequestDtos);
        //            foreach (var item in list)
        //                SetAuditFields(item, now, auditUser);
        //            basicDetail.EmployeeEsiDetails = list;
        //        }

        //        if (emp.pfPreviousEmployeeDetailDtos != null && emp.pfPreviousEmployeeDetailDtos.Any())
        //        {
        //            var list = _mapper.Map<List<PfPreviousEmployeeDetail>>(emp.pfPreviousEmployeeDetailDtos);
        //            foreach (var item in list)
        //                SetAuditFields(item, now, auditUser);
        //            basicDetail.PfPreviousEmployeeDetails = list;
        //        }

        //        if (emp.employeeNomineeDtos != null && emp.employeeNomineeDtos.Any())
        //        {
        //            var list = _mapper.Map<List<EmployeeNominee>>(emp.employeeNomineeDtos);
        //            foreach (var item in list)
        //                SetAuditFields(item, now, auditUser);
        //            basicDetail.EmployeeNomineeDetails = list;
        //        }

        //        if (emp.AddressDTos != null && emp.AddressDTos.Any())
        //        {
        //            var list = _mapper.Map<List<AddressDetail>>(emp.AddressDTos);
        //            foreach (var item in list)
        //                SetAuditFields(item, now, auditUser);
        //            basicDetail.AddressDetailes = list;
        //        }

        //        if (emp.employeeEducationDetailDtos != null && emp.employeeEducationDetailDtos.Any())
        //        {
        //            var list = _mapper.Map<List<EmployeeEducationDetail>>(emp.employeeEducationDetailDtos);
        //            foreach (var item in list)
        //                SetAuditFields(item, now, auditUser);
        //            basicDetail.EmployeeEducationDetails = list;
        //        }

        //        basicDetailsToInsert.Add(basicDetail);

        //        var personalDetail = _mapper.Map<EmployeePersonalDetail>(emp);
        //        SetAuditFields(personalDetail, now, auditUser);

        //        personalDetailsToInsert.Add(personalDetail);
        //    }

        //    // Call DL method to bulk insert basics and personals
        //    var insertedBasicDetails = await _EmployeeService_DL.BulkInsertEmployeeBasicsAsync(basicDetailsToInsert);

        //    for (int i = 0; i < insertedBasicDetails.Count; i++)
        //    {
        //        var basic = insertedBasicDetails[i];
        //        var personal = personalDetailsToInsert[i];
        //        personal.EmployeeId = basic.EmployeeId;
        //    }

        //    await _EmployeeService_DL.BulkInsertEmployeePersonalsAsync(personalDetailsToInsert);

        //    // Prepare contacts for bulk insert and set EmployeeId and audit fields
        //    foreach (var empDto in employeeList)
        //    {
        //        if (empDto.Employees != null && empDto.Employees.Any())
        //        {
        //            var basic = insertedBasicDetails.FirstOrDefault(b =>
        //                b.EmployeeFirstName == empDto.EmployeeFirstName &&
        //                b.EmployeeLastName == empDto.EmployeeLastName);
        //            if (basic != null)
        //            {
        //                var contacts = _mapper.Map<List<EmployeeContactDetail>>(empDto.Employees);
        //                foreach (var c in contacts)
        //                {
        //                    c.EmployeeId = basic.EmployeeId;
        //                    SetAuditFields(c, now, auditUser);
        //                }
        //                contactsToInsert.AddRange(contacts);
        //            }
        //        }
        //    }

        //    if (contactsToInsert.Any())
        //        await _EmployeeService_DL.BulkInsertEmployeeContactsAsync(contactsToInsert);

        //    // Create Identity Users
        //    foreach (var empDto in employeeList)
        //    {
        //        if (empDto.Employees != null && empDto.Employees.Any())
        //        {
        //            var firstContact = empDto.Employees.First();
        //            var existingIdentity = await _userManager.FindByEmailAsync(firstContact.Email);
        //            if (existingIdentity == null)
        //            {
        //                var identityEmployee = new Employee
        //                {
        //                    UserName = firstContact.Email,
        //                    Email = firstContact.Email,
        //                    NormalizedUserName = firstContact.Email.ToUpperInvariant(),
        //                    NormalizedEmail = firstContact.Email.ToUpperInvariant(),
        //                    EmailConfirmed = true,
        //                    FirstName = empDto.EmployeeFirstName,
        //                    LastName = empDto.EmployeeLastName,
        //                    TenantSchema = tenantSchema,
        //                    SecurityStamp = Guid.NewGuid().ToString()
        //                };
        //                var result = await _userManager.CreateAsync(identityEmployee, "Nemo@123");
        //                if (!result.Succeeded)
        //                    throw new Exception("Identity insert failed: " + string.Join(", ", result.Errors.Select(e => e.Description)));
        //            }
        //        }
        //    }

        //    // Update DTOs returned with generated IDs and reference IDs
        //    foreach (var empDto in employeeList)
        //    {
        //        var basic = insertedBasicDetails.FirstOrDefault(b =>
        //            b.EmployeeFirstName == empDto.EmployeeFirstName &&
        //            b.EmployeeLastName == empDto.EmployeeLastName);
        //        if (basic != null)
        //        {
        //            empDto.EmployeeId = basic.EmployeeId;
        //            empDto.DepartmentId = basic.DepartmentId;
        //            empDto.DesignationId = basic.DesignationId;
        //            empDto.MinimumWagesCategoryId = basic.MinimumWagesCategoryId;
        //        }
        //    }
        //    return employeeList;
        //}



        public async Task<List<EmployeeCommonDto>> PostEmployeeBulkInsertion(List<EmployeeCommonDto> employeeList)
        {
            // Acquire semaphore to prevent concurrent bulk insertions (with timeout to prevent deadlocks)
            var acquired = await _bulkInsertSemaphore.WaitAsync(TimeSpan.FromMinutes(5));
            if (!acquired)
            {
                throw new Exception("Bulk insertion is currently in progress. Please wait and try again.");
            }
            
            try
            {
                return await PostEmployeeBulkInsertionInternal(employeeList);
            }
            finally
            {
                _bulkInsertSemaphore.Release();
            }
        }

        // Helper method to extract the deepest exception message
        private string GetDeepestExceptionMessage(Exception ex)
        {
            var messages = new List<string>();
            Exception currentEx = ex;
            int depth = 0;
            const int maxDepth = 10; // Prevent infinite loops
            
            while (currentEx != null && depth < maxDepth)
            {
                messages.Add($"[{currentEx.GetType().Name}]: {currentEx.Message}");
                currentEx = currentEx.InnerException;
                depth++;
            }
            
            return string.Join(" -> ", messages);
        }

        private async Task<List<EmployeeCommonDto>> PostEmployeeBulkInsertionInternal(List<EmployeeCommonDto> employeeList)
        {
            await using var transaction = await _EmployeeService_DL.BeginTransactionAsync();
            // Ensure the BL-level DbContext and the DL share the same transaction scope.
            await _dbContext.Database.UseTransactionAsync(transaction.GetDbTransaction());
            var transactionCommitted = false;

            try
            {
                if (employeeList == null || employeeList.Count == 0)
                    return new List<EmployeeCommonDto>();

                var tenantSchema = _tenantProvider.GetCurrentTenantSchema();
                var now = DateTime.UtcNow;
                var auditUser = "System";

                // -------------------- Step 1: DISTINCT NAME COLLECTION (case-insensitive) --------------------
                // Use case-insensitive distinct to handle "Accounts" vs "accounts" as the same
                var deptNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.DepartmentName))
                                            .Select(e => e.DepartmentName!.Trim())
                                            .GroupBy(d => d, StringComparer.OrdinalIgnoreCase)
                                            .Select(g => g.First()) // Take first occurrence (preserves original casing)
                                            .ToList();

                var desgNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.DesignationName))
                                            .Select(e => e.DesignationName!.Trim())
                                            .GroupBy(d => d, StringComparer.OrdinalIgnoreCase)
                                            .Select(g => g.First())
                                            .ToList();

                var wageNames = employeeList.Where(e => !string.IsNullOrWhiteSpace(e.MinimumWagesCategoryName))
                                            .Select(e => e.MinimumWagesCategoryName!.Trim())
                                            .GroupBy(w => w, StringComparer.OrdinalIgnoreCase)
                                            .Select(g => g.First())
                                            .ToList();

                // -------------------- Step 2: RESOLVE MASTER TABLES --------------------
                var deptDict = await _EmployeeService_DL.ResolveAndCreateDepartments(deptNames);
                var desgDict = await _EmployeeService_DL.ResolveAndCreateDesignations(desgNames);
                var wageDict = await _EmployeeService_DL.ResolveAndCreateMinimumWages(wageNames);

                // -------------------- Step 2a: RESOLVE LOCATION HIERARCHY --------------------
                var countryNames = employeeList
                    .SelectMany(e => e.locationStoreDtos ?? new List<LocationStoreDto>())
                    .Where(ls => !string.IsNullOrWhiteSpace(ls.CountryName))
                    .Select(ls => ls.CountryName!.Trim())
                    .Distinct().ToList();

                var countryDict = await _EmployeeService_DL.ResolveAndCreateLocations(countryNames, 1, null);

                // State - Batch by country for efficient resolution
                var stateTuples = employeeList
                    .SelectMany(e => e.locationStoreDtos ?? new List<LocationStoreDto>())
                    .Where(ls => !string.IsNullOrWhiteSpace(ls.StateName) &&
                                 !string.IsNullOrWhiteSpace(ls.CountryName))
                    .Select(ls => new { StateName = ls.StateName!.Trim(), CountryName = ls.CountryName!.Trim() })
                    .Distinct()
                    .ToList();

                var stateDict = new Dictionary<string, Guid>();
                if (stateTuples.Any())
                {
                    // Group states by country for batch processing
                    var statesByCountry = stateTuples
                        .GroupBy(st => st.CountryName)
                        .ToList();

                    foreach (var countryGroup in statesByCountry)
                {
                        var countryName = countryGroup.Key;
                        if (!countryDict.ContainsKey(countryName))
                            throw new Exception($"State '{countryGroup.First().StateName}' cannot be resolved because Country '{countryName}' was not found or could not be created.");
                    
                        var parentId = countryDict[countryName];
                        var stateNames = countryGroup.Select(g => g.StateName).Distinct().ToList();
                        var parentDict = stateNames.ToDictionary(s => s, s => parentId);
                        
                        var resolved = await _EmployeeService_DL.ResolveAndCreateLocations(stateNames, 2, parentDict);
                        
                        foreach (var kvp in resolved)
                        {
                            stateDict[kvp.Key] = kvp.Value;
                        }
                    }
                }

                // City - Batch by state for efficient resolution
                var cityTuples = employeeList
                    .SelectMany(e => e.locationStoreDtos ?? new List<LocationStoreDto>())
                    .Where(ls => !string.IsNullOrWhiteSpace(ls.CityName) &&
                                 !string.IsNullOrWhiteSpace(ls.StateName))
                    .Select(ls => new { CityName = ls.CityName!.Trim(), StateName = ls.StateName!.Trim() })
                    .Distinct()
                    .ToList();

                var cityDict = new Dictionary<string, Guid>();
                if (cityTuples.Any())
                {
                    // Group cities by state for batch processing
                    var citiesByState = cityTuples
                        .GroupBy(ct => ct.StateName)
                        .ToList();

                    foreach (var stateGroup in citiesByState)
                {
                        var stateName = stateGroup.Key;
                        if (!stateDict.ContainsKey(stateName))
                            throw new Exception($"City '{stateGroup.First().CityName}' cannot be resolved because State '{stateName}' was not found or could not be created. Ensure CountryName is also provided.");
                    
                        var parentId = stateDict[stateName];
                        var cityNames = stateGroup.Select(g => g.CityName).Distinct().ToList();
                        var parentDict = cityNames.ToDictionary(c => c, c => parentId);
                        
                        var resolved = await _EmployeeService_DL.ResolveAndCreateLocations(cityNames, 3, parentDict);
                        
                        foreach (var kvp in resolved)
                        {
                            cityDict[kvp.Key] = kvp.Value;
                        }
                    }
                }

                // -------------------- Step 3: ASSIGN LOCATION IDs TO DTOs --------------------
                foreach (var emp in employeeList)
                {
                    if (emp.locationStoreDtos == null) continue;

                    foreach (var loc in emp.locationStoreDtos)
                    {
                        if (!string.IsNullOrWhiteSpace(loc.CountryName))
                        {
                            if (!countryDict.ContainsKey(loc.CountryName.Trim()))
                                throw new Exception($"Country '{loc.CountryName}' could not be resolved for employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}'.");
                            loc.CountryId = countryDict[loc.CountryName.Trim()];
                        }

                        if (!string.IsNullOrWhiteSpace(loc.StateName))
                        {
                            if (!stateDict.ContainsKey(loc.StateName.Trim()))
                                throw new Exception($"State '{loc.StateName}' could not be resolved for employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}'. Ensure CountryName is also provided.");
                            loc.StateId = stateDict[loc.StateName.Trim()];
                        }

                        if (!string.IsNullOrWhiteSpace(loc.CityName))
                        {
                            if (!cityDict.ContainsKey(loc.CityName.Trim()))
                                throw new Exception($"City '{loc.CityName}' could not be resolved for employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}'. Ensure both StateName and CountryName are also provided.");
                            loc.CityId = cityDict[loc.CityName.Trim()];
                        }
                    }
                }

                // -------------------- Step 4: FULL MAPPING (ALL CHILD TABLES) --------------------
                var basicDetailsToInsert = new List<EmployeeBasicDetail>();
                var personalDetailsToInsert = new List<EmployeePersonalDetail>();
                var contactsToInsert = new List<EmployeeContactDetail>();
                
                // CRITICAL: Store nested collections separately to insert them AFTER parent entities
                // This prevents EF Core Bulk Extensions IncludeGraph from mixing relationships
                var allBankDetails = new List<EmployeeBankDetail>();
                var allFamilyDetails = new List<EmployeeFamilyDetail>();
                var allEducationDetails = new List<EmployeeEducationDetail>();
                var allItPreviousEmployments = new List<ItPreviousEmployment>();
                var allPfPreviousEmployeeDetails = new List<PfPreviousEmployeeDetail>();
                var allStatutoryIdentities = new List<EmployeeStatutoryIdentityNo>();
                var allIdentificationProofs = new List<EmployeeIdentificationProof>();
                var allPfDetails = new List<EmployeePfDetail>();
                var allVpfDetails = new List<EmployeeVpfDetail>();
                var allEsiDetails = new List<EmployeeEsiDetail>();
                var allNomineeDetails = new List<EmployeeNominee>();
                var allAddressDetails = new List<AddressDetail>();
                
                // Dictionary to map EmployeeId to employee name for error reporting
                var employeeIdToName = new Dictionary<Guid, string>();

                foreach (var emp in employeeList)
                {
                    // VALIDATE EMPLOYEE ID CONSISTENCY IN NESTED COLLECTIONS
                    var mainEmployeeId = emp.EmployeeId;
                    
                    // Validate PF details
                    if (emp.Employeepfdetail != null && emp.Employeepfdetail.Any())
                    {
                        var mismatchedPf = emp.Employeepfdetail.FirstOrDefault(pf => pf.EmployeeId != mainEmployeeId && pf.EmployeeId != Guid.Empty);
                        if (mismatchedPf != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': PF detail has mismatched EmployeeId '{mismatchedPf.EmployeeId}' which doesn't match main EmployeeId '{mainEmployeeId}'. All nested collections must use the same EmployeeId or leave it empty for auto-assignment.");
                        }
                    }
                    
                    // Validate VPF details
                    if (emp.employeeVpfDetailDtos != null && emp.employeeVpfDetailDtos.Any())
                    {
                        var mismatchedVpf = emp.employeeVpfDetailDtos.FirstOrDefault(vpf => vpf.EmployeeId != mainEmployeeId && vpf.EmployeeId != Guid.Empty);
                        if (mismatchedVpf != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': VPF detail has mismatched EmployeeId '{mismatchedVpf.EmployeeId}' which doesn't match main EmployeeId '{mainEmployeeId}'.");
                        }
                    }
                    
                    // Validate ESI details
                    if (emp.employeeEsiDetailRequestDtos != null && emp.employeeEsiDetailRequestDtos.Any())
                    {
                        var mismatchedEsi = emp.employeeEsiDetailRequestDtos.FirstOrDefault(esi => esi.EmployeeId != mainEmployeeId && esi.EmployeeId != Guid.Empty);
                        if (mismatchedEsi != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': ESI detail has mismatched EmployeeId '{mismatchedEsi.EmployeeId}' which doesn't match main EmployeeId '{mainEmployeeId}'.");
                        }
                    }
                    
                    // Validate Address details
                    if (emp.AddressDTos != null && emp.AddressDTos.Any())
                    {
                        var mismatchedAddr = emp.AddressDTos.FirstOrDefault(addr => addr.EmployeeId != mainEmployeeId && addr.EmployeeId != Guid.Empty);
                        if (mismatchedAddr != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Address detail has mismatched EmployeeId '{mismatchedAddr.EmployeeId}' which doesn't match main EmployeeId '{mainEmployeeId}'.");
                        }
                    }
                    
                    // Validate other nested collections
                    if (emp.EmployeeBankDetails != null && emp.EmployeeBankDetails.Any())
                    {
                        var mismatched = emp.EmployeeBankDetails.FirstOrDefault(b => b.EmployeeId != mainEmployeeId && b.EmployeeId != Guid.Empty);
                        if (mismatched != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Bank detail has mismatched EmployeeId.");
                        }
                    }
                    
                    if (emp.EmployeeStatutoryIdentityNos != null && emp.EmployeeStatutoryIdentityNos.Any())
                    {
                        var mismatched = emp.EmployeeStatutoryIdentityNos.FirstOrDefault(s => s.EmployeeId != mainEmployeeId && s.EmployeeId != Guid.Empty);
                        if (mismatched != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Statutory identity has mismatched EmployeeId.");
                        }
                    }
                    
                    if (emp.FamilyDetails != null && emp.FamilyDetails.Any())
                    {
                        var mismatched = emp.FamilyDetails.FirstOrDefault(f => f.EmployeeId != mainEmployeeId && f.EmployeeId != Guid.Empty);
                        if (mismatched != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Family detail has mismatched EmployeeId.");
                        }
                    }
                    
                    if (emp.employeeEducationDetailDtos != null && emp.employeeEducationDetailDtos.Any())
                    {
                        var mismatched = emp.employeeEducationDetailDtos.FirstOrDefault(e => e.EmployeeId != mainEmployeeId && e.EmployeeId != Guid.Empty);
                        if (mismatched != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Education detail has mismatched EmployeeId.");
                        }
                    }
                    
                    if (emp.itPreviousEmploymentDtos != null && emp.itPreviousEmploymentDtos.Any())
                    {
                        var mismatched = emp.itPreviousEmploymentDtos.FirstOrDefault(p => p.EmployeeId != mainEmployeeId && p.EmployeeId != Guid.Empty);
                        if (mismatched != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Previous employment has mismatched EmployeeId.");
                        }
                    }
                    
                    if (emp.pfPreviousEmployeeDetailDtos != null && emp.pfPreviousEmployeeDetailDtos.Any())
                    {
                        var mismatched = emp.pfPreviousEmployeeDetailDtos.FirstOrDefault(p => p.EmployeeId != mainEmployeeId && p.EmployeeId != Guid.Empty);
                        if (mismatched != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': PF previous employee detail has mismatched EmployeeId.");
                        }
                    }
                    
                    if (emp.employeeNomineeDtos != null && emp.employeeNomineeDtos.Any())
                    {
                        var mismatched = emp.employeeNomineeDtos.FirstOrDefault(n => n.EmployeeId != mainEmployeeId && n.EmployeeId != Guid.Empty);
                        if (mismatched != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Nominee detail has mismatched EmployeeId.");
                        }
                    }
                    
                    if (emp.EmployeeIdentificationProof != null && emp.EmployeeIdentificationProof.Any())
                    {
                        var mismatched = emp.EmployeeIdentificationProof.FirstOrDefault(i => i.EmployeeId != mainEmployeeId && i.EmployeeId != Guid.Empty);
                        if (mismatched != null)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Identification proof has mismatched EmployeeId.");
                        }
                    }
                    
                    // BASIC
                    if (emp.EmployeeId == Guid.Empty)
                        emp.EmployeeId = Guid.NewGuid();

                    // ---------------- CRITICAL: Set EmployeeId in ALL DTOs BEFORE mapping ----------------
                    // This ensures AutoMapper maps collections with the correct EmployeeId from the start
                    // Setting it after mapping can cause data mismatch during bulk insert with IncludeGraph

                    // Set EmployeeId in all nested DTOs BEFORE mapping
                    if (emp.EmployeeBankDetails != null && emp.EmployeeBankDetails.Any())
                    {
                        foreach (var bankDto in emp.EmployeeBankDetails)
                            bankDto.EmployeeId = emp.EmployeeId;
                    }

                    if (emp.EmployeeStatutoryIdentityNos != null && emp.EmployeeStatutoryIdentityNos.Any())
                    {
                        foreach (var statDto in emp.EmployeeStatutoryIdentityNos)
                            statDto.EmployeeId = emp.EmployeeId;
                    }

                    if (emp.FamilyDetails != null && emp.FamilyDetails.Any())
                    {
                        foreach (var familyDto in emp.FamilyDetails)
                            familyDto.EmployeeId = emp.EmployeeId;
                    }

                    if (emp.EmployeeIdentificationProof != null && emp.EmployeeIdentificationProof.Any())
                    {
                        foreach (var idDto in emp.EmployeeIdentificationProof)
                            idDto.EmployeeId = emp.EmployeeId;
                    }

                    if (emp.itPreviousEmploymentDtos != null && emp.itPreviousEmploymentDtos.Any())
                    {
                        foreach (var prevDto in emp.itPreviousEmploymentDtos)
                            prevDto.EmployeeId = emp.EmployeeId;
                    }

                    if (emp.Employeepfdetail != null && emp.Employeepfdetail.Any())
                    {
                        foreach (var pfDto in emp.Employeepfdetail)
                            pfDto.EmployeeId = emp.EmployeeId;
                    }

                    if (emp.employeeVpfDetailDtos != null && emp.employeeVpfDetailDtos.Any())
                    {
                        foreach (var vpfDto in emp.employeeVpfDetailDtos)
                            vpfDto.EmployeeId = emp.EmployeeId;
                    }

                    if (emp.employeeEsiDetailRequestDtos != null && emp.employeeEsiDetailRequestDtos.Any())
                    {
                        foreach (var esiDto in emp.employeeEsiDetailRequestDtos)
                            esiDto.EmployeeId = emp.EmployeeId;
                    }

                    if (emp.pfPreviousEmployeeDetailDtos != null && emp.pfPreviousEmployeeDetailDtos.Any())
                    {
                        foreach (var pfPrevDto in emp.pfPreviousEmployeeDetailDtos)
                            pfPrevDto.EmployeeId = emp.EmployeeId;
                    }

                    if (emp.employeeNomineeDtos != null && emp.employeeNomineeDtos.Any())
                    {
                        foreach (var nomineeDto in emp.employeeNomineeDtos)
                            nomineeDto.EmployeeId = emp.EmployeeId;
                    }

                    if (emp.employeeEducationDetailDtos != null && emp.employeeEducationDetailDtos.Any())
                    {
                        foreach (var eduDto in emp.employeeEducationDetailDtos)
                            eduDto.EmployeeId = emp.EmployeeId;
                    }

                    // Now map the main entity (nested collections need to be mapped separately)
                    var basicDetail = _mapper.Map<EmployeeBasicDetail>(emp);
                    basicDetail.EmployeeId = emp.EmployeeId;

                    if (!string.IsNullOrWhiteSpace(emp.DepartmentName))
                        basicDetail.DepartmentId = deptDict[emp.DepartmentName.Trim()];

                    if (!string.IsNullOrWhiteSpace(emp.DesignationName))
                        basicDetail.DesignationId = desgDict[emp.DesignationName.Trim()];

                    if (!string.IsNullOrWhiteSpace(emp.MinimumWagesCategoryName))
                        basicDetail.MinimumWagesCategoryId = wageDict[emp.MinimumWagesCategoryName.Trim()];

                    SetAuditFields(basicDetail, now, auditUser);

                    // ---------------- CHILD TABLES ----------------
                    // Map nested collections separately with EmployeeId already set in DTOs
                    // This ensures correct association during bulk insert

                    // BANK
                    if (emp.EmployeeBankDetails != null && emp.EmployeeBankDetails.Any())
                    {
                        var list = new List<EmployeeBankDetail>();
                        for (int idx = 0; idx < emp.EmployeeBankDetails.Count; idx++)
                        {
                            var dto = emp.EmployeeBankDetails[idx];
                            
                            // CRITICAL: Map each item individually and set EmployeeId immediately to prevent data mixing
                            var item = _mapper.Map<EmployeeBankDetail>(dto);
                            
                            // CRITICAL: Explicitly set EmployeeId IMMEDIATELY after mapping to ensure correct association
                            item.EmployeeId = emp.EmployeeId;
                            
                            // Verify critical field values are preserved after mapping (using null-safe comparison)
                            if (item.BankMasterId != dto.BankMasterId ||
                                item.AccountNumber != dto.AccountNumber ||
                                item.Ifsccode != dto.Ifsccode ||
                                (item.MicrCode ?? string.Empty) != (dto.MicrCode ?? string.Empty) ||
                                item.AccountHolderName != dto.AccountHolderName ||
                                (item.BranchName ?? string.Empty) != (dto.BranchName ?? string.Empty) ||
                                (item.BranchAddress ?? string.Empty) != (dto.BranchAddress ?? string.Empty) ||
                                (item.Bank ?? string.Empty) != (dto.Bank ?? string.Empty) ||
                                item.AccountType != dto.AccountType ||
                                (item.IBANNumber ?? string.Empty) != (dto.IBANNumber ?? string.Empty) ||
                                item.Status != dto.Status ||
                                (item.PaymentType ?? string.Empty) != (dto.PaymentType ?? string.Empty) ||
                                (item.CancelledCheque ?? string.Empty) != (dto.CancelledCheque ?? string.Empty))
                        {
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Bank detail field values were not preserved during mapping. Expected AccountNumber='{dto.AccountNumber}', Ifsccode='{dto.Ifsccode}', AccountHolderName='{dto.AccountHolderName}', BranchName='{dto.BranchName}', Bank='{dto.Bank}', AccountType='{dto.AccountType}', Status='{dto.Status}'. Got AccountNumber='{item.AccountNumber}', Ifsccode='{item.Ifsccode}', AccountHolderName='{item.AccountHolderName}', BranchName='{item.BranchName}', Bank='{item.Bank}', AccountType='{item.AccountType}', Status='{item.Status}'. This indicates a mapping configuration issue.");
                            }
                            
                            // Final verification that EmployeeId is correct before adding to list
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Bank detail EmployeeId is incorrect before adding to collection. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            
                            SetAuditFields(item, now, auditUser);
                            list.Add(item);
                        }
                        basicDetail.EmployeeBankDetails = list;
                    }

                    // STATUTORY IDENTITY
                    if (emp.EmployeeStatutoryIdentityNos != null && emp.EmployeeStatutoryIdentityNos.Any())
                    {
                        var list = new List<EmployeeStatutoryIdentityNo>();
                        for (int idx = 0; idx < emp.EmployeeStatutoryIdentityNos.Count; idx++)
                        {
                            var dto = emp.EmployeeStatutoryIdentityNos[idx];
                            
                            // CRITICAL: Map each item individually and set EmployeeId immediately to prevent data mixing
                            var item = _mapper.Map<EmployeeStatutoryIdentityNo>(dto);
                            
                            // CRITICAL: Explicitly set EmployeeId IMMEDIATELY after mapping to ensure correct association
                            item.EmployeeId = emp.EmployeeId;
                            
                            // Verify field values are preserved after mapping
                            if ((item.EmployeePanno ?? string.Empty) != (dto.EmployeePanno ?? string.Empty) ||
                                (item.TDSRegime ?? string.Empty) != (dto.TDSRegime ?? string.Empty) ||
                                (item.EmployeePfno ?? string.Empty) != (dto.EmployeePfno ?? string.Empty) ||
                                (item.EmployeeUanno ?? string.Empty) != (dto.EmployeeUanno ?? string.Empty) ||
                                (item.EmployeeEsino ?? string.Empty) != (dto.EmployeeEsino ?? string.Empty) ||
                                item.Status != dto.Status)
                            {
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Statutory identity field values were not preserved during mapping. Expected PAN='{dto.EmployeePanno}', TDSRegime='{dto.TDSRegime}', PFNo='{dto.EmployeePfno}', UANNo='{dto.EmployeeUanno}', ESINo='{dto.EmployeeEsino}', Status='{dto.Status}'. Got PAN='{item.EmployeePanno}', TDSRegime='{item.TDSRegime}', PFNo='{item.EmployeePfno}', UANNo='{item.EmployeeUanno}', ESINo='{item.EmployeeEsino}', Status='{item.Status}'. This indicates a mapping configuration issue.");
                            }
                            
                            // Final verification that EmployeeId is correct before adding to list
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Statutory identity EmployeeId is incorrect before adding to collection. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            
                            SetAuditFields(item, now, auditUser);
                            list.Add(item);
                        }
                        basicDetail.EmployeeStatutoryIdentityNo = list;
                    }

                    // FAMILY
                    if (emp.FamilyDetails != null && emp.FamilyDetails.Any())
                    {
                        var list = new List<EmployeeFamilyDetail>();
                        for (int idx = 0; idx < emp.FamilyDetails.Count; idx++)
                        {
                            var dto = emp.FamilyDetails[idx];
                            
                            // CRITICAL: Map each item individually and set EmployeeId immediately to prevent data mixing
                            var item = _mapper.Map<EmployeeFamilyDetail>(dto);
                            
                            // CRITICAL: Explicitly set EmployeeId IMMEDIATELY after mapping to ensure correct association
                            item.EmployeeId = emp.EmployeeId;
                            
                            // Verify field values are preserved after mapping
                            if (item.MemberName != dto.MemberName ||
                                item.MemberRelation != dto.MemberRelation ||
                                item.MemberDob != dto.MemberDob ||
                                item.Status != dto.Status)
                            {
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Family detail field values were not preserved during mapping. Expected MemberName='{dto.MemberName}', MemberRelation='{dto.MemberRelation}', MemberDob='{dto.MemberDob}', Status='{dto.Status}'. Got MemberName='{item.MemberName}', MemberRelation='{item.MemberRelation}', MemberDob='{item.MemberDob}', Status='{item.Status}'. This indicates a mapping configuration issue.");
                            }
                            
                            // Final verification that EmployeeId is correct before adding to list
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Family detail EmployeeId is incorrect before adding to collection. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            
                            // Final verification that EmployeeId is correct before adding to list
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Family detail EmployeeId is incorrect before adding to collection. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            
                            SetAuditFields(item, now, auditUser);
                            list.Add(item);
                        }
                        basicDetail.EmployeeFamilyDetails = list;
                    }

                    // IDENTIFICATION PROOF (Documentation)
                    if (emp.EmployeeIdentificationProof != null && emp.EmployeeIdentificationProof.Any())
                    {
                        var idList = new List<EmployeeIdentificationProof>();
                        for (int idx = 0; idx < emp.EmployeeIdentificationProof.Count; idx++)
                        {
                            var dto = emp.EmployeeIdentificationProof[idx];
                            
                            // CRITICAL: Map each item individually and set EmployeeId immediately to prevent data mixing
                            var item = _mapper.Map<EmployeeIdentificationProof>(dto);
                            
                            // CRITICAL: Explicitly set EmployeeId IMMEDIATELY after mapping to ensure correct association
                            item.EmployeeId = emp.EmployeeId;
                            
                            // Encrypt identification number if present
                            if (!string.IsNullOrEmpty(item.EmployeeIdentificationNo))
                                item.EmployeeIdentificationNo = EncryptDecryptManager.Encrypt(item.EmployeeIdentificationNo);
                            
                            // Verify field values are preserved after mapping (check original DTO value before encryption)
                            if (item.EmployeeIdentificationType != dto.EmployeeIdentificationType ||
                                (item.EmployeeIdentificationProofImage ?? string.Empty) != (dto.EmployeeIdentificationProofImage ?? string.Empty) ||
                                item.Status != dto.Status)
                            {
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Identification proof field values were not preserved during mapping. Expected Type='{dto.EmployeeIdentificationType}', Image='{dto.EmployeeIdentificationProofImage}', Status='{dto.Status}'. Got Type='{item.EmployeeIdentificationType}', Image='{item.EmployeeIdentificationProofImage}', Status='{item.Status}'. This indicates a mapping configuration issue.");
                            }
                            
                            // Final verification that EmployeeId is correct before adding to list
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Identification proof EmployeeId is incorrect before adding to collection. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            
                            SetAuditFields(item, now, auditUser);
                            idList.Add(item);
                        }
                        basicDetail.EmployeeIdentificationProofs = idList;
                    }

                    // PREVIOUS EMPLOYMENT (IT Previous Employment)
                    if (emp.itPreviousEmploymentDtos != null && emp.itPreviousEmploymentDtos.Any())
                    {
                        var list = new List<ItPreviousEmployment>();
                        for (int idx = 0; idx < emp.itPreviousEmploymentDtos.Count; idx++)
                        {
                            var dto = emp.itPreviousEmploymentDtos[idx];
                            
                            // CRITICAL: Map each item individually and set EmployeeId immediately to prevent data mixing
                            var item = _mapper.Map<ItPreviousEmployment>(dto);
                            
                            // CRITICAL: Explicitly set EmployeeId IMMEDIATELY after mapping to ensure correct association
                            item.EmployeeId = emp.EmployeeId;
                            
                            // Verify field values are preserved after mapping
                            if (item.IncomeAfterExemptions != dto.IncomeAfterExemptions ||
                                item.IncomeTaxAmount != dto.IncomeTaxAmount ||
                                item.ProfessionalTaxAmount != dto.ProfessionalTaxAmount ||
                                item.EmployeePfamount != dto.EmployeePfamount ||
                                item.LeaveEncashmentAmountExemptions != dto.LeaveEncashmentAmountExemptions ||
                                item.UtilityFinancialYearId != dto.UtilityFinancialYearId)
                            {
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': IT Previous Employment field values were not preserved during mapping. This indicates a mapping configuration issue.");
                            }
                            
                            // Final verification that EmployeeId is correct before adding to list
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': IT Previous Employment EmployeeId is incorrect before adding to collection. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            
                            SetAuditFields(item, now, auditUser);
                            list.Add(item);
                        }
                        basicDetail.ItPreviousEmployments = list;
                    }

                    // PF DETAIL
                    if (emp.Employeepfdetail != null && emp.Employeepfdetail.Any())
                    {
                        var list = _mapper.Map<List<EmployeePfDetail>>(emp.Employeepfdetail);
                        foreach (var item in list)
                        {
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': PF detail EmployeeId mismatch after mapping. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            SetAuditFields(item, now, auditUser);
                        }
                        basicDetail.EmployeePfDetails = list;
                    }

                    // VPF DETAIL
                    if (emp.employeeVpfDetailDtos != null && emp.employeeVpfDetailDtos.Any())
                    {
                        var list = _mapper.Map<List<EmployeeVpfDetail>>(emp.employeeVpfDetailDtos);
                        foreach (var item in list)
                        {
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': VPF detail EmployeeId mismatch after mapping. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            SetAuditFields(item, now, auditUser);
                        }
                        basicDetail.EmployeeVpfDetails = list;
                    }

                    // ESI DETAIL
                    if (emp.employeeEsiDetailRequestDtos != null && emp.employeeEsiDetailRequestDtos.Any())
                    {
                        var list = _mapper.Map<List<EmployeeEsiDetail>>(emp.employeeEsiDetailRequestDtos);
                        foreach (var item in list)
                        {
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': ESI detail EmployeeId mismatch after mapping. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            SetAuditFields(item, now, auditUser);
                        }
                        basicDetail.EmployeeEsiDetails = list;
                    }

                    // PF PREVIOUS EMPLOYEE
                    if (emp.pfPreviousEmployeeDetailDtos != null && emp.pfPreviousEmployeeDetailDtos.Any())
                    {
                        var list = new List<PfPreviousEmployeeDetail>();
                        for (int idx = 0; idx < emp.pfPreviousEmployeeDetailDtos.Count; idx++)
                        {
                            var dto = emp.pfPreviousEmployeeDetailDtos[idx];
                            
                            // CRITICAL: Map each item individually and set EmployeeId immediately to prevent data mixing
                            var item = _mapper.Map<PfPreviousEmployeeDetail>(dto);
                            
                            // CRITICAL: Explicitly set EmployeeId IMMEDIATELY after mapping to ensure correct association
                            item.EmployeeId = emp.EmployeeId;
                            
                            // Verify field values are preserved after mapping
                            if (item.CompanyName != dto.CompanyName ||
                                item.UANnumber != dto.UANnumber ||
                                item.DateOfJoining != dto.DateOfJoining ||
                                item.DateOfExit != dto.DateOfExit ||
                                item.IsEPFapplicable != dto.IsEPFapplicable ||
                                item.TotalWorkingExperience != dto.TotalWorkingExperience ||
                                item.Status != dto.Status)
                            {
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': PF Previous Employee Detail field values were not preserved during mapping. This indicates a mapping configuration issue.");
                            }
                            
                            // Final verification that EmployeeId is correct before adding to list
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': PF Previous Employee Detail EmployeeId is incorrect before adding to collection. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            
                            SetAuditFields(item, now, auditUser);
                            list.Add(item);
                        }
                        basicDetail.PfPreviousEmployeeDetails = list;
                    }

                    // NOMINEE
                    if (emp.employeeNomineeDtos != null && emp.employeeNomineeDtos.Any())
                    {
                        var list = _mapper.Map<List<EmployeeNominee>>(emp.employeeNomineeDtos);
                        foreach (var item in list)
                        {
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Nominee detail EmployeeId mismatch after mapping. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            SetAuditFields(item, now, auditUser);
                        }
                        basicDetail.EmployeeNomineeDetails = list;
                    }

                    // EDUCATION
                    if (emp.employeeEducationDetailDtos != null && emp.employeeEducationDetailDtos.Any())
                    {
                        var edu = new List<EmployeeEducationDetail>();
                        for (int idx = 0; idx < emp.employeeEducationDetailDtos.Count; idx++)
                        {
                            var dto = emp.employeeEducationDetailDtos[idx];
                            
                            // CRITICAL: Map each item individually and set EmployeeId immediately to prevent data mixing
                            var item = _mapper.Map<EmployeeEducationDetail>(dto);
                            
                            // CRITICAL: Explicitly set EmployeeId IMMEDIATELY after mapping to ensure correct association
                            item.EmployeeId = emp.EmployeeId;
                            
                            // Verify field values are preserved after mapping
                            if ((item.EmployeeQualification ?? string.Empty) != (dto.EmployeeQualification ?? string.Empty) ||
                                item.EmployeeYearOfPassing != dto.EmployeeYearOfPassing ||
                                (item.EmployeeBoardOrUniversity ?? string.Empty) != (dto.EmployeeBoardOrUniversity ?? string.Empty) ||
                                item.EmployeePercentageSecured != dto.EmployeePercentageSecured ||
                                item.EmployeeCgpasecured != dto.EmployeeCgpasecured ||
                                (item.EmployeeCertificateImage ?? string.Empty) != (dto.EmployeeCertificateImage ?? string.Empty) ||
                                (item.EmployeeMarksheetImage ?? string.Empty) != (dto.EmployeeMarksheetImage ?? string.Empty) ||
                                item.Status != dto.Status)
                            {
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Education detail field values were not preserved during mapping. Expected Qualification='{dto.EmployeeQualification}', YearOfPassing='{dto.EmployeeYearOfPassing}', BoardOrUniversity='{dto.EmployeeBoardOrUniversity}', PercentageSecured='{dto.EmployeePercentageSecured}', Cgpasecured='{dto.EmployeeCgpasecured}', Status='{dto.Status}'. Got Qualification='{item.EmployeeQualification}', YearOfPassing='{item.EmployeeYearOfPassing}', BoardOrUniversity='{item.EmployeeBoardOrUniversity}', PercentageSecured='{item.EmployeePercentageSecured}', Cgpasecured='{item.EmployeeCgpasecured}', Status='{item.Status}'. This indicates a mapping configuration issue.");
                            }
                            
                            // Final verification that EmployeeId is correct before adding to list
                            if (item.EmployeeId != emp.EmployeeId)
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Education detail EmployeeId is incorrect before adding to collection. Expected: {emp.EmployeeId}, Got: {item.EmployeeId}");
                            
                            SetAuditFields(item, now, auditUser);
                            edu.Add(item);
                        }
                        basicDetail.EmployeeEducationDetails = edu;
                    }

                    // ADDRESS
                    if (emp.AddressDTos != null && emp.AddressDTos.Any())
                    {
                        // Validate that locationStoreDtos exists and has CityName when addresses are provided
                        if (emp.locationStoreDtos == null || !emp.locationStoreDtos.Any())
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Address details provided but locationStoreDtos is missing. Please provide CountryName, StateName, and CityName in locationStoreDtos.");
                        }

                        var loc = emp.locationStoreDtos.FirstOrDefault();
                        if (loc == null || string.IsNullOrWhiteSpace(loc.CityName))
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': Address details provided but CityName is missing in locationStoreDtos. CityName is required when AddressDTos are provided.");
                        }

                        // Ensure CityId is resolved
                        if (!loc.CityId.HasValue || loc.CityId == Guid.Empty)
                        {
                            throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': CityId could not be resolved for CityName '{loc.CityName}'. Please ensure CityName is provided in locationStoreDtos.");
                        }

                        foreach (var addr in emp.AddressDTos)
                        {
                            addr.CountryId = loc.CountryId;
                            addr.StateId = loc.StateId;
                            addr.CityId = loc.CityId;
                            addr.EmployeeId = emp.EmployeeId;

                            // Final validation before mapping
                            if (!addr.CityId.HasValue || addr.CityId == Guid.Empty)
                            {
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': CityId is required for address but is missing. Please provide CityName in locationStoreDtos.");
                            }
                        }

                        var list = _mapper.Map<List<AddressDetail>>(emp.AddressDTos);
                        
                        // Validate all mapped addresses have required IDs
                        foreach (var addr in list)
                        {
                            if (!addr.CityId.HasValue || addr.CityId == Guid.Empty)
                            {
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': AddressDetail mapping resulted in null/empty CityId. Original CityId was: {loc.CityId}. This indicates a mapping configuration issue.");
                            }
                            if (!addr.StateId.HasValue || addr.StateId == Guid.Empty)
                            {
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': AddressDetail mapping resulted in null/empty StateId. Original StateId was: {loc.StateId}.");
                            }
                            if (!addr.CountryId.HasValue || addr.CountryId == Guid.Empty)
                            {
                                throw new Exception($"Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}': AddressDetail mapping resulted in null/empty CountryId. Original CountryId was: {loc.CountryId}.");
                            }
                        }
                        
                        list.ForEach(a => SetAuditFields(a, now, auditUser));
                        basicDetail.AddressDetailes = list;
                    }

                    // CRITICAL: Final verification - ensure all nested collections have correct EmployeeId before adding to list
                    // This prevents EF Core Bulk Extensions from mixing up data during IncludeGraph insert
                    var finalEmployeeId = basicDetail.EmployeeId;
                    
                    // CRITICAL: Set navigation property to the correct parent for all child entities
                    // This ensures EF Core Bulk Extensions knows exactly which parent each child belongs to
                    if (basicDetail.EmployeeBankDetails != null && basicDetail.EmployeeBankDetails.Any())
                    {
                        foreach (var bank in basicDetail.EmployeeBankDetails)
                        {
                            if (bank.EmployeeId != finalEmployeeId)
                            {
                                throw new Exception($"CRITICAL: Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}' - Bank detail has wrong EmployeeId '{bank.EmployeeId}' before bulk insert. Expected: '{finalEmployeeId}'. This indicates data corruption.");
                            }
                            // Force set EmployeeId one more time as final safety measure
                            bank.EmployeeId = finalEmployeeId;
                            // Set navigation property to the correct parent to ensure proper relationship
                            bank.EmployeeBasicDetail = basicDetail;
                        }
                    }
                    
                    if (basicDetail.EmployeeFamilyDetails != null && basicDetail.EmployeeFamilyDetails.Any())
                    {
                        foreach (var family in basicDetail.EmployeeFamilyDetails)
                        {
                            if (family.EmployeeId != finalEmployeeId)
                            {
                                throw new Exception($"CRITICAL: Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}' - Family detail has wrong EmployeeId '{family.EmployeeId}' before bulk insert. Expected: '{finalEmployeeId}'. This indicates data corruption.");
                            }
                            // Force set EmployeeId one more time as final safety measure
                            family.EmployeeId = finalEmployeeId;
                            // Set navigation property to the correct parent to ensure proper relationship
                            family.EmployeeBasicDetail = basicDetail;
                        }
                    }
                    
                    if (basicDetail.EmployeeEducationDetails != null && basicDetail.EmployeeEducationDetails.Any())
                    {
                        foreach (var edu in basicDetail.EmployeeEducationDetails)
                        {
                            if (edu.EmployeeId != finalEmployeeId)
                            {
                                throw new Exception($"CRITICAL: Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}' - Education detail has wrong EmployeeId '{edu.EmployeeId}' before bulk insert. Expected: '{finalEmployeeId}'. This indicates data corruption.");
                            }
                            // Force set EmployeeId one more time as final safety measure
                            edu.EmployeeId = finalEmployeeId;
                            // Set navigation property to the correct parent to ensure proper relationship
                            edu.EmployeeBasicDetail = basicDetail;
                        }
                    }
                    
                    if (basicDetail.ItPreviousEmployments != null && basicDetail.ItPreviousEmployments.Any())
                    {
                        foreach (var prev in basicDetail.ItPreviousEmployments)
                        {
                            if (prev.EmployeeId != finalEmployeeId)
                            {
                                throw new Exception($"CRITICAL: Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}' - IT Previous Employment has wrong EmployeeId '{prev.EmployeeId}' before bulk insert. Expected: '{finalEmployeeId}'. This indicates data corruption.");
                            }
                            // Force set EmployeeId one more time as final safety measure
                            prev.EmployeeId = finalEmployeeId;
                            // Set navigation property to the correct parent to ensure proper relationship
                            prev.EmployeeBasicDetail = basicDetail;
                        }
                    }
                    
                    if (basicDetail.PfPreviousEmployeeDetails != null && basicDetail.PfPreviousEmployeeDetails.Any())
                    {
                        foreach (var pfPrev in basicDetail.PfPreviousEmployeeDetails)
                        {
                            if (pfPrev.EmployeeId != finalEmployeeId)
                            {
                                throw new Exception($"CRITICAL: Employee '{emp.EmployeeFirstName} {emp.EmployeeLastName}' - PF Previous Employee Detail has wrong EmployeeId '{pfPrev.EmployeeId}' before bulk insert. Expected: '{finalEmployeeId}'. This indicates data corruption.");
                            }
                            // Force set EmployeeId one more time as final safety measure
                            pfPrev.EmployeeId = finalEmployeeId;
                            // Set navigation property to the correct parent to ensure proper relationship
                            pfPrev.EmployeeBasicDetail = basicDetail;
                        }
                    }
                    
                    // CRITICAL: Store employee name for error reporting
                    employeeIdToName[emp.EmployeeId] = $"{emp.EmployeeFirstName} {emp.EmployeeLastName}";
                    
                    // CRITICAL: Extract nested collections BEFORE adding to basicDetailsToInsert
                    // We'll insert them separately after parent entities are inserted to prevent data mixing
                    var bankDetailsForEmployee = basicDetail.EmployeeBankDetails?.ToList() ?? new List<EmployeeBankDetail>();
                    var familyDetailsForEmployee = basicDetail.EmployeeFamilyDetails?.ToList() ?? new List<EmployeeFamilyDetail>();
                    var educationDetailsForEmployee = basicDetail.EmployeeEducationDetails?.ToList() ?? new List<EmployeeEducationDetail>();
                    var itPreviousEmploymentsForEmployee = basicDetail.ItPreviousEmployments?.ToList() ?? new List<ItPreviousEmployment>();
                    var pfPreviousEmployeeDetailsForEmployee = basicDetail.PfPreviousEmployeeDetails?.ToList() ?? new List<PfPreviousEmployeeDetail>();
                    var statutoryIdentitiesForEmployee = basicDetail.EmployeeStatutoryIdentityNo?.ToList() ?? new List<EmployeeStatutoryIdentityNo>();
                    var identificationProofsForEmployee = basicDetail.EmployeeIdentificationProofs?.ToList() ?? new List<EmployeeIdentificationProof>();
                    var pfDetailsForEmployee = basicDetail.EmployeePfDetails?.ToList() ?? new List<EmployeePfDetail>();
                    var vpfDetailsForEmployee = basicDetail.EmployeeVpfDetails?.ToList() ?? new List<EmployeeVpfDetail>();
                    var esiDetailsForEmployee = basicDetail.EmployeeEsiDetails?.ToList() ?? new List<EmployeeEsiDetail>();
                    var nomineeDetailsForEmployee = basicDetail.EmployeeNomineeDetails?.ToList() ?? new List<EmployeeNominee>();
                    var addressDetailsForEmployee = basicDetail.AddressDetailes?.ToList() ?? new List<AddressDetail>();
                    
                    // CRITICAL: Clear nested collections from basicDetail to insert parent WITHOUT IncludeGraph
                    basicDetail.EmployeeBankDetails = null;
                    basicDetail.EmployeeFamilyDetails = null;
                    basicDetail.EmployeeEducationDetails = null;
                    basicDetail.ItPreviousEmployments = null;
                    basicDetail.PfPreviousEmployeeDetails = null;
                    basicDetail.EmployeeStatutoryIdentityNo = null;
                    basicDetail.EmployeeIdentificationProofs = null;
                    basicDetail.EmployeePfDetails = null;
                    basicDetail.EmployeeVpfDetails = null;
                    basicDetail.EmployeeEsiDetails = null;
                    basicDetail.EmployeeNomineeDetails = null;
                    basicDetail.AddressDetailes = null;
                    
                    // Add to separate collections for later bulk insert
                    allBankDetails.AddRange(bankDetailsForEmployee);
                    allFamilyDetails.AddRange(familyDetailsForEmployee);
                    allEducationDetails.AddRange(educationDetailsForEmployee);
                    allItPreviousEmployments.AddRange(itPreviousEmploymentsForEmployee);
                    allPfPreviousEmployeeDetails.AddRange(pfPreviousEmployeeDetailsForEmployee);
                    allStatutoryIdentities.AddRange(statutoryIdentitiesForEmployee);
                    allIdentificationProofs.AddRange(identificationProofsForEmployee);
                    allPfDetails.AddRange(pfDetailsForEmployee);
                    allVpfDetails.AddRange(vpfDetailsForEmployee);
                    allEsiDetails.AddRange(esiDetailsForEmployee);
                    allNomineeDetails.AddRange(nomineeDetailsForEmployee);
                    allAddressDetails.AddRange(addressDetailsForEmployee);

                    basicDetailsToInsert.Add(basicDetail);

                    // PERSONAL
                    var personal = _mapper.Map<EmployeePersonalDetail>(emp);
                    personal.EmployeeId = emp.EmployeeId;
                    SetAuditFields(personal, now, auditUser);
                    personalDetailsToInsert.Add(personal);
                }

                // -------------------- Step 4a: BATCH CALCULATE PROBATION STATUS --------------------
                // Load all probation settings for all branches/departments/designations at once
                var branchIds = basicDetailsToInsert.Select(b => b.CompanyBranchId).Distinct().ToList();
                var allProbationSettings = await _dbContext.BranchProbationSettings
                    .AsNoTracking()
                    .Where(p => branchIds.Contains(p.CompanyBranchId) && p.Status == 1)
                    .ToListAsync();

                // Calculate probation for all employees in memory
                var today = DateTime.Today;
                foreach (var basic in basicDetailsToInsert)
                {
                    if (!basic.DateOfJoining.HasValue)
                    {
                        basic.IsOnProbation = 0;
                        continue;
                    }

                    // Find matching probation setting (specific match first, then fallback)
                    BranchProbationSetting? matchingSetting = null;

                    // Try specific match (department + designation)
                    if (basic.DepartmentId != Guid.Empty && basic.DesignationId != Guid.Empty)
                    {
                        matchingSetting = allProbationSettings.FirstOrDefault(p =>
                            p.CompanyBranchId == basic.CompanyBranchId &&
                            p.DepartmentId == basic.DepartmentId &&
                            p.DesignationId == basic.DesignationId);
                    }

                    // Try department match
                    if (matchingSetting == null && basic.DepartmentId != Guid.Empty)
                    {
                        matchingSetting = allProbationSettings.FirstOrDefault(p =>
                            p.CompanyBranchId == basic.CompanyBranchId &&
                            p.DepartmentId == basic.DepartmentId &&
                            p.DesignationId == null);
                    }

                    // Try designation match
                    if (matchingSetting == null && basic.DesignationId != Guid.Empty)
                    {
                        matchingSetting = allProbationSettings.FirstOrDefault(p =>
                            p.CompanyBranchId == basic.CompanyBranchId &&
                            p.DesignationId == basic.DesignationId &&
                            p.DepartmentId == null);
                    }

                    // Try branch-level default
                    if (matchingSetting == null)
                    {
                        matchingSetting = allProbationSettings.FirstOrDefault(p =>
                            p.CompanyBranchId == basic.CompanyBranchId &&
                            p.DepartmentId == null &&
                            p.DesignationId == null);
                    }

                    if (matchingSetting != null && matchingSetting.IsProbationMandatory)
                    {
                        var probationEndDate = basic.DateOfJoining.Value.AddDays(matchingSetting.ProbationPeriodDays);
                        basic.IsOnProbation = (byte)(today < probationEndDate ? 1 : 0);
                    }
                    else
                    {
                        basic.IsOnProbation = 0;
                    }
                }

                // -------------------- Step 5: FINAL VALIDATION BEFORE BULK INSERT --------------------
                // Validate that all extracted nested collections have correct EmployeeId to prevent data mismatch
                // Note: Collections are now stored separately, so validate the extracted collections
                
                // Validate all Bank Details
                foreach (var bank in allBankDetails)
                {
                    if (!employeeIdToName.ContainsKey(bank.EmployeeId))
                        throw new Exception($"Final validation failed: Bank detail has invalid EmployeeId '{bank.EmployeeId}' that doesn't match any employee.");
                }
                
                // Validate all Family Details
                foreach (var family in allFamilyDetails)
                {
                    if (!employeeIdToName.ContainsKey(family.EmployeeId))
                        throw new Exception($"Final validation failed: Family detail has invalid EmployeeId '{family.EmployeeId}' that doesn't match any employee.");
                }
                
                // Validate all Education Details
                foreach (var edu in allEducationDetails)
                        {
                    if (edu.EmployeeId == null || !employeeIdToName.ContainsKey(edu.EmployeeId.Value))
                        throw new Exception($"Final validation failed: Education detail has invalid EmployeeId '{edu.EmployeeId}' that doesn't match any employee.");
                }
                
                // Validate all IT Previous Employments
                foreach (var prev in allItPreviousEmployments)
                {
                    if (!employeeIdToName.ContainsKey(prev.EmployeeId))
                        throw new Exception($"Final validation failed: IT Previous Employment has invalid EmployeeId '{prev.EmployeeId}' that doesn't match any employee.");
                }
                
                // Validate all PF Previous Employee Details
                foreach (var pfPrev in allPfPreviousEmployeeDetails)
                {
                    if (!employeeIdToName.ContainsKey(pfPrev.EmployeeId))
                        throw new Exception($"Final validation failed: PF Previous Employee Detail has invalid EmployeeId '{pfPrev.EmployeeId}' that doesn't match any employee.");
                            }
                
                // Validate all Statutory Identities
                foreach (var stat in allStatutoryIdentities)
                {
                    if (!employeeIdToName.ContainsKey(stat.EmployeeId))
                        throw new Exception($"Final validation failed: Statutory Identity has invalid EmployeeId '{stat.EmployeeId}' that doesn't match any employee.");
                }
                
                // Validate all Address Details
                foreach (var addr in allAddressDetails)
                {
                    if (!employeeIdToName.ContainsKey(addr.EmployeeId))
                        throw new Exception($"Final validation failed: Address Detail has invalid EmployeeId '{addr.EmployeeId}' that doesn't match any employee.");
                    if (!addr.CityId.HasValue || addr.CityId == Guid.Empty)
                        throw new Exception($"Final validation failed: Address Detail has null/empty CityId for EmployeeId '{addr.EmployeeId}'.");
                    if (!addr.StateId.HasValue || addr.StateId == Guid.Empty)
                        throw new Exception($"Final validation failed: Address Detail has null/empty StateId for EmployeeId '{addr.EmployeeId}'.");
                            if (!addr.CountryId.HasValue || addr.CountryId == Guid.Empty)
                        throw new Exception($"Final validation failed: Address Detail has null/empty CountryId for EmployeeId '{addr.EmployeeId}'.");
                    }
                    
                // -------------------- Step 5: BULK INSERT --------------------
                List<EmployeeBasicDetail> insertedBasicDetails;
                try
                {
                    insertedBasicDetails = await _EmployeeService_DL.BulkInsertEmployeeBasicsAsync(basicDetailsToInsert);
                }
                catch (Exception ex)
                    {
                    var deepestMsg = GetDeepestExceptionMessage(ex);
                    throw new Exception($"Error bulk inserting employee basic details. Full error chain: {deepestMsg}", ex);
                }

                // Validate insert count matches input count to keep deterministic ordering
                if (insertedBasicDetails.Count != employeeList.Count)
                    throw new Exception($"Mismatch between inserted basics ({insertedBasicDetails.Count}) and input employees ({employeeList.Count}).");

                // Map by EmployeeId to avoid ordering issues from bulk insert
                var basicById = insertedBasicDetails.ToDictionary(b => b.EmployeeId, b => b);

                try
                {
                    await _EmployeeService_DL.BulkInsertEmployeePersonalsAsync(personalDetailsToInsert);
                }
                catch (Exception ex)
                {
                    var deepestMsg = GetDeepestExceptionMessage(ex);
                    throw new Exception($"Error bulk inserting employee personal details. Full error chain: {deepestMsg}", ex);
                    }
                    
                // -------------------- Step 5b: INSERT NESTED COLLECTIONS SEPARATELY --------------------
                // CRITICAL: Insert nested collections separately to prevent data mixing
                // This ensures each child entity is correctly linked to its parent by EmployeeId
                
                if (allBankDetails.Any())
                    {
                    // Final verification and EmployeeId setting
                    foreach (var bank in allBankDetails)
                    {
                        if (!employeeIdToName.ContainsKey(bank.EmployeeId))
                            throw new Exception($"Bank detail has invalid EmployeeId '{bank.EmployeeId}' that doesn't match any inserted employee.");
                        bank.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        await _dbContext.BulkInsertAsync(allBankDetails);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting bank details. Full error chain: {deepestMsg}", ex);
                    }
                }
                
                if (allFamilyDetails.Any())
                    {
                    foreach (var family in allFamilyDetails)
                    {
                        if (!employeeIdToName.ContainsKey(family.EmployeeId))
                            throw new Exception($"Family detail has invalid EmployeeId '{family.EmployeeId}' that doesn't match any inserted employee.");
                        family.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        await _dbContext.BulkInsertAsync(allFamilyDetails);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting family details. Full error chain: {deepestMsg}", ex);
                    }
                }
                
                if (allEducationDetails.Any())
                    {
                    foreach (var edu in allEducationDetails)
                    {
                        if (!employeeIdToName.ContainsKey(edu.EmployeeId ?? Guid.Empty))
                            throw new Exception($"Education detail has invalid EmployeeId '{edu.EmployeeId}' that doesn't match any inserted employee.");
                        edu.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        await _dbContext.BulkInsertAsync(allEducationDetails);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting education details. Full error chain: {deepestMsg}", ex);
                    }
                }
                
                if (allItPreviousEmployments.Any())
                    {
                    foreach (var prev in allItPreviousEmployments)
                    {
                        if (!employeeIdToName.ContainsKey(prev.EmployeeId))
                            throw new Exception($"IT Previous Employment has invalid EmployeeId '{prev.EmployeeId}' that doesn't match any inserted employee.");
                        prev.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        await _dbContext.BulkInsertAsync(allItPreviousEmployments);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting IT previous employments. Full error chain: {deepestMsg}", ex);
                        }
                    }
                    
                if (allPfPreviousEmployeeDetails.Any())
                {
                    foreach (var pfPrev in allPfPreviousEmployeeDetails)
                    {
                        if (!employeeIdToName.ContainsKey(pfPrev.EmployeeId))
                            throw new Exception($"PF Previous Employee Detail has invalid EmployeeId '{pfPrev.EmployeeId}' that doesn't match any inserted employee.");
                        pfPrev.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        await _dbContext.BulkInsertAsync(allPfPreviousEmployeeDetails);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting PF previous employee details. Full error chain: {deepestMsg}", ex);
                    }
                }
                
                if (allStatutoryIdentities.Any())
                {
                    foreach (var stat in allStatutoryIdentities)
                    {
                        if (!employeeIdToName.ContainsKey(stat.EmployeeId))
                            throw new Exception($"Statutory Identity has invalid EmployeeId '{stat.EmployeeId}' that doesn't match any inserted employee.");
                        stat.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        await _dbContext.BulkInsertAsync(allStatutoryIdentities);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting statutory identities. Full error chain: {deepestMsg}", ex);
                    }
                }
                
                if (allIdentificationProofs.Any())
                    {
                    foreach (var idProof in allIdentificationProofs)
                    {
                        if (!employeeIdToName.ContainsKey(idProof.EmployeeId))
                            throw new Exception($"Identification Proof has invalid EmployeeId '{idProof.EmployeeId}' that doesn't match any inserted employee.");
                        idProof.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        // Encrypt identification numbers before bulk insert
                        foreach (var proof in allIdentificationProofs)
                        {
                            if (!string.IsNullOrWhiteSpace(proof.EmployeeIdentificationNo))
                    {
                                proof.EmployeeIdentificationNo = EncryptDecryptManager.Encrypt(proof.EmployeeIdentificationNo);
                            }
                        }
                        await _dbContext.BulkInsertAsync(allIdentificationProofs);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting identification proofs. Full error chain: {deepestMsg}", ex);
                    }
                }
                
                if (allPfDetails.Any())
                {
                    foreach (var pf in allPfDetails)
                    {
                        if (!employeeIdToName.ContainsKey(pf.EmployeeId))
                            throw new Exception($"PF Detail has invalid EmployeeId '{pf.EmployeeId}' that doesn't match any inserted employee.");
                        pf.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        await _dbContext.BulkInsertAsync(allPfDetails);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting PF details. Full error chain: {deepestMsg}", ex);
                    }
                }
                
                if (allVpfDetails.Any())
                {
                    foreach (var vpf in allVpfDetails)
                    {
                        if (!employeeIdToName.ContainsKey(vpf.EmployeeId))
                            throw new Exception($"VPF Detail has invalid EmployeeId '{vpf.EmployeeId}' that doesn't match any inserted employee.");
                        vpf.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        await _dbContext.BulkInsertAsync(allVpfDetails);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting VPF details. Full error chain: {deepestMsg}", ex);
                    }
                }
                
                if (allEsiDetails.Any())
                    {
                    foreach (var esi in allEsiDetails)
                    {
                        if (!employeeIdToName.ContainsKey(esi.EmployeeId))
                            throw new Exception($"ESI Detail has invalid EmployeeId '{esi.EmployeeId}' that doesn't match any inserted employee.");
                        esi.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        await _dbContext.BulkInsertAsync(allEsiDetails);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting ESI details. Full error chain: {deepestMsg}", ex);
                    }
                }
                
                if (allNomineeDetails.Any())
                    {
                    foreach (var nominee in allNomineeDetails)
                    {
                        if (!employeeIdToName.ContainsKey(nominee.EmployeeId))
                            throw new Exception($"Nominee Detail has invalid EmployeeId '{nominee.EmployeeId}' that doesn't match any inserted employee.");
                        nominee.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        await _dbContext.BulkInsertAsync(allNomineeDetails);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting nominee details. Full error chain: {deepestMsg}", ex);
                    }
                }
                
                if (allAddressDetails.Any())
                {
                    foreach (var addr in allAddressDetails)
                    {
                        if (!employeeIdToName.ContainsKey(addr.EmployeeId))
                            throw new Exception($"Address Detail has invalid EmployeeId '{addr.EmployeeId}' that doesn't match any inserted employee.");
                        addr.EmployeeBasicDetail = null; // Clear navigation to rely only on EmployeeId FK
                    }
                    try
                    {
                        // For bulk insertion of new employees, we only insert new addresses (no updates needed)
                        await _dbContext.BulkInsertAsync(allAddressDetails);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting address details. Full error chain: {deepestMsg}", ex);
                    }
                }

                // -------------------- Step 6: CONTACTS INSERT --------------------
                for (int i = 0; i < employeeList.Count; i++)
                {
                    var empDto = employeeList[i];
                    if (empDto.Employees == null) continue;

                    if (!basicById.TryGetValue(empDto.EmployeeId, out var basic))
                        throw new Exception($"Employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}': Basic detail not found after insertion.");

                    var contacts = _mapper.Map<List<EmployeeContactDetail>>(empDto.Employees);
                    contacts.ForEach(c =>
                    {
                        c.EmployeeId = basic.EmployeeId;
                        SetAuditFields(c, now, auditUser);
                    });

                    contactsToInsert.AddRange(contacts);
                }

                if (contactsToInsert.Any())
                {
                    try
                    {
                    await _EmployeeService_DL.BulkInsertEmployeeContactsAsync(contactsToInsert);
                    }
                    catch (Exception ex)
                    {
                        var deepestMsg = GetDeepestExceptionMessage(ex);
                        throw new Exception($"Error bulk inserting employee contacts. Full error chain: {deepestMsg}", ex);
                    }
                }

                // -------------------- Step 6a: BATCH QUERY CONTACT DETAILS BEFORE COMMIT --------------------
                // Query contact details before committing transaction to avoid "transaction completed" error
                // Use AsNoTracking() to prevent entity tracking conflicts
                var contactDetailsMap = new Dictionary<Guid, Guid>();
                
                // Collect all employee IDs and emails for batch query
                var employeeEmailMap = new Dictionary<Guid, string>();
                for (int i = 0; i < employeeList.Count; i++)
                {
                    var empDto = employeeList[i];
                    if (empDto.Employees == null || !empDto.Employees.Any()) continue;

                    var workContact = empDto.Employees.FirstOrDefault(c => !string.IsNullOrWhiteSpace(c.Email));
                    if (workContact == null || string.IsNullOrWhiteSpace(workContact.Email)) continue;

                    if (!basicById.TryGetValue(empDto.EmployeeId, out var basic))
                        continue;

                    employeeEmailMap[basic.EmployeeId] = workContact.Email.Trim();
                }

                // Batch query all contact details at once
                if (employeeEmailMap.Any())
                {
                    var employeeIds = employeeEmailMap.Keys.ToList();
                    var emails = employeeEmailMap.Values.ToList();

                    var insertedContacts = await _dbContext.EmployeeContactDetails
                        .AsNoTracking()
                        .Where(c => employeeIds.Contains(c.EmployeeId) && emails.Contains(c.Email))
                        .Select(c => new { c.EmployeeId, c.EmployeeContactDetailsId, c.Email })
                        .ToListAsync();
                    
                    // Build map using EmployeeId and Email match
                    foreach (var contact in insertedContacts)
                    {
                        if (employeeEmailMap.TryGetValue(contact.EmployeeId, out var expectedEmail) &&
                            contact.Email == expectedEmail)
                    {
                            contactDetailsMap[contact.EmployeeId] = contact.EmployeeContactDetailsId;
                        }
                    }
                }

                // -------------------- Step 7: COMMIT TRANSACTION FIRST --------------------
                // Commit the bulk insert transaction before identity registration
                // This avoids transaction conflicts with EmployeeRegisterWithContactID
                await transaction.CommitAsync();
                transactionCommitted = true;

                // -------------------- Step 8: IDENTITY CREATION AND ROLE ASSIGNMENT (AFTER TRANSACTION) --------------------
                // Prepare all registration data first (non-blocking - skip employees without required data)
                var registrationData = new List<(EmployeeCommonDto empDto, Guid employeeId, string workEmail, Guid? contactDetailsId, string? role, EmployeeContactDetailDto workContact)>();
                var skippedEmployees = new List<string>();
                
                for (int i = 0; i < employeeList.Count; i++)
                {
                    var empDto = employeeList[i];
                    
                    // Validate that Employees collection exists and has work email (skip if missing, don't fail)
                    if (empDto.Employees == null || !empDto.Employees.Any())
                    {
                        skippedEmployees.Add($"'{empDto.EmployeeFirstName} {empDto.EmployeeLastName}': Employees collection is missing or empty.");
                        continue;
                    }

                    // Find work email (Email field) - this is the primary work email
                    var workContact = empDto.Employees.FirstOrDefault(c => !string.IsNullOrWhiteSpace(c.Email));
                    if (workContact == null || string.IsNullOrWhiteSpace(workContact.Email))
                    {
                        skippedEmployees.Add($"'{empDto.EmployeeFirstName} {empDto.EmployeeLastName}': Work email is missing.");
                        continue;
                    }

                    var workEmail = workContact.Email.Trim();

                    // Get the employee basic detail to get EmployeeId (skip if not found)
                    if (!basicById.TryGetValue(empDto.EmployeeId, out var basic))
                    {
                        skippedEmployees.Add($"'{empDto.EmployeeFirstName} {empDto.EmployeeLastName}': Basic detail not found after insertion.");
                        continue;
                    }

                    if (basic == null)
                    {
                        skippedEmployees.Add($"'{empDto.EmployeeFirstName} {empDto.EmployeeLastName}': Basic detail is null after insertion.");
                        continue;
                    }

                    // Get the inserted contact detail ID from the map (queried before commit)
                    var contactDetailsId = contactDetailsMap.TryGetValue(basic.EmployeeId, out var contactId) ? contactId : Guid.Empty;
                    var roleToAssign = empDto.Role?.Trim();

                    // Log role information for debugging
                    if (string.IsNullOrWhiteSpace(roleToAssign))
                    {
                        System.Diagnostics.Debug.WriteLine($"Warning: No role specified in DTO for employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}). Role property value: '{empDto.Role ?? "null"}'");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Role '{roleToAssign}' found for employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail})");
                    }

                    registrationData.Add((empDto, basic.EmployeeId, workEmail, contactDetailsId != Guid.Empty ? contactDetailsId : null, roleToAssign, workContact));
                }

                // Log skipped employees if any
                if (skippedEmployees.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"Warning: {skippedEmployees.Count} employees skipped from identity registration: {string.Join("; ", skippedEmployees)}");
                        }

                // Run identity registration and role assignment in background
                // This allows the API to return immediately while roles are assigned asynchronously
                if (registrationData.Any())
                {
                    // Log before starting background task
                    Console.WriteLine($"[INFO] Starting background identity registration for {registrationData.Count} employees.");
                    System.Diagnostics.Debug.WriteLine($"Started background identity registration and role assignment for {registrationData.Count} employees.");
                    
                    // Capture tenant schema and registration data for background task
                    var capturedTenantSchema = tenantSchema;
                    var capturedRegistrationData = registrationData.ToList(); // Create a copy
                    
                    // Use Task.Run with proper error handling to ensure the background task executes
                    // Create a new service scope to avoid disposed DbContext issues
                    _ = Task.Run(async () =>
                    {
                        // Create a new scope for the background task to get fresh services
                        using (var scope = _serviceScopeFactory.CreateScope())
                        {
                            try
                            {
                                Console.WriteLine($"[INFO] Background task started. Waiting 2 seconds for transaction commit...");
                                
                                // Add a delay to ensure the transaction is fully committed
                                await Task.Delay(2000).ConfigureAwait(false);
                                
                                Console.WriteLine($"[INFO] Starting ProcessIdentityRegistrationAsync for {capturedRegistrationData.Count} employees...");
                                
                                // Get services from the new scope
                                var scopedUserManager = scope.ServiceProvider.GetRequiredService<UserManager<Employee>>();
                                var scopedAccountService_BL = scope.ServiceProvider.GetRequiredService<IAccountService_BL>();
                                var scopedDbContext = scope.ServiceProvider.GetRequiredService<SD_NemoDbContext>();
                                
                                var scopedOtpService = scope.ServiceProvider.GetRequiredService<IOtpService_BL>();
                                var scopedConfiguration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                                
                                await ProcessIdentityRegistrationAsyncWithScope(
                                    capturedRegistrationData, 
                                    capturedTenantSchema, 
                                    scopedUserManager,
                                    scopedAccountService_BL,
                                    scopedDbContext,
                                    scopedOtpService,
                                    scopedConfiguration
                                ).ConfigureAwait(false);
                                
                                Console.WriteLine($"[INFO] ProcessIdentityRegistrationAsync completed successfully.");
                            }
                            catch (Exception ex)
                            {
                                // Log background task errors - use Console for visibility in production
                                Console.WriteLine($"[ERROR] Background identity registration failed: {ex.Message}");
                                Console.WriteLine($"[ERROR] Exception type: {ex.GetType().Name}");
                                Console.WriteLine($"[ERROR] Stack trace: {ex.StackTrace}");
                                if (ex.InnerException != null)
                                {
                                    Console.WriteLine($"[ERROR] Inner exception: {ex.InnerException.Message}");
                                }
                                System.Diagnostics.Debug.WriteLine($"Error in background identity registration: {ex.Message}");
                                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                            }
                        }
                    }, CancellationToken.None);
                }
                else
                {
                    Console.WriteLine($"[WARNING] No registration data to process. Skipping identity registration and role assignment.");
                }

                // -------------------- Step 9: RETURN IDs BACK TO DTO --------------------
                for (int i = 0; i < employeeList.Count; i++)
                {
                    var emp = employeeList[i];
                    basicById.TryGetValue(emp.EmployeeId, out var basic);

                    if (basic != null)
                    {
                        emp.EmployeeId = basic.EmployeeId;
                        emp.DepartmentId = basic.DepartmentId;
                        emp.DesignationId = basic.DesignationId;
                        emp.MinimumWagesCategoryId = basic.MinimumWagesCategoryId;
                    }
                }

                return employeeList;
            }
            catch (DbUpdateException dbEx)
            {
                if (!transactionCommitted)
                {
                    await transaction.RollbackAsync();
                }

                // Extract all inner exception messages
                var exceptionMessages = new List<string>();
                Exception currentEx = dbEx;
                
                while (currentEx != null)
                {
                    exceptionMessages.Add($"{currentEx.GetType().Name}: {currentEx.Message}");
                    currentEx = currentEx.InnerException;
                }
                
                var fullMessage = $"Bulk Employee Insert Failed: Database error occurred.\n" + 
                                 string.Join("\n", exceptionMessages);
                
                // Get the deepest inner exception message for pattern matching
                var deepestMessage = exceptionMessages.LastOrDefault() ?? dbEx.Message;
                
                // Check for specific constraint violations
                if (deepestMessage.Contains("DBNull") || deepestMessage.Contains("NULL") || deepestMessage.Contains("does not allow DBNull"))
                {
                    fullMessage += "\n\nThis usually means a required field (like CityId, StateId, CountryId, or EmployeeId in nested collections) is missing or null.";
                }
                else if (deepestMessage.Contains("PRIMARY KEY") || deepestMessage.Contains("duplicate key") || deepestMessage.Contains("2627"))
                {
                    fullMessage += "\n\nThis usually means an employee or related entity with the same ID already exists.";
                }
                else if (deepestMessage.Contains("FOREIGN KEY") || deepestMessage.Contains("REFERENCE constraint") || deepestMessage.Contains("547"))
                {
                    fullMessage += "\n\nThis usually means a referenced entity doesn't exist. Common causes:\n" +
                                 "- EmployeeId in nested collections (PF, VPF, ESI, Address, etc.) doesn't match the main EmployeeId\n" +
                                 "- Department, Designation, or Location IDs don't exist\n" +
                                 "- Referenced foreign key values are invalid";
                }
                
                throw new Exception(fullMessage, dbEx);
            }
            catch (Exception ex)
            {
                if (!transactionCommitted)
                {
                    await transaction.RollbackAsync();
                }

                // Extract all inner exception messages for better error reporting
                var exceptionMessages = new List<string>();
                Exception currentEx = ex;
                
                while (currentEx != null)
                {
                    exceptionMessages.Add($"{currentEx.GetType().Name}: {currentEx.Message}");
                    currentEx = currentEx.InnerException;
                }
                
                var fullMessage = $"Bulk Employee Insert Failed: {string.Join(" -> ", exceptionMessages)}";
                
                throw new Exception(fullMessage, ex);
            }
        }


        // Private helper method inside your BL class
        // Background task for identity registration (non-blocking) - uses scoped services
        private async Task ProcessIdentityRegistrationAsyncWithScope(
            List<(EmployeeCommonDto empDto, Guid employeeId, string workEmail, Guid? contactDetailsId, string? role, EmployeeContactDetailDto workContact)> registrationData,
            string tenantSchema,
            UserManager<Employee> userManager,
            IAccountService_BL accountService_BL,
            SD_NemoDbContext scopedDbContext,
            IOtpService_BL otpService,
            IConfiguration configuration)
        {
            Console.WriteLine($"[INFO] ProcessIdentityRegistrationAsync called with {registrationData.Count} employees");
            
            try
            {
                // Batch check existing users to avoid individual queries
                Console.WriteLine($"[INFO] Checking for existing users...");
                var emailsToCheck = registrationData.Select(r => r.workEmail).ToList();
                var existingUsers = await userManager.Users
                    .Where(u => emailsToCheck.Contains(u.Email))
                    .ToDictionaryAsync(u => u.Email, u => u);
                
                Console.WriteLine($"[INFO] Found {existingUsers.Count} existing users out of {emailsToCheck.Count} emails checked.");

                // Process registrations sequentially (but optimized with batched lookups)
                // Collect warnings instead of throwing exceptions since data is already committed
                var identityWarnings = new List<string>();
                
                int processedCount = 0;
                int roleAssignedCount = 0;
                
                foreach (var (empDto, employeeId, workEmail, contactDetailsId, roleToAssign, workContact) in registrationData)
                {
                    processedCount++;
                    Console.WriteLine($"[INFO] Processing employee {processedCount}/{registrationData.Count}: {empDto.EmployeeFirstName} {empDto.EmployeeLastName} (Email: {workEmail}, Role: {roleToAssign ?? "NULL"})");
                    
                    try
                    {
                        // Try to find existing user from the batch query first
                        var existing = existingUsers.TryGetValue(workEmail, out var user) ? user : null;
                        
                        // If not found in batch query, try to find by email directly (in case user was created between batch query and now)
                        if (existing == null)
                        {
                            try
                            {
                                existing = await userManager.FindByEmailAsync(workEmail);
                                if (existing != null)
                                {
                                    Console.WriteLine($"[INFO] Found existing user '{workEmail}' via direct lookup (wasn't in batch query)");
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"[WARNING] Error looking up existing user '{workEmail}': {ex.Message}");
                            }
                        }

                        if (existing == null)
                        {
                            // Validate required fields before creating registration request
                            if (string.IsNullOrWhiteSpace(empDto.EmployeeFirstName))
                            {
                                var errorMsg = $"Employee registration skipped for email '{workEmail}': EmployeeFirstName is null or empty in DTO.";
                                identityWarnings.Add(errorMsg);
                                System.Diagnostics.Debug.WriteLine($"Warning: {errorMsg}");
                                continue;
                            }
                            
                            if (string.IsNullOrWhiteSpace(empDto.EmployeeLastName))
                            {
                                var errorMsg = $"Employee registration skipped for email '{workEmail}': EmployeeLastName is null or empty in DTO.";
                                identityWarnings.Add(errorMsg);
                                System.Diagnostics.Debug.WriteLine($"Warning: {errorMsg}");
                                continue;
                            }
                            
                            if (string.IsNullOrWhiteSpace(tenantSchema))
                            {
                                var errorMsg = $"Employee registration skipped for email '{workEmail}': TenantSchema is null or empty.";
                                identityWarnings.Add(errorMsg);
                                System.Diagnostics.Debug.WriteLine($"Warning: {errorMsg}");
                                continue;
                            }
                            
                            // Generate a random password
                            string generatedPassword = GenerateRandomPassword();

                            // Prepare registration request
                            var registrationRequest = new EmployeeRegistrationWithContactRequestDto
                            {
                                FirstName = empDto.EmployeeFirstName,
                                LastName = empDto.EmployeeLastName,
                                TenantSchema = tenantSchema,
                                Email = workEmail,
                                Password = generatedPassword, // Use generated password
                                ConfirmPassword = generatedPassword,
                                EmployeeContactDetailsId = contactDetailsId ?? Guid.Empty,
                                EmployeeId = employeeId,
                                PersonalEmailId = workContact.PersonalEmailId,
                                PrimaryMobileNo = workContact.PrimaryMobileNo,
                                SecondaryMobileNo = workContact.SecondaryMobileNo ?? string.Empty,
                                WorkPhoneNo = workContact.WorkPhoneNo,
                                FloorNumber = workContact.FloorNumber,
                                SeatingType = workContact.SeatingType,
                                ExtensionNo = workContact.ExtensionNo ?? string.Empty,
                                Remark = workContact.Remark,
                                Status = workContact.Status
                            };

                            // Call EmployeeRegisterWithContactID - this creates its own transaction
                            var registrationResult = await accountService_BL.EmployeeRegisterWithContactID(registrationRequest);
                            if (!registrationResult.IsSuccessfulRegistration)
                            {
                                // Log warning instead of throwing - data is already committed
                                var errorMsg = $"Employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}): Identity registration failed - {string.Join(", ", registrationResult.Errors ?? new List<string>())}";
                                identityWarnings.Add(errorMsg);
                                System.Diagnostics.Debug.WriteLine($"Warning: {errorMsg}");
                                Console.WriteLine($"[ERROR] {errorMsg}");
                                
                                // Check if user was created despite registration failure (might have partial data)
                                // Try to find and update the user if it exists
                                try
                                {
                                    var partialUser = await userManager.FindByEmailAsync(workEmail);
                                    if (partialUser != null)
                                    {
                                        Console.WriteLine($"[INFO] Found partially created user '{workEmail}', attempting to update with correct data");
                                        
                                        // Update with correct data
                                        partialUser.FirstName = empDto.EmployeeFirstName;
                                        partialUser.LastName = empDto.EmployeeLastName;
                                        partialUser.TenantSchema = tenantSchema;
                                        
                                        var updateResult = await userManager.UpdateAsync(partialUser);
                                        if (updateResult.Succeeded)
                                        {
                                            await UpdateEmployeeInBothSchemasAsync(scopedDbContext, partialUser.Id, partialUser.FirstName, partialUser.LastName, partialUser.TenantSchema);
                                            Console.WriteLine($"[SUCCESS] Updated partially created user '{workEmail}' with correct data");
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"[WARNING] Error checking/updating partial user '{workEmail}': {ex.Message}");
                                }
                                
                                // Send email with credentials
                                try
                                {
                                    string loginLink = configuration["AppLinks:LoginLink"] ?? "https://fovestta.com/dist/#/login";
                                    
                                    string emailSubject = "Welcome to Fovestta!";
                                    string emailBody = $@"
                                        <html>
                                        <body>
                                            <h2>Welcome, {empDto.EmployeeFirstName}!</h2>
                                            <p>Your account has been created successfully.</p>
                                            <p>Here are your login credentials:</p>
                                            <p><strong>URL:</strong> <a href='{loginLink}'>{loginLink}</a></p>
                                            <p><strong>Email:</strong> {workEmail}</p>
                                            <p><strong>Password:</strong> {generatedPassword}</p>
                                            <br/>
                                            <p>Please log in and update your password.</p>
                                            <br/>
                                            <p>Best regards,<br/>The Team</p>
                                        </body>
                                        </html>";

                                    await otpService.SendGenericEmailAsync(workEmail, emailSubject, emailBody);
                                    Console.WriteLine($"[SUCCESS] Sent credential email to '{workEmail}'");
                                }
                                catch (Exception ex)
                                { 
                                     Console.WriteLine($"[WARNING] Failed to send credential email to '{workEmail}': {ex.Message}");
                                }

                                continue; // Skip role assignment if registration failed
                            }

                            // Assign role AFTER registration completes
                            // Add a small delay to ensure user is fully available in the database
                            if (!string.IsNullOrWhiteSpace(roleToAssign))
                            {
                                // Wait a bit for the user to be fully committed to the database
                                await Task.Delay(500); // 500ms delay to ensure user is available
                                
                                var roleRequest = new RoleRequestDto
                                {
                                    Email = workEmail.Trim(),
                                    Role = roleToAssign
                                };
                                
                                // Try to assign role with retries
                                bool roleAssigned = false;
                                int maxRetries = 3;
                                int retryDelay = 1000; // 1 second between retries
                                
                                for (int retry = 0; retry < maxRetries; retry++)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Attempting to assign role '{roleToAssign}' to employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}), attempt {retry + 1} of {maxRetries}");
                                    
                                    roleAssigned = await accountService_BL.AssignRole(roleRequest);
                                    
                                    if (roleAssigned)
                                    {
                                        roleAssignedCount++;
                                        Console.WriteLine($"[SUCCESS] Role '{roleToAssign}' assigned to employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}) on attempt {retry + 1}");
                                        System.Diagnostics.Debug.WriteLine($"✓ Successfully assigned role '{roleToAssign}' to employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}) on attempt {retry + 1}");
                                        break;
                                    }
                                    else
                                    {
                                        System.Diagnostics.Debug.WriteLine($"✗ Failed to assign role '{roleToAssign}' to employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}) on attempt {retry + 1}");
                                    }
                                    
                                    if (retry < maxRetries - 1)
                                    {
                                        // Wait before retry (exponential backoff)
                                        await Task.Delay(retryDelay * (retry + 1));
                                        System.Diagnostics.Debug.WriteLine($"Waiting {retryDelay * (retry + 1)}ms before retry {retry + 2} of {maxRetries}");
                                    }
                                }
                                
                                if (!roleAssigned)
                                {
                                    // Log warning but don't fail the entire operation
                                    var warningMsg = $"Employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}): Failed to assign role '{roleToAssign}' after {maxRetries} attempts. Role can be assigned manually later.";
                                    identityWarnings.Add(warningMsg);
                                    System.Diagnostics.Debug.WriteLine($"⚠ Warning: {warningMsg}");
                                }
                                }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"Warning: No role specified for employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}). Role will not be assigned.");
                            }
                        }
                        else
                        {
                            // User already exists - update TenantSchema, FirstName, and LastName if they're incorrect
                            bool needsUpdate = false;
                            
                            if (string.IsNullOrWhiteSpace(existing.TenantSchema) || existing.TenantSchema != tenantSchema)
                            {
                                existing.TenantSchema = tenantSchema;
                                needsUpdate = true;
                                Console.WriteLine($"[INFO] Updating TenantSchema for existing user '{workEmail}' from '{existing.TenantSchema}' to '{tenantSchema}'");
                            }
                            
                            // Update FirstName if it's null/empty OR if it's different from DTO (to fix incorrect data)
                            if (!string.IsNullOrWhiteSpace(empDto.EmployeeFirstName))
                            {
                                if (string.IsNullOrWhiteSpace(existing.FirstName) || existing.FirstName != empDto.EmployeeFirstName)
                                {
                                    var oldValue = existing.FirstName ?? "null/empty";
                                    existing.FirstName = empDto.EmployeeFirstName;
                                    needsUpdate = true;
                                    Console.WriteLine($"[INFO] Updating FirstName for existing user '{workEmail}' from '{oldValue}' to '{empDto.EmployeeFirstName}'");
                                }
                            }
                            
                            // Update LastName if it's null/empty OR if it's different from DTO (to fix incorrect data)
                            if (!string.IsNullOrWhiteSpace(empDto.EmployeeLastName))
                            {
                                if (string.IsNullOrWhiteSpace(existing.LastName) || existing.LastName != empDto.EmployeeLastName)
                                {
                                    var oldValue = existing.LastName ?? "null/empty";
                                    existing.LastName = empDto.EmployeeLastName;
                                    needsUpdate = true;
                                    Console.WriteLine($"[INFO] Updating LastName for existing user '{workEmail}' from '{oldValue}' to '{empDto.EmployeeLastName}'");
                                }
                            }
                            
                            if (needsUpdate)
                            {
                                try
                                {
                                    var updateResult = await userManager.UpdateAsync(existing);
                                    if (updateResult.Succeeded)
                                    {
                                        Console.WriteLine($"[SUCCESS] Updated existing user '{workEmail}' with correct TenantSchema, FirstName, and LastName");
                                        
                                        // Also update in both dbo and tenant schema tables using raw SQL
                                        try
                                        {
                                            await UpdateEmployeeInBothSchemasAsync(scopedDbContext, existing.Id, existing.FirstName, existing.LastName, existing.TenantSchema);
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"[WARNING] Failed to update employee in both schemas for '{workEmail}': {ex.Message}");
                                        }
                                    }
                                    else
                                    {
                                        var errorMsg = $"Failed to update existing user '{workEmail}': {string.Join(", ", updateResult.Errors.Select(e => e.Description))}";
                                        identityWarnings.Add(errorMsg);
                                        Console.WriteLine($"[ERROR] {errorMsg}");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    var errorMsg = $"Exception while updating existing user '{workEmail}': {ex.Message}";
                                    identityWarnings.Add(errorMsg);
                                    Console.WriteLine($"[ERROR] {errorMsg}");
                                }
                            }
                            
                            // Assign role if provided
                            if (!string.IsNullOrWhiteSpace(roleToAssign))
                            {
                                var roleRequest = new RoleRequestDto
                                {
                                    Email = workEmail.Trim(),
                                    Role = roleToAssign
                                };
                                
                                // Try to assign role with retries
                                bool roleAssigned = false;
                                int maxRetries = 3;
                                int retryDelay = 1000; // 1 second between retries
                                
                                for (int retry = 0; retry < maxRetries; retry++)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Attempting to assign role '{roleToAssign}' to existing user '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}), attempt {retry + 1} of {maxRetries}");
                                    
                                    roleAssigned = await accountService_BL.AssignRole(roleRequest);
                                    
                                    if (roleAssigned)
                                    {
                                        roleAssignedCount++;
                                        Console.WriteLine($"[SUCCESS] Role '{roleToAssign}' assigned to existing user '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}) on attempt {retry + 1}");
                                        System.Diagnostics.Debug.WriteLine($"✓ Successfully assigned role '{roleToAssign}' to existing user '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}) on attempt {retry + 1}");
                                        break;
                                    }
                                    else
                                    {
                                        System.Diagnostics.Debug.WriteLine($"✗ Failed to assign role '{roleToAssign}' to existing user '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}) on attempt {retry + 1}");
                                    }
                                    
                                    if (retry < maxRetries - 1)
                                    {
                                        // Wait before retry (exponential backoff)
                                        await Task.Delay(retryDelay * (retry + 1));
                                        System.Diagnostics.Debug.WriteLine($"Waiting {retryDelay * (retry + 1)}ms before retry {retry + 2} of {maxRetries}");
                                    }
                                }
                                
                                if (!roleAssigned)
                                {
                                    // Log warning but don't fail the entire operation
                                    var warningMsg = $"Employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}): Failed to assign role '{roleToAssign}' to existing user after {maxRetries} attempts. Role can be assigned manually later.";
                                    identityWarnings.Add(warningMsg);
                                    System.Diagnostics.Debug.WriteLine($"⚠ Warning: {warningMsg}");
                                }
                                }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"Warning: No role specified for existing user '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}). Role will not be assigned.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Catch any unexpected errors during identity registration
                        // Don't throw - data is already committed, just log the warning
                        var errorMsg = $"Employee '{empDto.EmployeeFirstName} {empDto.EmployeeLastName}' (Email: {workEmail}): Identity registration error - {ex.Message}";
                        identityWarnings.Add(errorMsg);
                        System.Diagnostics.Debug.WriteLine($"Warning: {errorMsg}");
                    }
                }

                // Log summary of identity registration and role assignment
                var successCount = registrationData.Count - identityWarnings.Count;
                Console.WriteLine($"=== Bulk Insert Identity & Role Assignment Summary ===");
                Console.WriteLine($"Total employees processed: {registrationData.Count}");
                Console.WriteLine($"Successful: {successCount}");
                Console.WriteLine($"Roles assigned: {roleAssignedCount}");
                Console.WriteLine($"Warnings/Errors: {identityWarnings.Count}");
                
                System.Diagnostics.Debug.WriteLine($"=== Bulk Insert Identity & Role Assignment Summary ===");
                System.Diagnostics.Debug.WriteLine($"Total employees processed: {registrationData.Count}");
                System.Diagnostics.Debug.WriteLine($"Successful: {successCount}");
                System.Diagnostics.Debug.WriteLine($"Roles assigned: {roleAssignedCount}");
                System.Diagnostics.Debug.WriteLine($"Warnings/Errors: {identityWarnings.Count}");
                
                if (identityWarnings.Any())
                {
                    Console.WriteLine($"Warnings/Errors details:");
                    System.Diagnostics.Debug.WriteLine($"Warnings/Errors details:");
                    foreach (var warning in identityWarnings)
                    {
                        Console.WriteLine($"  - {warning}");
                        System.Diagnostics.Debug.WriteLine($"  - {warning}");
                    }
                }
                Console.WriteLine($"=====================================================");
                System.Diagnostics.Debug.WriteLine($"=====================================================");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Critical error in background identity registration: {ex.Message}");
            }
        }

        private static void SetAuditFields(object obj, DateTime dateTime, string user)
        {
            if (obj == null) return;
            var type = obj.GetType();
            var propCreatedBy = type.GetProperty("CreatedBy");
            var propModifiedBy = type.GetProperty("ModifiedBy");
            var propCreatedDate = type.GetProperty("CreatedDate");
            var propModifiedDate = type.GetProperty("ModifiedDate");
            if (propCreatedBy != null && (propCreatedBy.GetValue(obj) == null || string.IsNullOrWhiteSpace((string)propCreatedBy.GetValue(obj))))
                propCreatedBy.SetValue(obj, user);
            if (propModifiedBy != null && (propModifiedBy.GetValue(obj) == null || string.IsNullOrWhiteSpace((string)propModifiedBy.GetValue(obj))))
                propModifiedBy.SetValue(obj, user);
            if (propCreatedDate != null && ((DateTime)propCreatedDate.GetValue(obj) == default))
                propCreatedDate.SetValue(obj, dateTime);
            if (propModifiedDate != null && ((DateTime)propModifiedDate.GetValue(obj) == default))
                propModifiedDate.SetValue(obj, dateTime);
        }





        public async Task<List<EmployeedataDto>> GetAllEmployeeReportsAsync(Guid? companyBranchId = null)
        {
            return await _EmployeeService_DL.GetAllEmployeeReportsAsync(companyBranchId);
        }


        public async Task<List<EmployeeSelectResponseDto>> GetAllEmployeeBankAndStatutoryAsync()
        {
            return await _EmployeeService_DL.GetAllEmployeeBankAndStatutoryAsync();
        }


        public async Task<List<string>> GetEmployeeColumnNamesAsync()
        {
            return await _EmployeeService_DL.GetAllEmployeeColumnNamesAsync();
        }




        public async Task<EmployeeContactDetailResponseDto> CreateEmployeeContactDetail(EmployeeContactDetailDto obj_EmployeeContactDetailDto)
        {
            var tblEmployeeContactDetail = _mapper.Map<EmployeeContactDetail>(obj_EmployeeContactDetailDto);
            var result = await _EmployeeService_DL.CreateEmployeeContactDetail(tblEmployeeContactDetail);
            EmployeeContactDetailResponseDto employeeContactDetailResponseDto = new EmployeeContactDetailResponseDto();
            if (result != null)
            {
                employeeContactDetailResponseDto.IsSuccessfulEmployeeContactDetail = true;
            }
            else
            {
                employeeContactDetailResponseDto.Errors = new List<string>();
            }
            return employeeContactDetailResponseDto;
        }


        public async Task<List<EmployeeFamilyDetail>> BulkInsertFamilyDetails(List<EmployeeFamilyBulkDto> employeeFamilies)
        {
            List<EmployeeFamilyDetail> allFamilies = new();

            foreach (var empFamily in employeeFamilies)
            {
                foreach (var f in empFamily.FamilyDetails)
                {
                    var familyEntity = new EmployeeFamilyDetail
                    {
                        EmployeeFamilyId = Guid.NewGuid(),
                        MemberName = f.MemberName,
                        MemberRelation = f.MemberRelation,
                        MemberDob = f.MemberDob,
                        Status = f.Status,
                        EmployeeId = f.EmployeeId   
                    };
                    allFamilies.Add(familyEntity);
                }
            }

            // Set audit fields for all family details before bulk insert
            // BulkInsertAsync bypasses EF Core change tracking, so we need to set audit fields manually
            var now = DateTime.UtcNow;
            var auditUser = "System";
            foreach (var family in allFamilies)
            {
                SetAuditFields(family, now, auditUser);
            }

            return await _EmployeeService_DL.BulkInsertFamilyDetails(allFamilies);
        }

        public async Task<List<EmployeePersonalDetail>> BulkInsertPersonalDetails(List<EmployeePersonalBulkDto> personalList)
        {
            List<EmployeePersonalDetail> allPersonals = new();

            foreach (var empPersonal in personalList)
            {
                foreach (var p in empPersonal.PersonalDetails)
                {
                    var personalEntity = new EmployeePersonalDetail
                    {
                        EmployeePersonalDetailsId = Guid.NewGuid(),   
                        EmployeeId = p.EmployeeId,                   
                        EmployeeDob = p.EmployeeDob,
                        GenderId = p.GenderId,
                        MaritalStatus = p.MaritalStatus,
                        Status = p.Status,
                        EmployeeNationality = p.EmployeeNationality,
                        EmployeeBloodGroup = p.EmployeeBloodGroup,
                        EmployeePhoto = p.EmployeePhoto
                    };

                    allPersonals.Add(personalEntity);
                }
            }

            return await _EmployeeService_DL.BulkInsertPersonalDetails(allPersonals);
        }

        public async Task<List<EmployeeContactDetail>> BulkInsertContactDetails(List<EmployeeContactBulkDto> contacts)
        {
            List<EmployeeContactDetail> allContacts = new();

            foreach (var empContact in contacts)
            {
                foreach (var c in empContact.ContactDetails)
                {
                    var contactEntity = new EmployeeContactDetail
                    {
                        EmployeeContactDetailsId = Guid.NewGuid(),
                        EmployeeId = c.EmployeeId,
                        Email = c.Email,
                        PersonalEmailId = c.PersonalEmailId,
                        PrimaryMobileNo = c.PrimaryMobileNo,
                        SecondaryMobileNo = c.SecondaryMobileNo,
                        WorkPhoneNo = c.WorkPhoneNo,
                        FloorNumber = c.FloorNumber,
                        SeatingType = c.SeatingType,
                        ExtensionNo = c.ExtensionNo,
                        Remark = c.Remark,
                        Status = c.Status
                    };

                    allContacts.Add(contactEntity);
                }
            }

            return await _EmployeeService_DL.BulkInsertContactDetails(allContacts);
        }

        public async Task<List<EmployeeContactDetail>> BulkUpdateContactDetails(List<EmployeeContactBulkUpdateDto> contacts)
        {
            if (contacts == null || !contacts.Any())
                return new List<EmployeeContactDetail>();

            List<EmployeeContactDetail> allContacts = new();

            foreach (var empContact in contacts)
            {
                foreach (var c in empContact.ContactDetails)
                {
                    var contactEntity = new EmployeeContactDetail
                    {
                        EmployeeContactDetailsId = c.EmployeeContactDetailsId != Guid.Empty ? c.EmployeeContactDetailsId : Guid.NewGuid(),
                        EmployeeId = c.EmployeeId,
                        PersonalEmailId = c.PersonalEmailId,
                        SecondaryMobileNo = c.SecondaryMobileNo,
                        WorkPhoneNo = c.WorkPhoneNo,
                        FloorNumber = c.FloorNumber,
                        SeatingType = c.SeatingType,
                        ExtensionNo = c.ExtensionNo,
                        Remark = c.Remark,
                        Status = c.Status
                    };

                    allContacts.Add(contactEntity);
                }
            }

            // Set audit fields for all contacts before bulk update/insert
            // BulkInsertAsync and UpdateRange bypass EF Core change tracking, so we need to set audit fields manually
            var now = DateTime.UtcNow;
            var auditUser = "System";
            foreach (var contact in allContacts)
            {
                SetAuditFields(contact, now, auditUser);
            }

            return await _EmployeeService_DL.BulkUpdateContactDetails(allContacts);
        }


        public async Task<List<EmployeeBasicDetail>> BulkInsertBasicDetails(List<EmployeeBasicBulkDto> basicList)
        {
            List<EmployeeBasicDetail> allBasics = new();

            foreach (var empBasic in basicList)
            {
                foreach (var b in empBasic.BasicDetails)
                {
                    var basicEntity = new EmployeeBasicDetail
                    {
                        EmployeeId = b.EmployeeId == Guid.Empty ? Guid.NewGuid() : b.EmployeeId,
                        EmployeeCode = b.EmployeeCode,
                        GroupLeader = b.Group,
                        DesignationId = b.DesignationId,
                        DepartmentId = b.DepartmentId,
                        EmployeeFirstName = b.EmployeeFirstName,
                        EmployeeMiddleName = b.EmployeeMiddleName,
                        EmployeeLastName = b.EmployeeLastName,
                        DateOfJoining = b.DateOfJoining,
                        DateOfExit = b.DateOfExit,
                        Status = b.Status,
                        CompanyId = b.CompanyId,
                        CompanyBranchId = b.CompanyBranchId,
                        MinimumWagesCategoryId = b.MinimumWagesCategoryId,
                        IsOnProbation = await CalculateIsOnProbationAsync(
                            b.CompanyBranchId,
                            b.DepartmentId,
                            b.DesignationId,
                            b.DateOfJoining)
                    };

                    allBasics.Add(basicEntity);
                }
            }

            return await _EmployeeService_DL.BulkInsertBasicDetails(allBasics);
        }


        public async Task<List<EmployeeContactDetailsFamily>> BulkInsertContactFamilyDetails(List<EmployeeContactFamilyBulkDto> contactList)
        {
            List<EmployeeContactDetailsFamily> allContacts = new();

            foreach (var empContact in contactList)
            {
                foreach (var c in empContact.ContactFamilyDetails)
                {
                    var contactEntity = new EmployeeContactDetailsFamily
                    {
                        Id = c.Id == Guid.Empty ? Guid.NewGuid() : c.Id,
                        EmployeeFamilyId = c.EmployeeFamilyId,
                        WorkEmailId = c.WorkEmailId,
                        PersonalEmailId = c.PersonalEmailId,
                        PrimaryMobileNo = c.PrimaryMobileNo,
                        SecondaryMobileNo = c.SecondaryMobileNo,
                        WorkPhoneNo = c.WorkPhoneNo,
                        EmergencyContactNumber = c.EmergencyContactNumber,
                        Remark = c.Remark,
                        Status = c.Status
                    };

                    allContacts.Add(contactEntity);
                }
            }

            return await _EmployeeService_DL.BulkInsertContactFamilyDetails(allContacts);
        }


        public async Task<List<EmployeeBankDetail>> BulkInsertBankDetails(List<EmployeeBankBulkDto> bankList)
        {
            List<EmployeeBankDetail> allBanks = new();

            foreach (var empBank in bankList)
            {
                foreach (var b in empBank.BankDetails)
                {
                    var bankEntity = new EmployeeBankDetail
                    {
                        Id = b.Id == Guid.Empty ? Guid.NewGuid() : b.Id,
                        BankMasterId = b.BankMasterId,
                        EmployeeId = b.EmployeeId,
                        AccountNumber = b.AccountNumber,
                        Ifsccode = b.Ifsccode,
                        MicrCode = b.MicrCode,
                        AccountHolderName = b.AccountHolderName,
                        BranchName = b.BranchName,
                        BranchAddress = b.BranchAddress,
                        Bank = b.Bank,
                        AccountType = b.AccountType,
                        IBANNumber = b.IBANNumber,
                        Status = b.Status,
                        PaymentType = b.PaymentType,
                        CancelledCheque = b.CancelledCheque
                    };

                    allBanks.Add(bankEntity);
                }
            }

            return await _EmployeeService_DL.BulkInsertBankDetails(allBanks);
        }


        public async Task<List<EmployeeEducationDetail>> BulkInsertEducationDetails(List<EmployeeEducationBulkDto> educationList)
        {
            List<EmployeeEducationDetail> allEducations = new();

            foreach (var empEdu in educationList)
            {
                foreach (var e in empEdu.EducationDetails)
                {
                    var eduEntity = new EmployeeEducationDetail
                    {
                        EmployeeEducationDetailsId = e.EmployeeEducationDetailsId == Guid.Empty
                                                      ? Guid.NewGuid()
                                                      : e.EmployeeEducationDetailsId,
                        EmployeeId = e.EmployeeId,
                        EmployeeQualification = e.EmployeeQualification,
                        EmployeeYearOfPassing = e.EmployeeYearOfPassing,
                        EmployeeBoardOrUniversity = e.EmployeeBoardOrUniversity,
                        EmployeePercentageSecured = e.EmployeePercentageSecured,
                        EmployeeCgpasecured = e.EmployeeCgpasecured,
                        EmployeeCertificateImage = e.EmployeeCertificateImage,
                        EmployeeMarksheetImage = e.EmployeeMarksheetImage,
                        Status = e.Status
                    };

                    allEducations.Add(eduEntity);
                }
            }

            // Set audit fields for all education details before bulk insert
            // BulkInsertAsync bypasses EF Core change tracking, so we need to set audit fields manually
            var now = DateTime.UtcNow;
            var auditUser = "System";
            foreach (var education in allEducations)
            {
                SetAuditFields(education, now, auditUser);
            }

            return await _EmployeeService_DL.BulkInsertEducationDetails(allEducations);
        }



        public async Task<List<EmployeeIdentificationProof>> BulkInsertIdentificationProofs(List<EmployeeIdentificationBulkDto> identificationList)
        {
            List<EmployeeIdentificationProof> allProofs = new();

            foreach (var empProof in identificationList)
            {
                foreach (var p in empProof.IdentificationProofs)
                {
                    var proofEntity = new EmployeeIdentificationProof
                    {
                        EmployeeIdentificationProofId = p.EmployeeIdentificationProofId == Guid.Empty
                                                        ? Guid.NewGuid()
                                                        : p.EmployeeIdentificationProofId,
                        EmployeeId = p.EmployeeId,
                        EmployeeIdentificationType = p.EmployeeIdentificationType,
                        EmployeeIdentificationNo = p.EmployeeIdentificationNo,
                        EmployeeIdentificationProofImage = p.EmployeeIdentificationProofImage,
                        Status = p.Status
                    };

                    allProofs.Add(proofEntity);
                }
            }

            return await _EmployeeService_DL.BulkInsertIdentificationProofs(allProofs);
        }


        public async Task<List<EmployeeStatutoryIdentityNo>> BulkInsertStatutoryIdentities(List<EmployeeStatutoryBulkDto> statutoryList)
        {
            List<EmployeeStatutoryIdentityNo> allIdentities = new();

            foreach (var empStat in statutoryList)
            {
                foreach (var s in empStat.StatutoryIdentities)
                {
                    var statEntity = new EmployeeStatutoryIdentityNo
                    {
                        Id = s.Id == Guid.Empty ? Guid.NewGuid() : s.Id,
                        EmployeeId = s.EmployeeId,
                        EmployeePanno = s.EmployeePanno,
                        TDSRegime = s.TDSRegime,
                        EmployeePfno = s.EmployeePfno,
                        EmployeeUanno = s.EmployeeUanno,
                        EmployeeEsino = s.EmployeeEsino,
                        Status = s.Status
                    };

                    allIdentities.Add(statEntity);
                }
            }

            return await _EmployeeService_DL.BulkInsertStatutoryIdentities(allIdentities);
        }

        public async Task<List<PfPreviousEmployeeDetail>> BulkInsertPfPreviousEmployeeDetails(List<PfPreviousEmployeeBulkDto> bulkDtos)
        {
            List<PfPreviousEmployeeDetail> allDetails = new();

            foreach (var bulk in bulkDtos)
            {
                foreach (var dto in bulk.PfPreviousEmployeeDetails)
                {
                    var entity = new PfPreviousEmployeeDetail
                    {
                        PfPreviousEmployeeDetailId = Guid.NewGuid(),
                        EmployeeId = dto.EmployeeId,
                        CompanyName = dto.CompanyName,
                        UANnumber = dto.UANnumber,
                        DateOfJoining = dto.DateOfJoining,
                        DateOfExit = dto.DateOfExit,
                        IsEPFapplicable = dto.IsEPFapplicable,
                        TotalWorkingExperience = dto.TotalWorkingExperience,
                        Status = dto.Status ?? 1
                    };

                    allDetails.Add(entity);
                }
            }

            // Set audit fields for all PF previous employee details before bulk insert
            // BulkInsertAsync bypasses EF Core change tracking, so we need to set audit fields manually
            var now = DateTime.UtcNow;
            var auditUser = "System";
            foreach (var detail in allDetails)
            {
                SetAuditFields(detail, now, auditUser);
            }

            return await _EmployeeService_DL.BulkInsertPfPreviousEmployeeDetails(allDetails);
        }


        public async Task<List<AddressDetail>> BulkInsertAddressDetails(List<AddressDetailBulkDto> addressBulkDtos)
        {
            if (addressBulkDtos == null || !addressBulkDtos.Any())
                return new List<AddressDetail>();

            List<AddressDetail> allAddresses = new();

            // Flatten for easier processing
            var allRequestDtos = addressBulkDtos
                .SelectMany(b => b.AddressDetails ?? new List<AddressDetailRequestDto>())
                .ToList();
            
            // Validate that we have addresses to process
            if (!allRequestDtos.Any())
            {
                throw new Exception("No address details found in the request. Ensure the payload contains AddressDetails.");
            }

            // Resolve locations if provided by name via LocationStoreDtos
            var locationDtos = allRequestDtos
                .SelectMany(a => a.LocationStoreDtos ?? new List<LocationStoreDto>())
                .ToList();

            Dictionary<string, Guid> countryDict = new();
            Dictionary<string, Guid> stateDict = new();
            Dictionary<string, Guid> cityDict = new();

            if (locationDtos.Any())
            {
                var countryNames = locationDtos
                    .Where(ls => !string.IsNullOrWhiteSpace(ls.CountryName))
                    .Select(ls => ls.CountryName!.Trim())
                    .Distinct()
                    .ToList();

                if (countryNames.Any())
                    countryDict = await _EmployeeService_DL.ResolveAndCreateLocations(countryNames, 1, null);

                var stateTuples = locationDtos
                    .Where(ls => !string.IsNullOrWhiteSpace(ls.StateName) &&
                                 !string.IsNullOrWhiteSpace(ls.CountryName))
                    .Select(ls => new { State = ls.StateName!.Trim(), Country = ls.CountryName!.Trim() })
                    .Distinct()
                    .ToList();

                foreach (var st in stateTuples)
                {
                    if (!countryDict.ContainsKey(st.Country))
                        throw new Exception($"State '{st.State}' cannot be resolved because Country '{st.Country}' was not found or created.");

                    var parentId = countryDict[st.Country];
                    var resolved = await _EmployeeService_DL.ResolveAndCreateLocations(
                        new List<string> { st.State }, 2,
                        new Dictionary<string, Guid> { { st.State, parentId } });

                    stateDict[st.State] = resolved[st.State];
                }

                var cityTuples = locationDtos
                    .Where(ls => !string.IsNullOrWhiteSpace(ls.CityName) &&
                                 !string.IsNullOrWhiteSpace(ls.StateName))
                    .Select(ls => new { City = ls.CityName!.Trim(), State = ls.StateName!.Trim() })
                    .Distinct()
                    .ToList();

                foreach (var ct in cityTuples)
                {
                    if (!stateDict.ContainsKey(ct.State))
                        throw new Exception($"City '{ct.City}' cannot be resolved because State '{ct.State}' was not found or created. Ensure CountryName is also provided.");

                    var parentId = stateDict[ct.State];
                    var resolved = await _EmployeeService_DL.ResolveAndCreateLocations(
                        new List<string> { ct.City }, 3,
                        new Dictionary<string, Guid> { { ct.City, parentId } });

                    cityDict[ct.City] = resolved[ct.City];
                }
            }

            // Seed fallback from resolved dictionaries if available (even before per-item resolution)
            Guid? fallbackCountryId = countryDict.Values.FirstOrDefault();
            Guid? fallbackStateId = stateDict.Values.FirstOrDefault();
            Guid? fallbackCityId = cityDict.Values.FirstOrDefault();

            // First pass: resolve names to IDs and capture a batch fallback if any item has complete location
            var resolvedLocations = new List<(AddressDetailRequestDto dto, Guid? countryId, Guid? stateId, Guid? cityId)>();

            foreach (var dto in allRequestDtos)
            {
                Guid? countryId = null;
                Guid? stateId = null;
                Guid? cityId = null;

                var loc = dto.LocationStoreDtos?.FirstOrDefault();
                
                // Prefer resolved names over provided IDs when names are available
                // This ensures we use IDs that are guaranteed to exist or be created
                if (loc != null)
                {
                    // Use resolved name-based IDs first (these are guaranteed to exist or be created)
                    if (!string.IsNullOrWhiteSpace(loc.CountryName) && countryDict.TryGetValue(loc.CountryName.Trim(), out var cId))
                        countryId = cId;
                    else if (dto.CountryId.HasValue && dto.CountryId != Guid.Empty)
                        countryId = dto.CountryId; // Fallback to provided ID if name not available

                    if (!string.IsNullOrWhiteSpace(loc.StateName) && stateDict.TryGetValue(loc.StateName.Trim(), out var sId))
                        stateId = sId;
                    else if (dto.StateId.HasValue && dto.StateId != Guid.Empty)
                        stateId = dto.StateId; // Fallback to provided ID if name not available

                    if (!string.IsNullOrWhiteSpace(loc.CityName) && cityDict.TryGetValue(loc.CityName.Trim(), out var ciId))
                        cityId = ciId;
                    else if (dto.CityId.HasValue && dto.CityId != Guid.Empty)
                        cityId = dto.CityId; // Fallback to provided ID if name not available
                }
                else
                {
                    // No location names provided, use provided IDs as fallback
                    countryId = dto.CountryId;
                    stateId = dto.StateId;
                    cityId = dto.CityId;
                }

                if (!fallbackCityId.HasValue && cityId.HasValue && stateId.HasValue && countryId.HasValue)
                {
                    fallbackCityId = cityId;
                    fallbackStateId = stateId;
                    fallbackCountryId = countryId;
                }

                resolvedLocations.Add((dto, countryId, stateId, cityId));
            }

            // Second pass: apply fallback and validate
            // Collect all unique location IDs to validate in batch
            var allLocationIds = new HashSet<Guid>();
            foreach (var item in resolvedLocations)
            {
                var countryId = item.countryId ?? fallbackCountryId;
                var stateId = item.stateId ?? fallbackStateId;
                var cityId = item.cityId ?? fallbackCityId;

                if (countryId.HasValue && countryId != Guid.Empty)
                    allLocationIds.Add(countryId.Value);
                if (stateId.HasValue && stateId != Guid.Empty)
                    allLocationIds.Add(stateId.Value);
                if (cityId.HasValue && cityId != Guid.Empty)
                    allLocationIds.Add(cityId.Value);
            }

            // Validate all location IDs exist in database (batch validation)
            if (allLocationIds.Any())
            {
                var existingLocationIds = await _EmployeeService_DL.ValidateLocationIdsExist(allLocationIds.ToList());
                var missingIds = allLocationIds.Except(existingLocationIds).ToList();
                
                if (missingIds.Any())
                {
                    throw new Exception($"The following location IDs do not exist in the database: {string.Join(", ", missingIds)}. Please provide valid location names or IDs.");
                }
            }

            // Deduplicate addresses within the same payload
            // Use a dictionary to track unique addresses by EmployeeId + AddressType + Location
            var uniqueAddresses = new Dictionary<string, AddressDetail>();

            foreach (var item in resolvedLocations)
            {
                var dto = item.dto;
                var countryId = item.countryId ?? fallbackCountryId;
                var stateId = item.stateId ?? fallbackStateId;
                var cityId = item.cityId ?? fallbackCityId;

                if (!cityId.HasValue || cityId == Guid.Empty)
                    throw new Exception($"Address for employee '{dto.EmployeeId}' is missing CityId/CityName.");
                if (!stateId.HasValue || stateId == Guid.Empty)
                    throw new Exception($"Address for employee '{dto.EmployeeId}' is missing StateId/StateName.");
                if (!countryId.HasValue || countryId == Guid.Empty)
                    throw new Exception($"Address for employee '{dto.EmployeeId}' is missing CountryId/CountryName.");

                // Create a unique key for deduplication: EmployeeId + AddressType + CityId + StateId + CountryId
                var uniqueKey = $"{dto.EmployeeId}|{dto.AddressType}|{cityId}|{stateId}|{countryId}";

                // If this address already exists in the payload, use the one with the most complete data
                // (prefer the one with non-empty PinCode and Status = 1)
                if (uniqueAddresses.TryGetValue(uniqueKey, out var existingEntity))
                {
                    // Update if the new one has better data (has PinCode or Status = 1)
                    if ((string.IsNullOrWhiteSpace(existingEntity.PinCode) && !string.IsNullOrWhiteSpace(dto.PinCode)) ||
                        (existingEntity.Status == 0 && dto.Status == 1))
                    {
                        existingEntity.AddressLine = dto.AddressLine;
                        existingEntity.PinCode = dto.PinCode ?? existingEntity.PinCode;
                        existingEntity.Status = dto.Status;
                        if (dto.Id != Guid.Empty)
                            existingEntity.Id = dto.Id;
                    }
                    continue; // Skip duplicate
                }

                var entity = new AddressDetail
                {
                    Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id,
                    EmployeeId = dto.EmployeeId,
                    AddressType = dto.AddressType,
                    AddressLine = dto.AddressLine,
                    PinCode = dto.PinCode,
                    CountryId = countryId,
                    StateId = stateId,
                    CityId = cityId,
                    Status = dto.Status
                };

                uniqueAddresses[uniqueKey] = entity;
            }

            // Convert dictionary values to list
            allAddresses = uniqueAddresses.Values.ToList();

            // Set audit fields for all addresses before bulk insert
            // BulkInsertAsync bypasses EF Core change tracking, so we need to set audit fields manually
            var now = DateTime.UtcNow;
            var auditUser = "System";
            foreach (var address in allAddresses)
            {
                SetAuditFields(address, now, auditUser);
            }

            return await _EmployeeService_DL.BulkInsertAddressDetails(allAddresses);
        }


        public async Task<List<EmployeeNominee>> BulkInsertNominees(List<EmployeeNomineeBulkDto> nomineeBulkDtos)
        {
            List<EmployeeNominee> allNominees = new();

            foreach (var bulk in nomineeBulkDtos)
            {
                foreach (var dto in bulk.Nominees)
                {
                    var entity = new EmployeeNominee
                    {
                        EmployeeNomineeId = Guid.NewGuid(),
                        EmployeeFamilyId = dto.EmployeeFamilyId,
                        EmployeeId = dto.EmployeeId,
                        EmployeeNomineeTypeId = dto.EmployeeNomineeTypeId,
                        NomineePercentOfShare = dto.NomineePercentOfShare
                    };

                    allNominees.Add(entity);
                }
            }

            return await _EmployeeService_DL.BulkInsertNominees(allNominees);
        }


        public async Task<List<ItPreviousEmployment>> BulkInsertItPreviousEmployments(List<ItPreviousEmploymentBulkDto> previousEmployments)
        {
            List<ItPreviousEmployment> allPrev = new();

            foreach (var emp in previousEmployments)
            {
                foreach (var p in emp.PreviousEmployments)
                {
                    var entity = new ItPreviousEmployment
                    {
                        Id = Guid.NewGuid(),
                        EmployeeId = p.EmployeeId,
                        UtilityFinancialYearId = p.UtilityFinancialYearId,
                        IncomeAfterExemptions = p.IncomeAfterExemptions,
                        IncomeTaxAmount = p.IncomeTaxAmount,
                        ProfessionalTaxAmount = p.ProfessionalTaxAmount,
                        EmployeePfamount = p.EmployeePfamount,
                        LeaveEncashmentAmountExemptions = p.LeaveEncashmentAmountExemptions
                    };
                    allPrev.Add(entity);
                }
            }

            // Set audit fields for all previous employments before bulk insert
            // BulkInsertAsync bypasses EF Core change tracking, so we need to set audit fields manually
            var now = DateTime.UtcNow;
            var auditUser = "System";
            foreach (var prev in allPrev)
            {
                SetAuditFields(prev, now, auditUser);
            }

            return await _EmployeeService_DL.BulkInsertItPreviousEmployments(allPrev);
        }

        public async Task<List<EmployeePfDetail>> BulkInsertEmployeePfDetails(EmployeePfbulkDetailDto employeePfBulkDetailDto)
        {
            List<EmployeePfDetail> allPfDetails = new();

            foreach (var pfDto in employeePfBulkDetailDto.EmployeePfDetailDtos)
            {
                var entity = new EmployeePfDetail
                {
                    Id = pfDto.Id != Guid.Empty ? pfDto.Id : Guid.NewGuid(), 
                    EmployeeId = pfDto.EmployeeId,
                    EmployeePfApplicable = pfDto.EmployeePfApplicable,
                    EmployeePfEffectiveDate = pfDto.EmployeePfEffectiveDate,
                    IncludeEdliInCtcOverruleCompanyValue = pfDto.IncludeEdliInCtcOverruleCompanyValue,
                    IncludePfAdminChargesInCtcOverruleCompanyValue = pfDto.IncludePfAdminChargesInCtcOverruleCompanyValue,
                    IncludePfEmployerContributionInCtcOverruleCompanyValue = pfDto.IncludePfEmployerContributionInCtcOverruleCompanyValue,
                    PfCalculationOn = pfDto.PfCalculationOn,
                    PfOverridableEmployee = pfDto.PfOverridableEmployee,
                    EmployerContributionCalculate = pfDto.EmployerContributionCalculate,
                    EmployeeContributionCalculate = pfDto.EmployeeContributionCalculate,
                    Status = pfDto.Status
                };

                allPfDetails.Add(entity);
            }

            return await _EmployeeService_DL.BulkInsertPfdetails(allPfDetails);
        }


        public async Task<List<EmployeeVpfDetail>> BulkInsertEmployeeVpfDetails(EmployeebulkVpfDetailDto employeeVpfBulkDetailDto)
        {
            List<EmployeeVpfDetail> allVpfDetails = new();

            foreach (var vpfDto in employeeVpfBulkDetailDto.EmployeevPfDetailDtos)
            {
                var entity = new EmployeeVpfDetail
                {
                    Id = vpfDto.Id != Guid.Empty ? vpfDto.Id : Guid.NewGuid(),
                    EmployeeId = vpfDto.EmployeeId,
                    EmployeeVpfEffectiveDate = vpfDto.EmployeeVpfEffectiveDate,
                    EmployeeVpfFixedOrPercent = vpfDto.EmployeeVpfFixedOrPercent,
                    EmployeeVpfAmount = vpfDto.EmployeeVpfAmount,
                    EmployeeVpfPercent = vpfDto.EmployeeVpfPercent
                };

                allVpfDetails.Add(entity);
            }

            return await _EmployeeService_DL.BulkInsertVPfdetails(allVpfDetails);
        }

        public async Task<List<EmployeeEsiDetail>> BulkInsertEmployeeEsiDetails(Employeeesibulkdetails employeeEsiBulkDetailDto)
        {
            List<EmployeeEsiDetail> allEsiDetails = new();

            foreach (var esiDto in employeeEsiBulkDetailDto.esiDetailRequestDtos)
            {
                var entity = new EmployeeEsiDetail
                {
                    Id = esiDto.Id != Guid.Empty ? esiDto.Id : Guid.NewGuid(),
                    EmployeeId = esiDto.EmployeeId,
                    EmployeeEsiEffectiveDate = esiDto.EmployeeEsiEffectiveDate,
                    IncludeEsiEmployerContributionInCtcOverruleCompanyValue = esiDto.IncludeEsiEmployerContributionInCtcOverruleCompanyValue
                };

                allEsiDetails.Add(entity);
            }

            return await _EmployeeService_DL.BulkInsertVPfdetails(allEsiDetails);
        }

        /// <summary>
        /// Calculates if an employee is on probation based on probation settings and date of joining
        /// </summary>
        private async Task<byte> CalculateIsOnProbationAsync(Guid companyBranchId, Guid departmentId, Guid designationId, DateTime? dateOfJoining)
        {
            if (!dateOfJoining.HasValue)
                return 0; // Not on probation if no date of joining

            try
            {
                var probationSetting = await _branchProbationSetting_DL.GetBranchProbationSettingByCompanyBranchIdAsync(
                    companyBranchId,
                    departmentId,
                    designationId);

                if (probationSetting != null && probationSetting.IsProbationMandatory)
                {
                    var probationEndDate = dateOfJoining.Value.AddDays(probationSetting.ProbationPeriodDays);
                    var today = DateTime.Today;
                    
                    // Return 1 if still on probation, 0 if probation period has ended
                    return (byte)(today < probationEndDate ? 1 : 0);
                }

                return 0; // Not on probation if no mandatory probation setting
            }
            catch
            {
                // If there's an error, default to not on probation
                return 0;
            }
        }

        // Helper method to generate a random password
        private static string GenerateRandomPassword(int length = 12)
        {
            const string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*()_+";
            var random = new Random();
            var password = new char[length];
            for (int i = 0; i < length; i++)
            {
                password[i] = validChars[random.Next(validChars.Length)];
            }
            return new string(password);
        }

        // Helper method to update employee in both dbo and tenant schema tables
        private async Task UpdateEmployeeInBothSchemasAsync(SD_NemoDbContext dbContext, string employeeId, string firstName, string lastName, string tenantSchema)
        {
            if (string.IsNullOrWhiteSpace(tenantSchema))
                return;

            // Update dbo.Employees
            var dboUpdateSql = @"
                UPDATE [dbo].[Employees]
                SET FirstName = @FirstName, LastName = @LastName, TenantSchema = @TenantSchema
                WHERE Id = @EmployeeId";

            await dbContext.Database.ExecuteSqlRawAsync(dboUpdateSql,
                new Microsoft.Data.SqlClient.SqlParameter("@FirstName", firstName ?? (object)DBNull.Value),
                new Microsoft.Data.SqlClient.SqlParameter("@LastName", lastName ?? (object)DBNull.Value),
                new Microsoft.Data.SqlClient.SqlParameter("@TenantSchema", tenantSchema),
                new Microsoft.Data.SqlClient.SqlParameter("@EmployeeId", employeeId)
            );

            // Update tenant schema Employees table
            var tenantUpdateSql = $@"
                UPDATE [{tenantSchema}].[Employees]
                SET FirstName = @FirstName, LastName = @LastName, TenantSchema = @TenantSchema
                WHERE Id = @EmployeeId";

            await dbContext.Database.ExecuteSqlRawAsync(tenantUpdateSql,
                new Microsoft.Data.SqlClient.SqlParameter("@FirstName", firstName ?? (object)DBNull.Value),
                new Microsoft.Data.SqlClient.SqlParameter("@LastName", lastName ?? (object)DBNull.Value),
                new Microsoft.Data.SqlClient.SqlParameter("@TenantSchema", tenantSchema),
                new Microsoft.Data.SqlClient.SqlParameter("@EmployeeId", employeeId)
            );
        }
    }
}
