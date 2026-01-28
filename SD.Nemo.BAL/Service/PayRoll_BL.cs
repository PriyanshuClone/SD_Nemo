using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class PayRoll_BL : IPayRoll_BL
    {

        private readonly IPayRoll_DL _PayRoll_DL;
        private readonly IMapper _mapper;
        private readonly ILogger<PayRoll_BL> _logger;
        private readonly IEmployeeService_DL _employeeService_DL;
        private readonly SD_NemoDbContext _SD_NemoDbContext;


        public PayRoll_BL(IPayRoll_DL PayRoll_DL, IMapper mapper, ILogger<PayRoll_BL> logger, IEmployeeService_DL employeeService_DL, SD_NemoDbContext dbContext)
        {
            _PayRoll_DL = PayRoll_DL;
            _mapper = mapper;
            _logger = logger;
            _employeeService_DL = employeeService_DL;
            _SD_NemoDbContext = dbContext;
        }

        public async Task<PayHeadResponseDto> CreatePayHead(PayHeadDto obj_payHeadDto)
        {
            _logger.LogInformation("Entering CreatePayHead in Business Layer with data: {@PayHeadDto}", obj_payHeadDto);
            var payHead = _mapper.Map<PayHead>(obj_payHeadDto);
            _logger.LogInformation("Entering  _PayRoll_DL.CreatePayHead:{payHead}",payHead);
            var result = await _PayRoll_DL.CreatePayHead(payHead);
            PayHeadResponseDto payHeadResponse = new PayHeadResponseDto();
            if (result != null)
            {
                _logger.LogInformation("PayHead creation successful in Data Layer for: {@PayHead}", result);
                payHeadResponse.IsSuccessfulPayHead = true;
            }
            else
            {
                _logger.LogError("PayHead creation failed. Result is null for: {@PayHead}", payHead);
                payHeadResponse.Errors = new List<string>();
            }
            _logger.LogInformation("Successfully CreatePayHead in Business Layer for: {@PayHeadDto}", obj_payHeadDto);
            _logger.LogInformation("Exiting CreatePayHead in Business Layer with processed data: {@PayHeadDto}", obj_payHeadDto);
           _logger.LogError("An exception occurred in CreatePayHead for: {@PayHeadDto}", obj_payHeadDto);
            return payHeadResponse;
            

        }

        public List<PayHeadDto> PayHeadList()
        {
            _logger.LogInformation("PayHeadList in BAl start here..");
            List<PayHead> PayHeadfromdb = _PayRoll_DL.PayHeadList();
            List<PayHeadDto> payHeadDtos = _mapper.Map<List<PayHeadDto>>(PayHeadfromdb);
            _logger.LogInformation("PayHeadList in BAl end here. with Response{payHeadDtos}.", payHeadDtos);

            return payHeadDtos;
        }

        public async Task<PayHeadDto> PayHeadById(Guid guidPayHeadId)
        {
            _logger.LogInformation("PayHeadById in BAl start here. with with Request{guidPayHeadId}.", guidPayHeadId);

            var payheadrequest = await _PayRoll_DL.PayHeadById(guidPayHeadId);
            PayHeadDto payHeadDto = _mapper.Map<PayHeadDto>(payheadrequest);

            _logger.LogInformation("PayHeadById in BAl end here. with Response{payHeadDtos}.", payHeadDto);

            return payHeadDto;
        }

        public async Task<PayHeadResponseDto> PayHeadUpdate(PayHeadDto payHeadDto)
        {
            _logger.LogInformation("PayHeadUpdate in BAl start here. with with Request{payHeadDto}.", payHeadDto);

            // Load the existing PayHead entity with tracking
            var existingPayHead = await _SD_NemoDbContext.PayHeads
                .FirstOrDefaultAsync(p => p.PayHeadId == payHeadDto.PayHeadId);

            if (existingPayHead == null)
            {
                _logger.LogError("PayHead not found with ID: {PayHeadId}", payHeadDto.PayHeadId);
                return new PayHeadResponseDto
                {
                    IsSuccessfulPayHead = false,
                    Errors = new List<string> { "PayHead not found" }
                };
            }

            // Update PayHead properties
            _logger.LogInformation("Updating PayHead: {PayHeadId}", payHeadDto.PayHeadId);
            existingPayHead.PayHeadName = payHeadDto.PayHeadName;
            existingPayHead.PayHeadType = payHeadDto.PayHeadType;
            existingPayHead.Status = payHeadDto.Status;
            existingPayHead.PayHeadDisplayName = payHeadDto.PayHeadDisplayName;
            existingPayHead.IncludeInSalarySlip = payHeadDto.IncludeInSalarySlip;
            existingPayHead.IsIncludeInCTC = payHeadDto.IsIncludeInCTC;
            existingPayHead.PayHeadFrequency = payHeadDto.PayHeadFrequency;
            existingPayHead.PayHeadGroupId = payHeadDto.PayHeadGroupId;

            existingPayHead.SerialNumber = payHeadDto.SerialNumber;
            existingPayHead.EligibilityMaxSalaryLimit = payHeadDto.EligibilityMaxSalaryLimit;
            existingPayHead.EligibilityMinSalaryLimit = payHeadDto.EligibilityMinSalaryLimit;
            existingPayHead.MinSalaryAmt = payHeadDto.MinSalaryAmt;
            existingPayHead.MaxSalaryAmt = payHeadDto.MaxSalaryAmt;
            existingPayHead.PayHeadMaxAmount = payHeadDto.PayHeadMaxAmount;
            existingPayHead.IsOverrideAtCompanyLevel = payHeadDto.IsOverrideAtCompanyLevel;
            existingPayHead.PayHeadMaxSalaryAmountAsPerCompany = payHeadDto.PayHeadMaxSalaryAmountAsPerCompany;
            existingPayHead.IsOverrideAtEmployeeLevel = payHeadDto.IsOverrideAtEmployeeLevel;
            existingPayHead.PayHeadMaxSalaryAmountEmployee = payHeadDto.PayHeadMaxSalaryAmountEmployee;
            existingPayHead.DisbursementFrequency = payHeadDto.DisbursementFrequency;
            existingPayHead.MonthsToSpread = payHeadDto.MonthsToSpread;
            existingPayHead.StartMonthOfDisbursement = payHeadDto.StartMonthOfDisbursement;
            
            // Mark as modified explicitly
            _SD_NemoDbContext.Entry(existingPayHead).State = EntityState.Modified;
            
            // Handle nested PayHeadDetail updates if provided
            if (payHeadDto.PayHeadDetailDto != null && payHeadDto.PayHeadDetailDto.Any())
            {
                _logger.LogInformation("Managing nested PayHeadDetails for PayHeadId: {PayHeadId}", payHeadDto.PayHeadId);
                
                // Get existing PayHeadDetails from database with their nested collections (with tracking)
                var existingDetails = await _SD_NemoDbContext.PayHeadDetails
                    .Include(d => d.PayHeadCalculations)
                    .Include(d => d.PayHeadSlabs)
                    .Where(d => d.PayHeadId == payHeadDto.PayHeadId)
                    .ToListAsync();
                
                var existingDetailIds = existingDetails.Select(d => d.PayHeadDetailId).ToHashSet();
                var incomingDetailIds = payHeadDto.PayHeadDetailDto
                    .Where(d => d.PayHeadDetailId != Guid.Empty)
                    .Select(d => d.PayHeadDetailId)
                    .ToHashSet();
                
                // Process incoming details (Add or Update)
                foreach (var detailDto in payHeadDto.PayHeadDetailDto)
                {
                    // Ensure the PayHeadId is set correctly
                    detailDto.PayHeadId = payHeadDto.PayHeadId;
                    
                    if (detailDto.PayHeadDetailId != Guid.Empty && existingDetailIds.Contains(detailDto.PayHeadDetailId))
                    {
                        // Update existing PayHeadDetail
                        var existingDetail = existingDetails.First(d => d.PayHeadDetailId == detailDto.PayHeadDetailId);
                        
                        _logger.LogInformation("Updating PayHeadDetail: {PayHeadDetailId} with PayHeadValue: {PayHeadValue}", 
                            detailDto.PayHeadDetailId, detailDto.PayHeadValue);
                        
                        // Update PayHeadDetail properties
                        existingDetail.CalculationType = detailDto.CalculationType;
                        existingDetail.PayHeadValue = detailDto.PayHeadValue;
                        
                        // Handle nested PayHeadCalculations
                        ManagePayHeadCalculations(detailDto, existingDetail);
                        
                        // Handle nested PayHeadSlabs
                        ManagePayHeadSlabs(detailDto, existingDetail);
                    }
                    else
                    {
                        // Create new PayHeadDetail
                        _logger.LogInformation("Creating new PayHeadDetail with PayHeadValue: {PayHeadValue}", detailDto.PayHeadValue);
                        var payHeadDetail = _mapper.Map<PayHeadDetail>(detailDto);
                        await _SD_NemoDbContext.PayHeadDetails.AddAsync(payHeadDetail);
                    }
                }
                
                // Delete PayHeadDetails that are no longer in the payload
                var detailsToDelete = existingDetails
                    .Where(d => !incomingDetailIds.Contains(d.PayHeadDetailId))
                    .ToList();
                    
                foreach (var detailToDelete in detailsToDelete)
                {
                    _logger.LogInformation("Deleting PayHeadDetail: {PayHeadDetailId} as it's no longer in the payload", detailToDelete.PayHeadDetailId);
                    _SD_NemoDbContext.PayHeadDetails.Remove(detailToDelete);
                }
                
                if (detailsToDelete.Any())
                {
                    _logger.LogInformation("Deleted {Count} PayHeadDetail(s) that were removed from the payload", detailsToDelete.Count);
                }
            }
            
            // Save all changes in a single transaction
            try
            {
                // Log all pending changes for debugging
                var changedEntries = _SD_NemoDbContext.ChangeTracker.Entries()
                    .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted)
                    .ToList();
                    
                _logger.LogInformation("Preparing to save {Count} changes", changedEntries.Count);
                foreach (var entry in changedEntries)
                {
                    _logger.LogInformation("Entity: {EntityType}, State: {State}, Key: {Key}", 
                        entry.Entity.GetType().Name, 
                        entry.State,
                        entry.Metadata.FindPrimaryKey()?.Properties.Select(p => entry.Property(p.Name).CurrentValue).FirstOrDefault());
                }
                
                await _SD_NemoDbContext.SaveChangesAsync();
                _logger.LogInformation("Successfully updated PayHead and nested collections for PayHeadId: {PayHeadId}", payHeadDto.PayHeadId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving PayHead updates for PayHeadId: {PayHeadId}", payHeadDto.PayHeadId);
                return new PayHeadResponseDto
                {
                    IsSuccessfulPayHead = false,
                    Errors = new List<string> { ex.Message }
                };
            }
            
            PayHeadResponseDto payHeadResponse = new PayHeadResponseDto
            {
                IsSuccessfulPayHead = true
            };

            _logger.LogInformation("PayHeadUpdate in BAl end here. with with Response{payHeadResponse}.", payHeadResponse);
            return payHeadResponse;
        }

        private void ManagePayHeadCalculations(PayHeadDetailDto detailDto, PayHeadDetail existingDetail)
        {
            // Initialize collection if null
            if (existingDetail.PayHeadCalculations == null)
            {
                existingDetail.PayHeadCalculations = new List<PayHeadCalculation>();
                _logger.LogInformation("Initialized empty PayHeadCalculations collection for PayHeadDetail: {PayHeadDetailId}", existingDetail.PayHeadDetailId);
            }

            var existingCalculations = existingDetail.PayHeadCalculations.ToList();
            var existingCalcIds = existingCalculations.Select(c => c.PayHeadCalculationId).ToHashSet();
            
            _logger.LogInformation("Found {Count} existing calculations for PayHeadDetail: {PayHeadDetailId}", 
                existingCalculations.Count, existingDetail.PayHeadDetailId);
            
            var incomingCalcIds = detailDto.payHeadCalculationDtos?
                .Where(c => c.PayHeadCalculationId != Guid.Empty)
                .Select(c => c.PayHeadCalculationId)
                .ToHashSet() ?? new HashSet<Guid>();

            _logger.LogInformation("Received {Count} calculations in payload for PayHeadDetail: {PayHeadDetailId}", 
                detailDto.payHeadCalculationDtos?.Count() ?? 0, existingDetail.PayHeadDetailId);

            // Process incoming calculations (Add or Update)
            if (detailDto.payHeadCalculationDtos != null)
            {
                foreach (var calcDto in detailDto.payHeadCalculationDtos)
                {
                    calcDto.PayHeadDetailId = detailDto.PayHeadDetailId;

                    if (calcDto.PayHeadCalculationId != Guid.Empty && existingCalcIds.Contains(calcDto.PayHeadCalculationId))
                    {
                        // Update existing
                        var existingCalc = existingCalculations.First(c => c.PayHeadCalculationId == calcDto.PayHeadCalculationId);
                        _logger.LogInformation("Updating PayHeadCalculation: {PayHeadCalculationId} to PayHeadId: {PayHeadId}", 
                            calcDto.PayHeadCalculationId, calcDto.PayHeadId);
                        
                        existingCalc.PayHeadId = calcDto.PayHeadId;
                        existingCalc.Status = calcDto.Status;
                    }
                    else
                    {
                        // Create new
                        _logger.LogInformation("Creating new PayHeadCalculation: {PayHeadCalculationId} for PayHeadId: {PayHeadId}", 
                            calcDto.PayHeadCalculationId, calcDto.PayHeadId);
                        var calculation = _mapper.Map<PayHeadCalculation>(calcDto);
                        
                        // Generate new GUID to ensure EF treats this as a new entity
                        calculation.PayHeadCalculationId = Guid.NewGuid();
                        calculation.PayHeadDetailId = detailDto.PayHeadDetailId;
                        
                        existingDetail.PayHeadCalculations.Add(calculation);
                        _SD_NemoDbContext.Entry(calculation).State = EntityState.Added;
                    }
                }
            }

            // Delete calculations not in payload
            var calcsToDelete = existingCalculations
                .Where(c => !incomingCalcIds.Contains(c.PayHeadCalculationId))
                .ToList();
                
            _logger.LogInformation("Identified {Count} calculations to delete for PayHeadDetail: {PayHeadDetailId}", 
                calcsToDelete.Count, existingDetail.PayHeadDetailId);
                
            foreach (var calcToDelete in calcsToDelete)
            {
                _logger.LogInformation("Deleting PayHeadCalculation: {PayHeadCalculationId} (PayHeadId: {PayHeadId})", 
                    calcToDelete.PayHeadCalculationId, calcToDelete.PayHeadId);
                existingDetail.PayHeadCalculations.Remove(calcToDelete);
            }

            if (calcsToDelete.Any())
            {
                _logger.LogInformation("Deleted {Count} PayHeadCalculation(s) for PayHeadDetail: {PayHeadDetailId}", 
                    calcsToDelete.Count, detailDto.PayHeadDetailId);
            }
            
            _logger.LogInformation("Final calculation count for PayHeadDetail {PayHeadDetailId}: {Count}", 
                existingDetail.PayHeadDetailId, existingDetail.PayHeadCalculations.Count);
        }

        private void ManagePayHeadSlabs(PayHeadDetailDto detailDto, PayHeadDetail existingDetail)
        {
            var existingSlabs = existingDetail.PayHeadSlabs?.ToList() ?? new List<PayHeadSlab>();
            var existingSlabIds = existingSlabs.Select(s => s.PayHeadSlabId).ToHashSet();
            
            var incomingSlabIds = detailDto.payHeadSlabDtos?
                .Where(s => s.PayHeadSlabId != Guid.Empty)
                .Select(s => s.PayHeadSlabId)
                .ToHashSet() ?? new HashSet<Guid>();

            // Process incoming slabs (Add or Update)
            if (detailDto.payHeadSlabDtos != null)
            {
                foreach (var slabDto in detailDto.payHeadSlabDtos)
                {
                    slabDto.PayHeadDetailId = detailDto.PayHeadDetailId;

                    if (slabDto.PayHeadSlabId != Guid.Empty && existingSlabIds.Contains(slabDto.PayHeadSlabId))
                    {
                        // Update existing
                        var existingSlab = existingSlabs.First(s => s.PayHeadSlabId == slabDto.PayHeadSlabId);
                        _logger.LogInformation("Updating PayHeadSlab: {PayHeadSlabId}", slabDto.PayHeadSlabId);
                        
                        // Update slab properties
                        _mapper.Map(slabDto, existingSlab);
                    }
                    else
                    {
                        // Create new
                        _logger.LogInformation("Creating new PayHeadSlab: {PayHeadSlabName}", slabDto.PayHeadSlabName);
                        var slab = _mapper.Map<PayHeadSlab>(slabDto);
                        
                        // Generate new GUID to ensure EF treats this as a new entity
                        slab.PayHeadSlabId = Guid.NewGuid();
                        slab.PayHeadDetailId = detailDto.PayHeadDetailId;
                        
                        existingDetail.PayHeadSlabs.Add(slab);
                        _SD_NemoDbContext.Entry(slab).State = EntityState.Added;
                    }
                }
            }

            // Delete slabs not in payload
            var slabsToDelete = existingSlabs
                .Where(s => !incomingSlabIds.Contains(s.PayHeadSlabId))
                .ToList();
                
            foreach (var slabToDelete in slabsToDelete)
            {
                _logger.LogInformation("Deleting PayHeadSlab: {PayHeadSlabId}", slabToDelete.PayHeadSlabId);
                existingDetail.PayHeadSlabs.Remove(slabToDelete);
            }

            if (slabsToDelete.Any())
            {
                _logger.LogInformation("Deleted {Count} PayHeadSlab(s) for PayHeadDetail: {PayHeadDetailId}", 
                    slabsToDelete.Count, detailDto.PayHeadDetailId);
            }
        }

        public async Task<bool> DeletePayHead(Guid guidPayHeadId)
        {
            _logger.LogInformation("DeletePayHead in BAl start here. with with Request{guidPayHeadId}.", guidPayHeadId);

            var PayHeadToDelet = await _PayRoll_DL.DeletePayHead(guidPayHeadId);


            _logger.LogInformation("PayHeadUpdate in BAl start here. with with Response{PayHeadToDelet}.", PayHeadToDelet);

            return PayHeadToDelet != null;


        }


        //payheaddetail.........................x............................................x.....................................................x.............................x

        public async Task<PayHeadDetailResponse> CreatePayHeadDetail(PayHeadDetailDto obj_PayHeadDetailDto)
        {
            _logger.LogInformation("CreatePayHeadDetail in BAl with Request{PayHeadDetailDto}", obj_PayHeadDetailDto);
            var payHeadDetail = _mapper.Map<PayHeadDetail>(obj_PayHeadDetailDto);
            var result = await _PayRoll_DL.CreatePayHeadDetail(payHeadDetail);
            PayHeadDetailResponse payHeadDetailResponse = new PayHeadDetailResponse();
            if (result != null)
            {
                payHeadDetailResponse.IsSuccessfulPayHeadDetail = true;
            }
            else
            {
                _logger.LogError("failed to CreatePayHeadDetail ..{ payHeadDetailResponse.Errors}", payHeadDetailResponse.Errors);
                payHeadDetailResponse.Errors = new List<string>();
            }
            _logger.LogInformation("CreatePayHeadDetail  in BAl with response{payHeadDetailResponse}", payHeadDetailResponse);
            return payHeadDetailResponse;

        }

        public List<PayHeadFieldResponseList> PayHeadDetailList()
        {
            _logger.LogInformation("PayHeadDetailList in BAl start here..");
            List<PayHeadDetail> PayHeadfromdb = _PayRoll_DL.PayHeadDetailList();
            List<PayHeadFieldResponseList> payHeadFieldResponseLists = _mapper.Map<List<PayHeadFieldResponseList>>(PayHeadfromdb);

            _logger.LogInformation("PayHeadDetailList in BAl end here.. with Response{payHeadFieldResponseLists}", payHeadFieldResponseLists);

            return payHeadFieldResponseLists;
        }

        public async Task<PayHeadDetailDto> PayHeadDetailById(Guid guidPayHeadDetailId)
        {
            _logger.LogInformation("PayHeadDetailList in BAl start here..");

            var payheadrequest = await _PayRoll_DL.PayHeadDetailById(guidPayHeadDetailId);
            PayHeadDetailDto payHeadDetailDto = _mapper.Map<PayHeadDetailDto>(payheadrequest);

            _logger.LogInformation("CreatePayHeadDetail in BAl end here with Response {payHeadDetailDto}", payHeadDetailDto);
;            return payHeadDetailDto;
        }

        public async Task<PayHeadDetailResponse> PayHeadDetailUpdate(PayHeadDetailDto payHeadDetailDto)
        {

            _logger.LogInformation("PayHeadDetailUpdate in BAl with Request{PayHeadDetailDto}", payHeadDetailDto);
            PayHeadDetail payHeadDetail = _mapper.Map<PayHeadDetail>(payHeadDetailDto);

            var result = await _PayRoll_DL.PayHeadDetailUpdate(payHeadDetail);
            PayHeadDetailResponse payHeadDetailResponse = new PayHeadDetailResponse();
            if (result != null)
            {
                payHeadDetailResponse.IsSuccessfulPayHeadDetail = true;
            }
            else
            {
                _logger.LogInformation("failed to update data {payHeadDetailResponse}", payHeadDetailResponse.Errors);
                payHeadDetailResponse.Errors = new List<string>();
            }
            _logger.LogInformation("PayHeadDetailUpdate in BAl end here..with Response{payHeadDetailResponse}", payHeadDetailResponse);
            return payHeadDetailResponse;
        }

        public async Task<bool> DeletePayHeadDetail(Guid guidPayHeadDetailId)
        {
            _logger.LogInformation("DeletePayHeadDetail in BAl start here with deleteid{guidPayHeadDetailId}", guidPayHeadDetailId);
            var payHeadDetailDto = await _PayRoll_DL.DeletePayHeadDetail(guidPayHeadDetailId);
            _logger.LogInformation("DeletePayHeadDetail in BAl end here with response{payHeadDetailDto}", payHeadDetailDto);
            return payHeadDetailDto != null;

        }

        //PayheadCalCulation.....................x.................x..............................x.......................x.............................x


        //public List<PayHeadFieldByGroupDto> PayHeadCommanList()
        //{
        //   List<PayHead> PayHeadfromdb = _PayRoll_DL.PayHeadCommanList();
        //   List<PayHeadFieldByGroupDto> payHeadFieldByGroupDtos = _mapper.Map<List<PayHeadFieldByGroupDto>>(PayHeadfromdb);
        //   return payHeadFieldByGroupDtos;
        //}

        //--------------------------------------------------------

        //public List<PayHeadFieldResponseList> PayHeadCommanList()
        //{
        //    // Retrieve the raw PayHead data from the repository
        //    var payHeads = _PayRoll_DL.PayHeadCommanList();

        //    // Group the data by PayHeadGroupName in the service layer
        //    var groupedData = payHeads
        //        .GroupBy(ph => new { ph.PayHeadGroup.PayHeadGroupName, ph.SerialNumber, ph.PayHeadName })
        //        .OrderBy(group => group.Key.PayHeadGroupName) // Order by PayHeadGroupName first
        //        .ThenBy(group => group.Key.SerialNumber)
        //        .Select(group =>
        //        {
        //            // Use AutoMapper to map the first item in the group to the DTO
        //            var dto = _mapper.Map<PayHeadFieldResponseList>(group.First());

        //            // Add the grouped details, slabs, and calculations
        //            dto.payHeadDetailFieldDtos = group
        //                .SelectMany(ph => ph.PayHeadDetails)
        //                .Select(pd => _mapper.Map<PayHeadDetailFieldDto>(pd))
        //                .ToList();

        //            return dto;
        //        })
        //        .ToList();

        //    return groupedData;
        //}


        public async Task<List<PayHeadFieldResponseList>> PayHeadCommanList(Guid? companyBranchId = null)
        {
            _logger.LogInformation("PayHeadCommanList in BAl start here ...");
            var payHeads =  await _PayRoll_DL.PayHeadCommanList(companyBranchId);

            var groupedData = payHeads
                .GroupBy(ph => new { ph.PayHeadGroup.PayHeadGroupName, ph.SerialNumber, ph.PayHeadName })
                .OrderBy(group => group.Key.PayHeadGroupName) 
                .ThenBy(group => group.Key.SerialNumber)
                .Select(group =>
                {
                    var firstPayHead = group.First();
                    var dto = _mapper.Map<PayHeadFieldResponseList>(firstPayHead);              
                    dto.PayHeadGroupName = group.Key.PayHeadGroupName;
                    dto.SerialNumber = group.Key.SerialNumber;
                    dto.PayHeadName = group.Key.PayHeadName;

                    if (firstPayHead.PayHeadGroup != null && firstPayHead.PayHeadGroup.PayHeadGroupMappings != null)
                    {
                        var mapping = companyBranchId.HasValue
                           ? firstPayHead.PayHeadGroup.PayHeadGroupMappings.FirstOrDefault(m => m.CompanyBranchId == companyBranchId.Value)
                           : firstPayHead.PayHeadGroup.PayHeadGroupMappings.FirstOrDefault();

                        if (mapping != null)
                        {
                            dto.CompanyBranchId = mapping.CompanyBranchId;
                            if (mapping.companyBranch != null)
                            {
                                dto.BranchName = mapping.companyBranch.CompanyBranchName;
                            }
                        }
                    }

                    dto.payHeadDetailFieldDtos = group
                        .SelectMany(ph => ph.PayHeadDetails)
                        .Select(pd => _mapper.Map<PayHeadDetailFieldDto>(pd))
                        .ToList();
                    return dto;
                })
                .ToList();
            _logger.LogInformation("PayHeadCommanList in BAl end here ... with Response{groupedData}", groupedData);
            return groupedData;
        }



        //-------------------------------------------------------

        //public List<PayHeadFieldResponseList> PayHeadCommanList()
        //{
        //    // Retrieve the raw PayHead data from the repository
        //    var payHeads = _PayRoll_DL.PayHeadCommanList();

        //    // Group the data by PayHeadGroupName in the service layer
        //    var groupedData = payHeads
        //        // .GroupBy(ph => ph.PayHeadGroup.PayHeadGroupName)
        //        .GroupBy(ph => new { ph.PayHeadGroup.PayHeadGroupName, ph.SerialNumber, ph.PayHeadName })
        //       //.OrderBy(group => group.Key.SerialNumber)
        //       .OrderBy(group => group.Key.PayHeadGroupName) // Order by PayHeadGroupName first
        //       .ThenBy(group => group.Key.SerialNumber)

        //        .Select(group => new PayHeadFieldResponseList
        //        {
        //           // PayHeadGroupName = group.Key.PayHeadGroupName,
        //            PayHeadName = group.Key.PayHeadName,
        //            SerialNumber = group.Key.SerialNumber,

        //            PayHeadId = group.First().PayHeadId,
        //            PayHeadDisplayName = group.First().PayHeadDisplayName,
        //            PayHeadFrequency = group.First().PayHeadFrequency,
        //            PayHeadType = group.First().PayHeadType,
        //            EligibilityMaxSalaryLimit = group.First().EligibilityMaxSalaryLimit,
        //            EligibilityMinSalaryLimit = group.First().EligibilityMinSalaryLimit,
        //            MinSalaryAmt = group.First().MinSalaryAmt,
        //            MaxSalaryAmt = group.First().MaxSalaryAmt,
        //            PayHeadMaxAmount = group.First().PayHeadMaxAmount,
        //            IsIncludeInCTC = group.First().IsIncludeInCTC,
        //            IsOverrideAtCompanyLevel = group.First().IsOverrideAtCompanyLevel,
        //            PayHeadMaxSalaryAmountAsPerCompany = group.First().PayHeadMaxSalaryAmountAsPerCompany,
        //            IsOverrideAtEmployeeLevel = group.First().IsOverrideAtEmployeeLevel,
        //            PayHeadMaxSalaryAmountEmployee = group.First().PayHeadMaxSalaryAmountEmployee,
        //            PayHeadGroupId = group.First().PayHeadGroupId,

        //            PayHeadGroup = group.First().PayHeadGroup,


        //            payHeadDetailFieldDtos = group.SelectMany(ph => ph.PayHeadDetails).Select(pd => new PayHeadDetailFieldDto
        //            {
        //                PayHeadDetailId = pd.PayHeadDetailId,
        //                CalculationType = pd.CalculationType,
        //                PayHeadValue = pd.PayHeadValue,
        //                PayHeadId = pd.PayHeadId,


        //                PayHeadSlabFieldDtos = pd.PayHeadSlabs.Select(ps => new PayHeadSlabFieldDto
        //                {
        //                    PayHeadSlabId = ps.PayHeadSlabId,
        //                    PayHeadSlabName = ps.PayHeadSlabName,
        //                    PayHeadSlabDisplayName = ps.PayHeadSlabDisplayName,
        //                    SlabCalculationType = ps.SlabCalculationType,
        //                    StartRange = ps.StartRange,
        //                    EndRange = ps.EndRange,
        //                    SlabValue = ps.SlabValue,
        //                    PayHeadDetailId = ps.PayHeadDetailId,

        //                    PayHeadSlabMappingFieldDtos = ps.PayHeadSlabMappings.Select(psm => new PayHeadSlabMappingFieldDto
        //                    {
        //                        PayHeadSlabMappingId = psm.PayHeadSlabMappingId,
        //                        PayHeadSlabId = psm.PayHeadSlabId,
        //                        PayHeadId = psm.PayHeadId,
        //                        PayHead = psm.PayHead,
        //                        //{
        //                        //    PayHeadName = psm.PayHead.PayHeadName
        //                        //}
        //                    }).ToList()
        //                }).ToList(),
        //                PayHeadCalculationFieldDtos = pd.PayHeadCalculations.Select(pc => new PayHeadCalculationFieldDto
        //                {
        //                    PayHeadCalculationId = pc.PayHeadCalculationId,
        //                    PayHeadDetailId = pc.PayHeadDetailId,
        //                    Status = pc.Status,
        //                    PayHeadId = pc.PayHeadId,
        //                    PayHead = new PayHead
        //                    {
        //                        PayHeadGroup = pc.PayHead.PayHeadGroup
        //                    }
        //                }).ToList()
        //            }).ToList()

        //        })
        //        .ToList();

        //    return groupedData;
        //}

        //-----------------------------------my-----------------

        //--------------------
        //public List<PayHeadFieldByGroupDto> PayHeadCommanList()
        //{
        //    // Retrieve the raw PayHead data from the repository
        //    var payHeads = _PayRoll_DL.PayHeadCommanList();

        //    // Group the data by PayHeadGroupName, then further group by SerialNumber
        //    var groupedData = payHeads
        //        .GroupBy(ph => ph.PayHeadGroup.PayHeadGroupName) // First level grouping
        //        .Select(group => new PayHeadFieldByGroupDto
        //        {
        //            PayHeadGroupName = group.Key,
        //            PayHeadFieldResponseLists = group
        //                .GroupBy(ph => ph.SerialNumber) // Second level grouping
        //                .SelectMany(serialGroup => _mapper.Map<List<PayHeadFieldResponseList>>(serialGroup.ToList()))
        //                .ToList()
        //        })
        //        .ToList();

        //    return groupedData;
        //}


        //---------------------------



        ///// payheadtemplate...............x........................x.............x........x..



        public async Task<PayHeadTemplateResponseDto> CreatePayHeadTemplateCommon(PayHeadTemplateCommonDto obj_PayHeadCommanDto)
        {
            _logger.LogInformation("Entering CreateBulkSalary in Business Layer with data: {@PayHeadTemplateCommonDto}", obj_PayHeadCommanDto);
            var payHeadTemplate = _mapper.Map<PayHeadTemplate>(obj_PayHeadCommanDto.payHeadTemplateDto);
            _logger.LogInformation("Mapped PayHeadTemplate from DTO.");
            var payHeadTemplateMappingList = _mapper.Map<List<PayHeadTemplateMapping>>(obj_PayHeadCommanDto.payHeadTemplateMapping);
            _logger.LogInformation("Mapped PayHeadTemplateMappingList.");

            _logger.LogInformation("Entering _PayRoll_DL.CreatePayHeadTemplateCommon: {@payHeadTemplate}", payHeadTemplate);
            var resultsPayHeadTemplate = await _PayRoll_DL.CreatePayHeadTemplateCommon(payHeadTemplate);

            _logger.LogInformation("Saved PayHeadTemplate to DB: {@ResultsPayHeadTemplate}", resultsPayHeadTemplate);

            var resultsPayHeadTemplateMappings = await _PayRoll_DL.CreatePayHeadTemplateCommon(payHeadTemplateMappingList);

            _logger.LogInformation("Saved PayHeadTemplateMappings to DB.");

            foreach (var data in obj_PayHeadCommanDto.payHeadTemplateMapping)
            {
                _logger.LogInformation("Processing PayHeadTemplateMapping with ID: {@PayHeadTemplateMappingId}", data.PayHeadTemplateMappingId);
                var payHeadTemplateDetail = data.payHeadTemplateDetailsDto;
                var payHeadTemplateDetailList = _mapper.Map<List<PayHeadTemplateDetail>>(payHeadTemplateDetail);
                _logger.LogInformation("Mapped PayHeadTemplateDetailList for current PayHeadTemplateMapping.");

                var resultMapping = resultsPayHeadTemplateMappings
                    .FirstOrDefault(x => x.PayHeadTemplateMappingId == data.PayHeadTemplateMappingId);

                Log.Error("No matching PayHeadTemplateMapping found for ID: {@PayHeadTemplateMappingId}", data.PayHeadTemplateMappingId);
                foreach (var DataPayHeadDetail in payHeadTemplateDetailList)
                {
                    DataPayHeadDetail.PayHeadTemplateId = resultsPayHeadTemplate.PayHeadTemplateId;
                    if (resultMapping != null)
                    {
                        DataPayHeadDetail.PayHeadTemplateMappingId = resultMapping.PayHeadTemplateMappingId;
                    }
                }

                var resultesPayHeadTemplateDetailList = await _PayRoll_DL.CreatePayHeadTemplateCommon(payHeadTemplateDetailList);
                _logger.LogInformation("Saved PayHeadTemplateDetails to DB for current mapping.");
            }

            PayHeadTemplateResponseDto payHeadTemplateResponse = new PayHeadTemplateResponseDto();
            if (resultsPayHeadTemplate != null)
            {
                _logger.LogInformation("Successfully saved PayHeadTemplate.");
                payHeadTemplateResponse.IsSuccessPayHeadTemplate = true;
            }
            else
            {
                Log.Error("Failed to save PayHeadTemplate. Database operation returned null.");
                payHeadTemplateResponse.Errors = new List<string>();
            }
            _logger.LogInformation("Exiting CreatePayHeadTemplateCommon in BAL with response: {@PayHeadTemplateResponse}", payHeadTemplateResponse);

            return payHeadTemplateResponse;
        }

        //new  update api start here ..............x.....................x....................................x................................x.......................................x............................x
        //extend code..........................x..........................x...............................x...................................x...............................x
        public async Task<PayHeadTemplateResponseDto> PayHeadTemplateUpdate(PayHeadTemplateCommonDto obj_PayHeadCommanDto)
        {
            // Optimize: Use HashSet for O(1) lookups instead of O(n) Contains()
            var payHeadTemplate = _mapper.Map<PayHeadTemplate>(obj_PayHeadCommanDto.payHeadTemplateDto);
            var resultsPayHeadTemplate = await _PayRoll_DL.PayHeadTemplateUpdate(payHeadTemplate);

            var PayheadtemplateId = resultsPayHeadTemplate.PayHeadTemplateId;

            // Get existing mappings once
            List<PayHeadTemplateMapping> PayHeadMappingfromdb = _PayRoll_DL.PayHeadTemplateMappingList(PayheadtemplateId);
            var existingMappingIds = new HashSet<Guid>(PayHeadMappingfromdb.Select(x => x.PayHeadTemplateMappingId));
            var existingMappingDict = PayHeadMappingfromdb.ToDictionary(x => x.PayHeadTemplateMappingId);

            // Get request mapping IDs for efficient lookup
            var requestMappingIds = new HashSet<Guid>(
                obj_PayHeadCommanDto.payHeadTemplateMapping
                    .Where(m => m.PayHeadTemplateMappingId != Guid.Empty)
                    .Select(m => m.PayHeadTemplateMappingId));

            // Prepare batch collections for existing mappings
            var mappingsToUpdate = new List<PayHeadTemplateMapping>();
            var detailsToInsert = new List<PayHeadTemplateDetail>();
            var detailsToUpdate = new List<PayHeadTemplateDetail>();

            // Process new mappings first to get their IDs for details
            var newMappingDetails = new List<PayHeadTemplateDetail>();

            foreach (var dataMapping in obj_PayHeadCommanDto.payHeadTemplateMapping)
            {
                dataMapping.PayHeadTemplateId = PayheadtemplateId;

                if (dataMapping.PayHeadTemplateMappingId == Guid.Empty || !existingMappingIds.Contains(dataMapping.PayHeadTemplateMappingId))
                {
                    // New mapping - insert individually to get ID immediately
                    var payHeadTemplateMappingList = _mapper.Map<PayHeadTemplateMapping>(dataMapping);
                    payHeadTemplateMappingList.PayHeadTemplateId = PayheadtemplateId;
                    
                    var insertedMapping = await _PayRoll_DL.CreatePayHeadTemplateonUpdate(payHeadTemplateMappingList);
                    await _PayRoll_DL.SaveChangesAsync(); // Save to get ID
                    
                    // Prepare details for batch insert with correct mapping ID
                    foreach (var DataPayHeadDetail in dataMapping.payHeadTemplateDetailsDto)
                    {
                        var payHeadTemplateDetailList = _mapper.Map<PayHeadTemplateDetail>(DataPayHeadDetail);
                        payHeadTemplateDetailList.PayHeadTemplateId = PayheadtemplateId;
                        payHeadTemplateDetailList.PayHeadTemplateMappingId = insertedMapping.PayHeadTemplateMappingId;
                        newMappingDetails.Add(payHeadTemplateDetailList);
                    }
                }
                else
                {
                    // Update existing mapping
                    var existingMapping = existingMappingDict[dataMapping.PayHeadTemplateMappingId];
                    _mapper.Map(dataMapping, existingMapping);
                    mappingsToUpdate.Add(existingMapping);

                    // Update or insert details
                    foreach (var DataPayHeadDetail in dataMapping.payHeadTemplateDetailsDto)
                    {
                        var payHeadTemplateDetailList = _mapper.Map<PayHeadTemplateDetail>(DataPayHeadDetail);
                        payHeadTemplateDetailList.PayHeadTemplateId = PayheadtemplateId;
                        payHeadTemplateDetailList.PayHeadTemplateMappingId = existingMapping.PayHeadTemplateMappingId;

                        if (DataPayHeadDetail.PayHeadTemplateDetailsId == Guid.Empty)
                        {
                            detailsToInsert.Add(payHeadTemplateDetailList);
                        }
                        else
                        {
                            detailsToUpdate.Add(payHeadTemplateDetailList);
                        }
                    }
                }
            }

            // Batch update existing mappings
            foreach (var mapping in mappingsToUpdate)
            {
                await _PayRoll_DL.PayHeadTemplateUpdate(mapping);
            }

            // Batch insert details (combine new mapping details and existing mapping details)
            var allDetailsToInsert = newMappingDetails.Concat(detailsToInsert).ToList();
            if (allDetailsToInsert.Any())
            {
                await _PayRoll_DL.CreatePayHeadTemplateDetailsBatchAsync(allDetailsToInsert);
            }

            // Batch update details
            foreach (var detail in detailsToUpdate)
            {
                await _PayRoll_DL.PayHeadTemplateUpdate(detail);
            }

            // Batch delete mappings not in request
            var mappingsToDelete = PayHeadMappingfromdb
                .Where(m => !requestMappingIds.Contains(m.PayHeadTemplateMappingId))
                .Select(m => m.PayHeadTemplateMappingId)
                .ToList();

            foreach (var mappingId in mappingsToDelete)
            {
                await _PayRoll_DL.DeletePayHeadTemplateMapping(mappingId);
            }

            // Single SaveChanges call for all batch operations
            await _PayRoll_DL.SaveChangesAsync();

            PayHeadTemplateResponseDto payHeadTemplateResponse = new PayHeadTemplateResponseDto
            {
                IsSuccessPayHeadTemplate = resultsPayHeadTemplate != null,
                Errors = resultsPayHeadTemplate == null ? new List<string>() : null
            };

            return payHeadTemplateResponse;
        }

        //end code ..................................x.....................x.........................................x......................................................x

        //public async Task<PayHeadTemplateResponseDto> PayHeadTemplateUpdate(PayHeadTemplateCommonDto obj_PayHeadCommanDto)
        //{
        //    var payHeadTemplate = _mapper.Map<PayHeadTemplate>(obj_PayHeadCommanDto.payHeadTemplateDto);
        //    var resultsPayHeadTemplate = await _PayRoll_DL.PayHeadTemplateUpdate(payHeadTemplate);


        //    var PayheadtemplateId = resultsPayHeadTemplate.PayHeadTemplateId;
        //    // Get existing mappings and details from the database
        //    List<PayHeadTemplateMapping> PayHeadMappingfromdb = _PayRoll_DL.PayHeadTemplateMappingList(PayheadtemplateId);


        //    foreach (var dataMapping in obj_PayHeadCommanDto.payHeadTemplateMapping)
        //    {
        //        var payHeadTemplateMappingList = _mapper.Map<PayHeadTemplateMapping>(dataMapping);
        //        List<Guid> result = PayHeadMappingfromdb.Select(X => X.PayHeadTemplateMappingId).ToList();
        //        Guid IDFORmatch = dataMapping.PayHeadTemplateMappingId;
        //        if (dataMapping.PayHeadTemplateMappingId == Guid.Empty || !result.Contains(IDFORmatch))
        //        {
        //            // Insert new mapping

        //            dataMapping.PayHeadTemplateId = PayheadtemplateId;

        //            var resultsPayHeadTemplateMappings = await _PayRoll_DL.CreatePayHeadTemplateonUpdate(payHeadTemplateMappingList);

        //            var resultMapping = resultsPayHeadTemplateMappings
        //              .FirstOrDefault(x => x.PayHeadTemplateMappingId == dataMapping.PayHeadTemplateMappingId);


        //            //insrt detail
        //            foreach (var DataPayHeadDetail in dataMapping.payHeadTemplateDetailsDto)
        //            {
        //                var payHeadTemplateDetailList = _mapper.Map<PayHeadTemplateDetail>(DataPayHeadDetail);

        //                DataPayHeadDetail.PayHeadTemplateId = resultsPayHeadTemplate.PayHeadTemplateId;
        //                if (resultMapping != null)
        //                {
        //                    DataPayHeadDetail.PayHeadTemplateMappingId = resultMapping.PayHeadTemplateMappingId;
        //                }

        //                var resultesPayHeadTemplateDetailList = await _PayRoll_DL.CreatePayHeadTemplateonUpdate(payHeadTemplateDetailList);

        //            }


        //        }

        //        else
        //        {

        //            // Update existing mapping
        //            dataMapping.PayHeadTemplateId = PayheadtemplateId;

        //            var resultsPayHeadTemplateMappings = await _PayRoll_DL.PayHeadTemplateUpdate(payHeadTemplateMappingList);


        //            var resultMapping = resultsPayHeadTemplateMappings
        //               .FirstOrDefault(x => x.PayHeadTemplateMappingId == dataMapping.PayHeadTemplateMappingId);


        //            // Update or insert details

        //            foreach (var DataPayHeadDetail in dataMapping.payHeadTemplateDetailsDto)
        //            {
        //                var payHeadTemplateDetailList = _mapper.Map<PayHeadTemplateDetail>(DataPayHeadDetail);

        //                if (DataPayHeadDetail.PayHeadTemplateDetailsId == Guid.Empty)
        //                {
        //                    DataPayHeadDetail.PayHeadTemplateId = resultsPayHeadTemplate.PayHeadTemplateId;
        //                    if (resultMapping != null)
        //                    {
        //                        DataPayHeadDetail.PayHeadTemplateMappingId = resultMapping.PayHeadTemplateMappingId;
        //                    }
        //                    var resultesPayHeadTemplateDetailList = await _PayRoll_DL.CreatePayHeadTemplateonUpdate(payHeadTemplateDetailList);

        //                }
        //                else
        //                {
        //                    DataPayHeadDetail.PayHeadTemplateId = resultsPayHeadTemplate.PayHeadTemplateId;
        //                    if (resultMapping != null)
        //                    {
        //                        DataPayHeadDetail.PayHeadTemplateMappingId = resultMapping.PayHeadTemplateMappingId;
        //                    }
        //                    var resultesPayHeadTemplateDetailList = await _PayRoll_DL.PayHeadTemplateUpdate(payHeadTemplateDetailList);

        //                }

        //            }

        //        }
        //    }

        //    // Delete mappings and details not present in the request
        //    foreach (var PayHeadMappingData in PayHeadMappingfromdb)
        //    {
        //        if (!obj_PayHeadCommanDto.payHeadTemplateMapping.Any(m => m.PayHeadTemplateMappingId == PayHeadMappingData.PayHeadTemplateMappingId))
        //        {
        //            await _PayRoll_DL.DeletePayHeadTemplateMapping(PayHeadMappingData.PayHeadTemplateMappingId);
        //        }
        //    }


        //    PayHeadTemplateResponseDto payHeadTemplateResponse = new PayHeadTemplateResponseDto();
        //    if (resultsPayHeadTemplate != null)
        //    {
        //        payHeadTemplateResponse.IsSuccessPayHeadTemplate = true;
        //    }
        //    else
        //    {
        //        payHeadTemplateResponse.Errors = new List<string>();
        //    }
        //    return payHeadTemplateResponse;
        //}




        // new update api end here.............................x...............................x.................................x............................x.............................x


        //public async Task<PayHeadTemplateResponseDto> PayHeadTemplateUpdate(PayHeadTemplateCommonDto obj_PayHeadCommanDto)
        //{
        //    var payHeadTemplate = _mapper.Map<PayHeadTemplate>(obj_PayHeadCommanDto.payHeadTemplateDto);
        //    var payHeadTemplateMappingList = _mapper.Map<List<PayHeadTemplateMapping>>(obj_PayHeadCommanDto.payHeadTemplateMapping);

        //    var resultsPayHeadTemplate = await _PayRoll_DL.PayHeadTemplateUpdate(payHeadTemplate);
        //    var resultsPayHeadTemplateMappings = await _PayRoll_DL.PayHeadTemplateUpdate(payHeadTemplateMappingList);

        //    foreach (var data in obj_PayHeadCommanDto.payHeadTemplateMapping)
        //    {
        //        var payHeadTemplateDetail = data.payHeadTemplateDetailsDto;
        //        var payHeadTemplateDetailList = _mapper.Map<List<PayHeadTemplateDetail>>(payHeadTemplateDetail);


        //        var resultMapping = resultsPayHeadTemplateMappings
        //            .FirstOrDefault(x => x.PayHeadTemplateMappingId == data.PayHeadTemplateMappingId);

        //        foreach (var DataPayHeadDetail in payHeadTemplateDetailList)
        //        {
        //            DataPayHeadDetail.PayHeadTemplateId = resultsPayHeadTemplate.PayHeadTemplateId;
        //            if (resultMapping != null)
        //            {
        //                DataPayHeadDetail.PayHeadTemplateMappingId = resultMapping.PayHeadTemplateMappingId;
        //            }
        //        }

        //        var resultesPayHeadTemplateDetailList = await _PayRoll_DL.PayHeadTemplateUpdate(payHeadTemplateDetailList);
        //    }

        //    PayHeadTemplateResponseDto payHeadTemplateResponse = new PayHeadTemplateResponseDto();
        //    if (resultsPayHeadTemplate != null)
        //    {
        //        payHeadTemplateResponse.IsSuccessPayHeadTemplate = true;
        //    }
        //    else
        //    {
        //        payHeadTemplateResponse.Errors = new List<string>();
        //    }
        //    return payHeadTemplateResponse;
        //}






        //mapping Api ..........................x......................x.......................x........................x.....................................x


        public List<PayHeadTemplateMappingDto> PayHeadTemplateMappingList(Guid PayheadtemplateId)
        {
            List<PayHeadTemplateMapping> PayHeadMappingfromdb = _PayRoll_DL.PayHeadTemplateMappingList(PayheadtemplateId);


            List<PayHeadTemplateMappingDto> payHeadTemplateMappingDtos = _mapper.Map<List<PayHeadTemplateMappingDto>>(PayHeadMappingfromdb);
            return payHeadTemplateMappingDtos;
        }


        public async Task<bool> DeletePayHeadTemplateMapping(Guid guidPayHeadTemplateMappingId)
        {
            var PayHeadTemplateMappingToDelet = await _PayRoll_DL.DeletePayHeadTemplateMapping(guidPayHeadTemplateMappingId);
            return PayHeadTemplateMappingToDelet != null;
        }



        //mapping Api end  ............................x.......................x....................x..................................x..................................x



        public async Task<List<PayHeadTemplate>> GetPayHeadTemplateIdsAndNames()
        {
            var result = await _PayRoll_DL.GetPayHeadTemplateIdsAndNames();
            return result;
        }


        public async Task<List<Audit_PayHeadTemplate>> GetAudit_PayHeadTemplateAsync()
        {
            var data = await _PayRoll_DL.GetAudit_PayHeadTemplateAsync();
            return data ;
        }




       public async  Task<List<Audit_PayHeadTemplateDetail>> GetAudit_PayHeadTemplateDetailAsync()
        {
            var data = await _PayRoll_DL.GetAudit_PayHeadTemplateDetailAsync();
            return data;
        }



        public async Task<PayHeadTemplateCommanResponseDto> PayHeadTemplateCommanById(Guid PayHeadTemplateId)
        {
            var payheadTemplaterequest = await _PayRoll_DL.PayHeadTemplateCommanById(PayHeadTemplateId);
            PayHeadTemplateCommanResponseDto headTemplateCommanResponseByIdDto = _mapper.Map<PayHeadTemplateCommanResponseDto>(payheadTemplaterequest);

            if (payheadTemplaterequest != null && payheadTemplaterequest.PayHeadTemplateMappings != null)
            {
                var mapping = payheadTemplaterequest.PayHeadTemplateMappings
                    .Where(m => m.PayHead != null && m.PayHead.PayHeadGroup != null && m.PayHead.PayHeadGroup.PayHeadGroupMappings != null)
                    .SelectMany(m => m.PayHead.PayHeadGroup.PayHeadGroupMappings)
                    .FirstOrDefault();

                if (mapping != null)
                {
                    headTemplateCommanResponseByIdDto.CompanyBranchId = mapping.CompanyBranchId;
                    if (mapping.companyBranch != null)
                    {
                        headTemplateCommanResponseByIdDto.BranchName = mapping.companyBranch.CompanyBranchName;
                    }
                }
            }

            return headTemplateCommanResponseByIdDto;
        }

       


        public async Task<List<PayHeadTemplateCommanResponseDto>> PayHeadTemplateListCommon(Guid? companyBranchId = null)
        {
            List<PayHeadTemplate> payHeadTemplateDetailFromDb = await _PayRoll_DL.PayHeadTemplateListCommon(companyBranchId);

            List<PayHeadTemplateCommanResponseDto> payHeadTemplateCommanResponseDtos = _mapper.Map<List<PayHeadTemplateCommanResponseDto>>(payHeadTemplateDetailFromDb);


            return payHeadTemplateCommanResponseDtos;
        }


        public List<PayHeadTemplateDto> PayHeadTemplateList(Guid? PayheadtemplateId = null)
        {
            List<PayHeadTemplate> PayHeadfromdb = _PayRoll_DL.PayHeadTemplateList(PayheadtemplateId);

            List<PayHeadTemplateDto> payHeadTemplateDtos = _mapper.Map<List<PayHeadTemplateDto>>(PayHeadfromdb);
            
            // Populate CompanyBranchId from PayHead -> PayHeadGroup -> PayHeadGroupMappings
            foreach (var dto in payHeadTemplateDtos)
            {
                var template = PayHeadfromdb.FirstOrDefault(t => t.PayHeadTemplateId == dto.PayHeadTemplateId);
                if (template != null && template.PayHeadTemplateMappings != null && template.PayHeadTemplateMappings.Any())
                {
                    var firstMapping = template.PayHeadTemplateMappings.FirstOrDefault();
                    if (firstMapping?.PayHead?.PayHeadGroup?.PayHeadGroupMappings != null && 
                        firstMapping.PayHead.PayHeadGroup.PayHeadGroupMappings.Any())
                    {
                        dto.CompanyBranchId = firstMapping.PayHead.PayHeadGroup.PayHeadGroupMappings
                            .FirstOrDefault()?.CompanyBranchId;
                    }
                }
            }
            
            return payHeadTemplateDtos;
        }

        public async Task<PayHeadTemplateDto> PayHeadTemplateById(Guid guidPayHeadTemplateId)
        {
            var payheadrequest = await _PayRoll_DL.PayHeadTemplateById(guidPayHeadTemplateId);
            PayHeadTemplateDto payHeadTemplateDto = _mapper.Map<PayHeadTemplateDto>(payheadrequest);
            return payHeadTemplateDto;
        }



        public async Task<PayHeadTemplateFeildResponseDto> PayHeadTemplateDetailById(Guid guidPayHeadTemplateDetailId)
        {
            var payheadDetailrequest = await _PayRoll_DL.PayHeadTemplateDetailById(guidPayHeadTemplateDetailId);
            PayHeadTemplateFeildResponseDto payHeadTemplateFeild = _mapper.Map<PayHeadTemplateFeildResponseDto>(payheadDetailrequest);
            return payHeadTemplateFeild;
        }


        public List<PayHeadTemplateFeildResponseDto> PayHeadTemplateDetailList()
        {
            List<PayHeadTemplateDetail> PayHeadTemplateDetailfromdb = _PayRoll_DL.PayHeadTemplateDetailList();
            List<PayHeadTemplateFeildResponseDto> payHeadTemplateFeildResponseDtos = _mapper.Map<List<PayHeadTemplateFeildResponseDto>>(PayHeadTemplateDetailfromdb);
            return payHeadTemplateFeildResponseDtos;
        }




        public async Task<bool> DeletePayHeadTemplate(Guid guidPayHeadTemplateId)
        {
            var PayHeadTemplateToDelet = await _PayRoll_DL.DeletePayHeadTemplate(guidPayHeadTemplateId);
            return PayHeadTemplateToDelet != null;
        }

        //PayheadGroupCommman..............x.........................x............................x....................x

        public async Task<List<PayHeadGroupDto>> PayHeadGroupCommanList()
        {
            List<PayHeadGroup> PayHeadGroupfromdb = await  _PayRoll_DL.PayHeadGroupCommanList();
            List<PayHeadGroupDto> payHeadGroupDtos = _mapper.Map<List<PayHeadGroupDto>>(PayHeadGroupfromdb);
            return payHeadGroupDtos;
        }


        public async Task<PayHeadGroupDto> PayHeadGroupCommanListByID(Guid guidpayHeadGroupById)
        {
            var payHeadGroupDto = await _PayRoll_DL.PayHeadGroupCommanListByID(guidpayHeadGroupById);
            PayHeadGroupDto payHeadGroupDto1 = _mapper.Map<PayHeadGroupDto>(payHeadGroupDto);
            return payHeadGroupDto1;
        }


        /////PayHeadGroupMapping...............................x....................x.....................x....................x



        public async Task<PayHeadGroupMappingResponse> CreatePayHeadGroupMappingDto(PayHeadGroupMappingDto obj_payHeadGroupMapping)
        {
            var payHeadGroupMapping = _mapper.Map<PayHeadGroupMapping>(obj_payHeadGroupMapping);
            var result = await _PayRoll_DL.CreatePayHeadGroupMappingDto(payHeadGroupMapping);
            PayHeadGroupMappingResponse payHeadGroupMapping1 = new PayHeadGroupMappingResponse();
            if (result != null)
            {
                payHeadGroupMapping1.IsSuccessfulPayHeadGroupMapping = true;
            }
            else
            {
                payHeadGroupMapping1.Errors = new List<string>();
            }
            return payHeadGroupMapping1;

        }

        public List<PayHeadGroupCommanFieldResponseDto> PayHeadGroupMappingList()
        {
            List<PayHeadGroupMapping> PayHeadGroupMappingfromdb = _PayRoll_DL.PayHeadGroupMappingList();
            List<PayHeadGroupCommanFieldResponseDto> payHeadGroupCommanFieldResponseDtos = _mapper.Map<List<PayHeadGroupCommanFieldResponseDto>>(PayHeadGroupMappingfromdb);
            return payHeadGroupCommanFieldResponseDtos;
        }

        public async Task<PayHeadGroupCommanFieldResponseDto> payHeadGroupMappingDtoById(Guid guidpayHeadGroupMappingBylId)
        {
            var payHeadGroupMappingDto = await _PayRoll_DL.payHeadGroupMappingDtoById(guidpayHeadGroupMappingBylId);
            PayHeadGroupCommanFieldResponseDto payHeadGroupComman = _mapper.Map<PayHeadGroupCommanFieldResponseDto>(payHeadGroupMappingDto);
            return payHeadGroupComman;
        }

        public async Task<PayHeadGroupMappingResponse> PayHeadGroupMappingDtoUpdate(PayHeadGroupMappingDto payHeadGroupMapping)
        {
            PayHeadGroupMapping payHeadGroupMapping1 = _mapper.Map<PayHeadGroupMapping>(payHeadGroupMapping);

            var result = await _PayRoll_DL.PayHeadGroupMappingDtoUpdate(payHeadGroupMapping1);
            PayHeadGroupMappingResponse payHeadGroupMapping2 = new PayHeadGroupMappingResponse();
            if (result != null)
            {
                payHeadGroupMapping2.IsSuccessfulPayHeadGroupMapping = true;
            }
            else
            {
                payHeadGroupMapping2.Errors = new List<string>();
            }
            return payHeadGroupMapping2;
        }



        public async Task<bool> DeletepayHeadGroupMapping(Guid guidpayHeadGroupMappingBylId)
        {
            var payHeadGroupMappingToDelet = await _PayRoll_DL.DeletepayHeadGroupMapping(guidpayHeadGroupMappingBylId);
            return payHeadGroupMappingToDelet != null;

        }





        //EmployeeMonthlyPay...............................x....................x.....................x....................x



        public async Task<EmployeeMonthlyPayResponseDto> CreateEmployeeMonthlyPay(EmployeeMonthlyPayDto obj_employeeMonthlyPayDto)
        {
            var employeeMonthlyPay = _mapper.Map<EmployeeMonthlyPay>(obj_employeeMonthlyPayDto);
            var result = await _PayRoll_DL.CreateEmployeeMonthlyPay(employeeMonthlyPay);
            EmployeeMonthlyPayResponseDto employeeMonthlyPayResponse = new EmployeeMonthlyPayResponseDto();
            if (result != null)
            {
                employeeMonthlyPayResponse.IsSuccessfulEmployeeMonthlyPay = true;
            }
            else
            {
                employeeMonthlyPayResponse.Errors = new List<string>();
            }
            return employeeMonthlyPayResponse;

        }

        public List<EmployeeMonthlyPayDto> EmployeeMonthlyPayList()
        {
            List<EmployeeMonthlyPay> EmployeeMonthlyPayfromdb = _PayRoll_DL.EmployeeMonthlyPayList();
            List<EmployeeMonthlyPayDto> employeeMonthlyPayDtos = _mapper.Map<List<EmployeeMonthlyPayDto>>(EmployeeMonthlyPayfromdb);
            return employeeMonthlyPayDtos;
        }

        public async Task<EmployeeMonthlyPayDto> EmployeeMonthlyPayById(Guid guidEmployeeMonthlyPayId)
        {
            var EmployeeMonthlyPayrequest = await _PayRoll_DL.EmployeeMonthlyPayById(guidEmployeeMonthlyPayId);
            EmployeeMonthlyPayDto employeeMonthlyPayDto = _mapper.Map<EmployeeMonthlyPayDto>(EmployeeMonthlyPayrequest);
            return employeeMonthlyPayDto;
        }

        public async Task<EmployeeMonthlyPayResponseDto> EmployeeMonthlyPayUpdate(EmployeeMonthlyPayDto employeeMonthlyPayDto)
        {
            EmployeeMonthlyPay employeeMonthlyPay = _mapper.Map<EmployeeMonthlyPay>(employeeMonthlyPayDto);

            var result = await _PayRoll_DL.EmployeeMonthlyPayUpdate(employeeMonthlyPay);
            EmployeeMonthlyPayResponseDto employeeMonthlyPayResponse = new EmployeeMonthlyPayResponseDto();
            if (result != null)
            {
                employeeMonthlyPayResponse.IsSuccessfulEmployeeMonthlyPay = true;
            }
            else
            {
                employeeMonthlyPayResponse.Errors = new List<string>();
            }
            return employeeMonthlyPayResponse;
        }

        public async Task<bool> DeleteEmployeeMonthlyPay(Guid guidEmployeeMonthlyPayId)
        {
            var EmployeeMonthlyPayToDelet = await _PayRoll_DL.DeleteEmployeeMonthlyPay(guidEmployeeMonthlyPayId);
            return EmployeeMonthlyPayToDelet != null;

        }




        //PayHeadGroupDto...............................x....................x.....................x....................x



        public async Task<PayHeadGroupResponse> CreatePayHeadGroup(PayHeadGroupDto obj_PayHeadGroupDto)
        {
            var payHeadGroup = _mapper.Map<PayHeadGroup>(obj_PayHeadGroupDto);
            var result = await _PayRoll_DL.CreatePayHeadGroup(payHeadGroup);
            PayHeadGroupResponse payHeadGroupResponse = new PayHeadGroupResponse();
            if (result != null)
            {
                payHeadGroupResponse.IsSuccessfulPayHeadGroup = true;
            }
            else
            {
                payHeadGroupResponse.Errors = new List<string>();
            }
            return payHeadGroupResponse;

        }

        public List<PayHeadGroupDto> PayHeadGroupList()
        {
            List<PayHeadGroup> PayHeadGroupfromdb = _PayRoll_DL.PayHeadGroupList();
            List<PayHeadGroupDto> payHeadGroupDtos = _mapper.Map<List<PayHeadGroupDto>>(PayHeadGroupfromdb);
            return payHeadGroupDtos;
        }

        public async Task<PayHeadGroupDto> PayHeadGroupById(Guid guidPayHeadGroupById)
        {
            var payHeadGroupDto = await _PayRoll_DL.PayHeadGroupById(guidPayHeadGroupById);
            PayHeadGroupDto payHeadGroupDto1 = _mapper.Map<PayHeadGroupDto>(payHeadGroupDto);
            return payHeadGroupDto1;
        }

        public async Task<PayHeadGroupResponse> PayHeadGroupUpdate(PayHeadGroupCommanDto payHeadGroupComman)
        {
            var payHeadGroup = _mapper.Map<PayHeadGroup>(payHeadGroupComman);
            var payheadMapping = _mapper.Map<PayHeadGroupMapping>(payHeadGroupComman);


            var payHeadGroupresult = await _PayRoll_DL.PayHeadGroupUpdate(payHeadGroup);
            var payheadMappingresult = await _PayRoll_DL.PayHeadGroupUpdate(payheadMapping);

            PayHeadGroupResponse payHeadGroupResponse = new PayHeadGroupResponse();
            if (payHeadGroupresult != null || payheadMappingresult != null)
            {
                payHeadGroupResponse.IsSuccessfulPayHeadGroup = true;
            }
            else
            {
                payHeadGroupResponse.Errors = new List<string>();
            }
            return payHeadGroupResponse;
        }

        public async Task<bool> DeletePayHeadGroup(Guid guidPayHeadGroupById)
        {
            var PayHeadGroupDtoToDelet = await _PayRoll_DL.DeletePayHeadGroup(guidPayHeadGroupById);
            return PayHeadGroupDtoToDelet != null;

        }

        //EmployeeEsiDetail.................x.........................x.......................x........................x........................x...............................x................x

        public async Task<EmployeeEsiDetailResponseDto> CreateEmployeeEsiDetail(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail)
        {
            var tblEmployeeEsiDetail = _mapper.Map<EmployeeEsiDetail>(UserForEmployeeEsiDetail);
            var result = await _PayRoll_DL.CreateEmployeeEsiDetail(tblEmployeeEsiDetail);
            EmployeeEsiDetailResponseDto employeeEsiDetailResponseDto = new EmployeeEsiDetailResponseDto();
            if (result != null)
            {
                employeeEsiDetailResponseDto.IsSuccessfulEmployeeEsiDetail = true;
            }
            else
            {
                employeeEsiDetailResponseDto.Errors = new List<string>();
            }
            return employeeEsiDetailResponseDto;
        }

        public List<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsList()
        {
            List<EmployeeEsiDetail> Employeefromdb = _PayRoll_DL.EmployeeEsiDetailsList();
            List<EmployeeEsiDetailRequestDto> employeeEsiDetailRequestDto = _mapper.Map<List<EmployeeEsiDetailRequestDto>>(Employeefromdb);
            return employeeEsiDetailRequestDto;
        }

        //public async Task<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsById(Guid EmployeeID)
        //{
        //    var employeerequest = await _PayRoll_DL.EmployeeEsiDetailsById(EmployeeID);
        //    EmployeeEsiDetailRequestDto employeeEsiDetailRequestDto = _mapper.Map<EmployeeEsiDetailRequestDto>(employeerequest);
        //    return employeeEsiDetailRequestDto;
        //}
        public List<EmployeeEsiDetailRequestDto> EmployeeEsiDetailsById(Guid EmployeeId)
        {
            List<EmployeeEsiDetail> employeerequest = _PayRoll_DL.EmployeeEsiDetailsById(EmployeeId);
            List<EmployeeEsiDetailRequestDto> employeeEsiDetailRequestDtos = _mapper.Map<List<EmployeeEsiDetailRequestDto>>(employeerequest);
            return employeeEsiDetailRequestDtos;
        }

       public async Task<List<Audit_EmployeeEsiDetail>> GetAudit_EmployeeEsiDetailAsync()
        {
            var data = await _PayRoll_DL.GetAudit_EmployeeEsiDetailAsync();
            return data ;
        }


        public async Task<List<Audit_EmployeeEsiDetail>> GetAudit_EmployeeEsiIdAsync(Guid id)
        {
            var data = await _PayRoll_DL.GetAudit_EmployeeEsiIdAsync(id);   
            return data ;
        }



        public async Task<EmployeeEsiDetailResponseDto> EmployeeEsiDetailUpdate(EmployeeEsiDetailRequestDto UserForEmployeeEsiDetail)
        {
            EmployeeEsiDetail tblEmployeeEsiDetail = _mapper.Map<EmployeeEsiDetail>(UserForEmployeeEsiDetail);

            var result = await _PayRoll_DL.EmployeeEsiDetailUpdate(tblEmployeeEsiDetail);
            EmployeeEsiDetailResponseDto employeeEsiDetailResponseDto = new EmployeeEsiDetailResponseDto();
            if (result != null)
            {
                employeeEsiDetailResponseDto.IsSuccessfulEmployeeEsiDetail = true;
            }
            else
            {
                employeeEsiDetailResponseDto.Errors = new List<string>();
            }
            return employeeEsiDetailResponseDto;
        }

        public async Task<bool> DeleteEmployeeEsiDetail(Guid GuidEmployeeEsiDetailId)
        {
            var EmployeeToDelete = await _PayRoll_DL.DeleteEmployeeEsiDetail(GuidEmployeeEsiDetailId);
            return EmployeeToDelete != null;
        }

        //EmployeeCtc....................x.................................x...................................x....................................x.............................x

        
        public async Task<EmployeeCtcResponseDto> CreateEmployeeCtcComman(EmployeeCtcCommanDto obj_EmployeeCtcCommanDto)
        {
            _logger.LogInformation("Entering CreateEmployeeCtcComman in Business Layer with data: {@EmployeeCtcCommanDto}", obj_EmployeeCtcCommanDto);

            var employeeCtc = _mapper.Map<EmployeeCtc>(obj_EmployeeCtcCommanDto.employeeCtcRequestDto);
            var employeeCtcDetailList = _mapper.Map<List<EmployeeCtcDetail>>(obj_EmployeeCtcCommanDto.employeeCtcDetailRequestDtos);

            // Ensure Statutory Employer Contributions are calculated if Employee Contribution exists
            try 
            {
                var allPayHeads = _PayRoll_DL.PayHeadList();
                // Fetch Employee Specific Statutory Settings
                var pfSettings = await _PayRoll_DL.GetEmployeePfDetailByEmployeeId(employeeCtc.EmployeeId);
                var esiSettingsList = _PayRoll_DL.EmployeeEsiDetailsById(employeeCtc.EmployeeId);
                var esiSettings = esiSettingsList != null ? esiSettingsList.FirstOrDefault(x => x.Applicable) ?? esiSettingsList.FirstOrDefault() : null;

                if (allPayHeads != null && allPayHeads.Any())
                {
                    // --- PF SECTION ---
                    var pfEeHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Contains("PF_EE", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF-EE", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF - Employee", StringComparison.OrdinalIgnoreCase));
                    var pfEeDetail = employeeCtcDetailList.FirstOrDefault(d => pfEeHead != null && d.PayHeadId == pfEeHead.PayHeadId);
                    
                    // Logic: If PF EE is present/positive OR PF is marked applicable for employee
                    if (pfEeDetail != null && pfEeDetail.Value > 0)
                    {
                        var basicHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Equals("Basic", StringComparison.OrdinalIgnoreCase));
                        var pfErHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Equals("PF_ER", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF-ER", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF - Employer", StringComparison.OrdinalIgnoreCase));
                        var epsHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Contains("EPS", StringComparison.OrdinalIgnoreCase));
                        var adminHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Contains("Admin Charges", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF Admin", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF-Admin", StringComparison.OrdinalIgnoreCase));
                        var edliHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Contains("EDLI", StringComparison.OrdinalIgnoreCase));

                        decimal basicValue = 0;
                        var basicDetail = employeeCtcDetailList.FirstOrDefault(d => basicHead != null && d.PayHeadId == basicHead.PayHeadId);
                        
                        if (basicDetail != null) basicValue = basicDetail.Value;
                        else basicValue = pfEeDetail.Value / 0.12m; // Fallback derivation

                        // 1. EPS 
                        decimal epsValue = 0;
                        if (epsHead != null)
                        {
                            // EPS Wage Ceiling using MaxSalaryAmt (15000)
                            decimal epsWageLimit = 0;
                            if (decimal.TryParse(epsHead.MaxSalaryAmt, out decimal wLimit) && wLimit > 0) epsWageLimit = wLimit;
                            
                            // EPS Rate from PayHeadDetail
                            decimal epsRate = 0;
                            if (epsHead.PayHeadDetails != null && epsHead.PayHeadDetails.Any())
                            {
                                 var detail = epsHead.PayHeadDetails.FirstOrDefault();
                                 if(detail != null && decimal.TryParse(detail.PayHeadValue, out decimal rate) && rate > 0) 
                                    epsRate = rate;
                            }

                            // EPS Cap Amount using PayHeadMaxAmount
                            decimal epsMaxAmount = 0;
                            if (decimal.TryParse(epsHead.PayHeadMaxAmount, out decimal maxAmt) && maxAmt > 0) epsMaxAmount = maxAmt;

                            decimal statutoryWageEps = (epsWageLimit > 0 && basicValue > epsWageLimit) ? epsWageLimit : basicValue;
                            epsValue = Math.Round(statutoryWageEps * (epsRate/100m));
                            if (epsMaxAmount > 0 && epsValue > epsMaxAmount) epsValue = epsMaxAmount;

                            var existingEps = employeeCtcDetailList.FirstOrDefault(d => d.PayHeadId == epsHead.PayHeadId);
                            if (existingEps != null)
                            {
                                if (existingEps.Value == 0) existingEps.Value = epsValue;
                                else epsValue = existingEps.Value; // Use whatever non-zero value they provided
                            }
                            else
                            {
                                employeeCtcDetailList.Add(new EmployeeCtcDetail 
                                { 
                                    EmployeeCtcDetailId = Guid.NewGuid(), 
                                    EmployeeCtcId = employeeCtc.EmployeeCtcId,
                                    PayHeadId = epsHead.PayHeadId, 
                                    Value = epsValue,
                                    Status = 1 
                                });
                            }
                        }
                        
                        // 2. PF_ER
                        if (pfErHead != null)
                        {
                            var existingPfEr = employeeCtcDetailList.FirstOrDefault(d => d.PayHeadId == pfErHead.PayHeadId);
                            if (existingPfEr == null || existingPfEr.Value == 0)
                            {
                                // PF Rate from PayHeadDetail
                                decimal pfRate = 0;
                                if (pfErHead.PayHeadDetails != null && pfErHead.PayHeadDetails.Any())
                                {
                                    var detail = pfErHead.PayHeadDetails.FirstOrDefault();
                                    if (detail != null && decimal.TryParse(detail.PayHeadValue, out decimal erRate) && erRate > 0) pfRate = erRate;
                                }

                                // PF Wage Ceiling (Check both fields as UI properties vary)
                                decimal pfLimit = 0; 
                                if (decimal.TryParse(pfErHead.MaxSalaryAmt, out decimal mLimit) && mLimit > 0) pfLimit = mLimit;
                                else if (decimal.TryParse(pfErHead.EligibilityMaxSalaryLimit, out decimal pflimitVal) && pflimitVal > 0) pfLimit = pflimitVal;
                                
                                decimal pfWage = basicValue;
                                bool isFullPf = false;
                                if (pfSettings != null && !string.IsNullOrEmpty(pfSettings.EmployerContributionCalculate))
                                {
                                     if (pfSettings.EmployerContributionCalculate.Contains("Full", StringComparison.OrdinalIgnoreCase)) isFullPf = true;
                                }

                                if (!isFullPf && pfLimit > 0 && basicValue > pfLimit) pfWage = pfLimit;

                                decimal totalPf = Math.Round(pfWage * (pfRate/100m));
                                decimal pfErValue = totalPf - epsValue;
                                 if (pfErValue < 0) pfErValue = 0;

                                 if (existingPfEr != null) existingPfEr.Value = pfErValue;
                                 else
                                 {
                                     employeeCtcDetailList.Add(new EmployeeCtcDetail 
                                     { 
                                         EmployeeCtcDetailId = Guid.NewGuid(),
                                         EmployeeCtcId = employeeCtc.EmployeeCtcId, 
                                         PayHeadId = pfErHead.PayHeadId, 
                                         Value = pfErValue,
                                         Status = 1 
                                     });
                                 }
                            }
                        }

                        // 3. Admin Charges
                        if (adminHead != null)
                        {
                            var existingAdmin = employeeCtcDetailList.FirstOrDefault(d => d.PayHeadId == adminHead.PayHeadId);
                            if (existingAdmin == null || existingAdmin.Value == 0)
                            {
                                decimal adminRate = 0;
                                if (adminHead.PayHeadDetails != null && adminHead.PayHeadDetails.Any())
                                {
                                    var detail = adminHead.PayHeadDetails.FirstOrDefault();
                                    if (detail != null && decimal.TryParse(detail.PayHeadValue, out decimal adRate) && adRate > 0) adminRate = adRate;
                                }
                                
                                // Admin usually follows EPS wage limit
                                decimal epsWageLimitVal = 0;
                                if (epsHead != null && decimal.TryParse(epsHead.MaxSalaryAmt, out decimal wLimit) && wLimit > 0) epsWageLimitVal = wLimit;
                                decimal statutoryWageAdmin = (epsWageLimitVal > 0 && basicValue > epsWageLimitVal) ? epsWageLimitVal : basicValue;

                                decimal adminValue = Math.Round(statutoryWageAdmin * (adminRate/100m)); 
                                 if (existingAdmin != null) existingAdmin.Value = adminValue;
                                 else
                                 {
                                     employeeCtcDetailList.Add(new EmployeeCtcDetail 
                                     { 
                                         EmployeeCtcDetailId = Guid.NewGuid(), 
                                         EmployeeCtcId = employeeCtc.EmployeeCtcId, 
                                         PayHeadId = adminHead.PayHeadId, 
                                         Value = adminValue,
                                         Status = 1 
                                     });
                                 }
                            }
                        }

                        // 4. EDLI
                        if (edliHead != null)
                        {
                            var existingEdli = employeeCtcDetailList.FirstOrDefault(d => d.PayHeadId == edliHead.PayHeadId);
                            if (existingEdli == null || existingEdli.Value == 0)
                            {
                                decimal edliRate = 0;
                                if (edliHead.PayHeadDetails != null && edliHead.PayHeadDetails.Any())
                                {
                                    var detail = edliHead.PayHeadDetails.FirstOrDefault();
                                    if (detail != null && decimal.TryParse(detail.PayHeadValue, out decimal edRate) && edRate > 0) edliRate = edRate;
                                }

                                // EDLI usually follows EPS wage limit
                                decimal epsWageLimitVal = 0;
                                if (epsHead != null && decimal.TryParse(epsHead.MaxSalaryAmt, out decimal wLimit) && wLimit > 0) epsWageLimitVal = wLimit;
                                decimal statutoryWageEdli = (epsWageLimitVal > 0 && basicValue > epsWageLimitVal) ? epsWageLimitVal : basicValue;

                                decimal edliValue = Math.Round(statutoryWageEdli * (edliRate/100m));
                                 if (existingEdli != null) existingEdli.Value = edliValue;
                                 else
                                 {
                                     employeeCtcDetailList.Add(new EmployeeCtcDetail 
                                     { 
                                         EmployeeCtcDetailId = Guid.NewGuid(), 
                                         EmployeeCtcId = employeeCtc.EmployeeCtcId, 
                                         PayHeadId = edliHead.PayHeadId, 
                                         Value = edliValue,
                                         Status = 1 
                                     });
                                 }
                            }
                        }
                    }

                    // --- ESI SECTION ---
                    var esiEeHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Contains("ESI_EE", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("ESI-EE", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("ESI - Employee", StringComparison.OrdinalIgnoreCase));
                    var esiEeDetail = employeeCtcDetailList.FirstOrDefault(d => esiEeHead != null && d.PayHeadId == esiEeHead.PayHeadId);

                    if (esiEeDetail != null && esiEeDetail.Value > 0)
                    {
                         var esiErHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Equals("ESI_ER", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("ESI-ER", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("ESI - Employer", StringComparison.OrdinalIgnoreCase));
                         if (esiErHead != null)
                         {
                             var existingEsiEr = employeeCtcDetailList.FirstOrDefault(d => d.PayHeadId == esiErHead.PayHeadId);
                             if (existingEsiEr == null || existingEsiEr.Value == 0)
                             {
                                 decimal esiErRate = 0;
                                 if (esiErHead.PayHeadDetails != null && esiErHead.PayHeadDetails.Any())
                                 {
                                     var detail = esiErHead.PayHeadDetails.FirstOrDefault();
                                     if (detail != null && decimal.TryParse(detail.PayHeadValue, out decimal erRate) && erRate > 0) esiErRate = erRate;
                                 }

                                 decimal grossSalaryVal = 0;
                                 foreach(var detail in employeeCtcDetailList)
                                 {
                                     var head = allPayHeads.FirstOrDefault(h => h.PayHeadId == detail.PayHeadId);
                                     if (head != null && (string.Equals(head.PayHeadType, "Earnings", StringComparison.OrdinalIgnoreCase) || string.Equals(head.PayHeadType, "Earning", StringComparison.OrdinalIgnoreCase)))
                                     {
                                         grossSalaryVal += detail.Value;
                                     }
                                 }
                                  // ESI Ceiling logic - if MaxSalaryAmt is configured
                                  if (decimal.TryParse(esiErHead.MaxSalaryAmt, out decimal esiLimit) && esiLimit > 0)
                                  {
                                      if (grossSalaryVal > esiLimit) grossSalaryVal = esiLimit;
                                  }

                                  decimal esiErValue = Math.Round(grossSalaryVal * (esiErRate/100m));
                                 if (existingEsiEr != null) existingEsiEr.Value = esiErValue;
                                 else
                                 {
                                     employeeCtcDetailList.Add(new EmployeeCtcDetail 
                                     { 
                                         EmployeeCtcDetailId = Guid.NewGuid(), 
                                         EmployeeCtcId = employeeCtc.EmployeeCtcId, 
                                         PayHeadId = esiErHead.PayHeadId, 
                                         Value = esiErValue,
                                         Status = 1 
                                     });
                                 }
                             }
                         }
                    }
                }
            } 
            catch (Exception ex)
            {
               _logger.LogError(ex, "Error calculating Statutory components in CreateEmployeeCtcComman");
            }

            _logger.LogInformation("Entering _PayRoll_DL.CreateEmployeeCtcComman:{employeeCtc}",employeeCtc);
            var resultsEmployeeCtc = await _PayRoll_DL.CreateEmployeeCtcComman(employeeCtc);

            foreach (var data in employeeCtcDetailList)
            {
                data.EmployeeCtcId = resultsEmployeeCtc.EmployeeCtcId;
            }
            _logger.LogInformation("Entering _PayRoll_DL.CreateEmployeeCtcComman with EmployeeCtcDetailList: {@EmployeeCtcDetailList}", employeeCtcDetailList);
            var resultesEmployeeCtcDetailList = await _PayRoll_DL.CreateEmployeeCtcDetailComman(employeeCtcDetailList);

            Log.Error("Failed to create Employee CTC details.");
            EmployeeCtcResponseDto employeeCtcResponseDto = new EmployeeCtcResponseDto();
            if (resultsEmployeeCtc != null || resultesEmployeeCtcDetailList != null)
            {
                employeeCtcResponseDto.IsSuccessfulEmployeeCtc = true;
                _logger.LogInformation("Successfully created Employee CTC and details: {@EmployeeCtcResponseDto}", employeeCtcResponseDto);
            }
            else
            {
                employeeCtcResponseDto.Errors = new List<string>();
                Log.Error("Error creating Employee CTC or details: {@EmployeeCtcResponseDto}", employeeCtcResponseDto);
            }
            _logger.LogInformation("Exiting CreateEmployeeCtcComman in Business Layer with response: {@EmployeeCtcResponseDto}", employeeCtcResponseDto);
            return employeeCtcResponseDto;

        }


        public async  Task<List<Hist_Employeectc>> GetAllHist_ctcdata()
        {
            var data = await _PayRoll_DL.GetAllHist_ctcdata();
            return data;
        }



       public async Task<List<Hist_Employeectc>> GetAllHist_EmployeeCtcData()
        {
             var data = await _PayRoll_DL.GetAllHist_EmployeeCtcData();
            return data; 
        }


        public async Task<List<Hist_EmployeeCtcDetail>> GetAllHist_ctcdetails()
        {
            var data = await _PayRoll_DL.GetAllHist_ctcdetails();
            return data;
        }



    

        public async  Task<List<Hist_EmployeeCtcDetail>> GetAllHist_EmployeeCtcDetail()
        {
            var data = await _PayRoll_DL.GetAllHist_EmployeeCtcDetail();
            return data;
        }

        public async Task<List<Hist_Salary>> GetAllHist_Salary()
        {
            var data = await _PayRoll_DL.GetAllHist_Salary();
            return data;
        }
        public async Task<List<Hist_Salarydetails>> GetAllHist_Salarydetails()
        {
            var data = await _PayRoll_DL.GetAllHist_Salarydetails();
            return data;
        }


       public async Task<List<Hist_Salary>> GetAllHist_EmployeeSalary()
        {
            var data = await _PayRoll_DL.GetAllHist_EmployeeSalary();
            return data;
        }



        public async  Task<List<Hist_Salarydetails>> GetAllEmployeeHist_Salarydetails()
        {
            var data = await _PayRoll_DL.GetAllEmployeeHist_Salarydetails();
            return data;
        }

        public async Task ArchiveOldCtcAsync()
        {
            try
            {
                string tableName = "EmployeeCtcs";

                int retentionYears = await _employeeService_DL.GetRetentionYearsAsync(tableName) ?? 3;

                var cutoffDate = DateTime.Now.AddYears(-retentionYears);

                var oldCtcs = await _PayRoll_DL.GetOldEmployeeCtcAsync(cutoffDate);
                if (oldCtcs == null || !oldCtcs.Any())
                {
                    Console.WriteLine("No records found to archive.");
                    return;
                }

                var historyData = oldCtcs.Select(x => new Hist_Employeectc
                {
                    EmployeeCtcId = x.EmployeeCtcId,
                    SerialNumber = x.SerialNumber,
                    PayHeadTemplateId = x.PayHeadTemplateId,
                    EmployeeId = x.EmployeeId,
                    EffectiveDate = x.EffectiveDate,
                    CtcAmount = x.CtcAmount,
                    MonthlyCtcAmount = x.MonthlyCtcAmount,
                    Status = x.Status,
                    ArchivedOn = DateTime.Now
                }).ToList();

                await _PayRoll_DL.AddHistoryRecordsAsync(historyData);

                _PayRoll_DL.RemoveOldCtcs(oldCtcs);

                await _PayRoll_DL.SaveChangesAsync();

                Console.WriteLine($"{historyData.Count} Employee CTC records archived successfully.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while archiving old employee CTCs.", ex);
            }
        }


        public async Task ArchiveOldCtcdetailsAsync()
        {
            try
            {
                string tableName = "EmployeeCtcDetails";

                int retentionYears = await _employeeService_DL.GetRetentionYearsAsync(tableName) ?? 3;

                var cutoffDate = DateTime.Now.AddYears(-retentionYears);

                var oldCtcs = await _PayRoll_DL.GetOldEmployeeCtcdetailAsync(cutoffDate);
                if (oldCtcs == null || !oldCtcs.Any())
                {
                    Console.WriteLine("No records found to archive.");
                    return;
                }

                var historyData = oldCtcs.Select(x => new Hist_EmployeeCtcDetail
                {
                    EmployeeCtcDetailId = x.EmployeeCtcDetailId,
                    EmployeeCtcId = x.EmployeeCtcId,
                    PayHeadId = x.PayHeadId,           
                    Value = x.Value,                   
                    Status = x.Status,                 
                    ArchivedOn = DateTime.Now
                }).ToList();

                await _PayRoll_DL.AddHistoryRecordsAsync(historyData);

                _PayRoll_DL.RemoveOldCtcdetails(oldCtcs);

                await _PayRoll_DL.SaveChangesAsync();

                Console.WriteLine($"{historyData.Count} Employee CTCdetails records archived successfully.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while archiving old employee CTCsdetails.", ex);
            }
        }

        public async Task ArchiveOldSalaryAsync()
        {
            try
            {
                string tableName = "Salaries";

                int retentionYears = await _employeeService_DL.GetRetentionYearsAsync(tableName) ?? 3;

                var cutoffDate = DateTime.Now.AddYears(-retentionYears);

                var oldSalaries = await _PayRoll_DL.GetOldEmployeeSalaryAsync(cutoffDate);

                if (oldSalaries == null || !oldSalaries.Any())
                {
                    Console.WriteLine("No records found to archive.");
                    return;
                }

                var historyData = oldSalaries.Select(x => new Hist_Salary
                {
                    SalaryID = x.SalaryID,
                    EmployeeId = x.EmployeeId,
                    UtilityFinancialYearId = x.UtilityFinancialYearId,
                    Month = x.Month,
                    SalaryYear = x.SalaryYear,
                    MonthlySalaryAmount = x.MonthlySalaryAmount,
                    MonthlySalaryDeduction = x.MonthlySalaryDeduction,
                    MonthlySalaryNetAmount = x.MonthlySalaryNetAmount,
                    TotalSalary = x.TotalSalary,
                    BranchId = x.BranchId,
                    EmployeeAttendanceId = x.EmployeeAttendanceId,
                    EmployeeBankDetailId = x.EmployeeBankDetailId,
                    MinimumWagesCategoryId = x.MinimumWagesCategoryId,
                    ArchivedOn = DateTime.Now
                }).ToList();

                await _PayRoll_DL.AddHistoryRecordsAsync(historyData);

                _PayRoll_DL.RemoveOldSalary(oldSalaries);

                await _PayRoll_DL.SaveChangesAsync();

                Console.WriteLine($"{historyData.Count} salary records archived successfully.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while archiving old salary records.", ex);
            }
        }


        public async Task ArchiveOldSalarydetailsAsync()
        {
            try
            {
                string tableName = "SalaryDetails";

                int retentionYears = await _employeeService_DL.GetRetentionYearsAsync(tableName) ?? 3;

                var cutoffDate = DateTime.Now.AddYears(-retentionYears);

                var oldSalaryDetails = await _PayRoll_DL.GetOldEmployeeSalarydetailAsync(cutoffDate);

                if (oldSalaryDetails == null || !oldSalaryDetails.Any())
                {
                    Console.WriteLine("No records found to archive.");
                    return;
                }

                var historyData = oldSalaryDetails.Select(x => new Hist_Salarydetails
                {
                    SalaryDetailId = Guid.NewGuid(), 
                    Amount = x.Amount,
                    SalaryID = x.SalaryID,
                    PayHeadId = x.PayHeadId,
                    EmployeeCtcDetailId = x.EmployeeCtcDetailId,
                    ArchivedOn = DateTime.Now
                }).ToList();

                await _PayRoll_DL.AddHistoryRecordsAsync(historyData);

                _PayRoll_DL.RemoveOldSalarydetails(oldSalaryDetails);

                await _PayRoll_DL.SaveChangesAsync();

                Console.WriteLine($"{historyData.Count} salary detail records archived successfully.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while archiving old salary detail records.", ex);
            }
        }




        public async Task<EmployeeCtcResponseDto> CreateMultipleEmployeeCtc(List<EmployeeCtcCommanDto> obj_EmployeeCtcCommanDtos)
        {
            if (obj_EmployeeCtcCommanDtos == null || obj_EmployeeCtcCommanDtos.Count == 0)
            {
                return new EmployeeCtcResponseDto
                {
                    IsSuccessfulEmployeeCtc = false,
                    Errors = new List<string> { "No CTC records provided" }
                };
            }
            var now = DateTime.UtcNow;
            var auditUser = "System"; // Set current user if available

            // Map DTOs to entities
            var employeeCtcs = _mapper.Map<List<EmployeeCtc>>(obj_EmployeeCtcCommanDtos.Select(dto => dto.employeeCtcRequestDto));

            // Set audit fields
            foreach (var ctc in employeeCtcs)
            {
                if (string.IsNullOrEmpty(ctc.CreatedBy))
                    ctc.CreatedBy = auditUser;
                if (string.IsNullOrEmpty(ctc.ModifiedBy))
                    ctc.ModifiedBy = auditUser;
                if (ctc.CreatedDate == default)
                    ctc.CreatedDate = now;
                if (ctc.ModifiedDate == default)
                    ctc.ModifiedDate = now;
                // Set status to active (1) for new CTCs
                ctc.Status = 1;
            }

            var employeeIds = employeeCtcs.Select(c => c.EmployeeId).Distinct().ToList();

            // Step 1: Batch fetch active existing CTCs to inactivate
            var existingCtcs = await _PayRoll_DL.GetActiveEmployeeCtcsByEmployeeIds(employeeIds);

            // Step 2: Bulk update these CTCs to inactive status
            if (existingCtcs.Any())
            {
                foreach (var ec in existingCtcs)
                {
                    ec.Status = 0;
                    if (string.IsNullOrEmpty(ec.ModifiedBy))
                        ec.ModifiedBy = auditUser;
                    ec.ModifiedDate = now;
                }
                await _PayRoll_DL.BulkInactiveEmployeeCtcs(existingCtcs);
            }

            // Step 3: Bulk insert new EmployeeCtc records
            var createdCtcs = await _PayRoll_DL.BulkCreateMultipleEmployeeCtc(employeeCtcs);

            // Step 4: Map and prepare EmployeeCtcDetail list
            var employeeCtcDetailsList = new List<EmployeeCtcDetail>();
            for (int i = 0; i < obj_EmployeeCtcCommanDtos.Count; i++)
            {
                var dto = obj_EmployeeCtcCommanDtos[i];
                var employeeCtc = createdCtcs[i];
                foreach (var detailDto in dto.employeeCtcDetailRequestDtos)
                {
                    var detail = _mapper.Map<EmployeeCtcDetail>(detailDto);
                    detail.EmployeeCtcId = employeeCtc.EmployeeCtcId;

                    // --- Audit fields for detail ---
                    if (string.IsNullOrEmpty(detail.CreatedBy))
                        detail.CreatedBy = auditUser;
                    if (string.IsNullOrEmpty(detail.ModifiedBy))
                        detail.ModifiedBy = auditUser;
                    if (detail.CreatedDate == default)
                        detail.CreatedDate = now;
                    if (detail.ModifiedDate == default)
                        detail.ModifiedDate = now;

                    employeeCtcDetailsList.Add(detail);
                }
            }

            // Step 5: Bulk insert EmployeeCtcDetails
            await _PayRoll_DL.BulkCreateEmployeeCtcDetails(employeeCtcDetailsList);

            return new EmployeeCtcResponseDto
            {
                IsSuccessfulEmployeeCtc = true,
                Errors = new List<string>()
            };
        }






        public async Task<EmployeeCtcResponseDto> EmployeeCtcUpdateComman(EmployeeCtcCommanDto employeeCtcCommanDto)
        {
            var employeeCtc = _mapper.Map<EmployeeCtc>(employeeCtcCommanDto.employeeCtcRequestDto);
            var employeeCtcDetailList = _mapper.Map<List<EmployeeCtcDetail>>(employeeCtcCommanDto.employeeCtcDetailRequestDtos);

            // Ensure Statutory Employer Contributions are calculated if Employee Contribution exists
            try 
            {
                var allPayHeads = _PayRoll_DL.PayHeadList();
                // Fetch Employee Specific Statutory Settings
                var pfSettings = await _PayRoll_DL.GetEmployeePfDetailByEmployeeId(employeeCtc.EmployeeId);
                var esiSettingsList = _PayRoll_DL.EmployeeEsiDetailsById(employeeCtc.EmployeeId);
                var esiSettings = esiSettingsList != null ? esiSettingsList.FirstOrDefault(x => x.Applicable) ?? esiSettingsList.FirstOrDefault() : null;

                if (allPayHeads != null && allPayHeads.Any())
                {
                    // --- PF SECTION ---
                    var pfEeHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Contains("PF_EE", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF-EE", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF - Employee", StringComparison.OrdinalIgnoreCase));
                    var pfEeDetail = employeeCtcDetailList.FirstOrDefault(d => pfEeHead != null && d.PayHeadId == pfEeHead.PayHeadId);

                    // Logic: If PF EE is present/positive
                    if (pfEeDetail != null && pfEeDetail.Value > 0)
                    {
                        var basicHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Equals("Basic", StringComparison.OrdinalIgnoreCase));
                        var pfErHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Equals("PF_ER", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF-ER", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF - Employer", StringComparison.OrdinalIgnoreCase));
                        var epsHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Contains("EPS", StringComparison.OrdinalIgnoreCase));
                        var adminHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Contains("Admin Charges", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF Admin", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("PF-Admin", StringComparison.OrdinalIgnoreCase));
                        var edliHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Contains("EDLI", StringComparison.OrdinalIgnoreCase));

                        decimal basicValue = 0;
                        var basicDetail = employeeCtcDetailList.FirstOrDefault(d => basicHead != null && d.PayHeadId == basicHead.PayHeadId);
                        
                        if (basicDetail != null) basicValue = basicDetail.Value;
                        else basicValue = pfEeDetail.Value / 0.12m;

                        
                        // 1. EPS 
                        decimal epsValue = 0;
                        if (epsHead != null)
                        {
                            // EPS Wage Ceiling
                            decimal epsWageLimit = 0;
                            if (decimal.TryParse(epsHead.MaxSalaryAmt, out decimal wLimit) && wLimit > 0) epsWageLimit = wLimit;
                            
                            // EPS Rate
                            decimal epsRate = 0;
                            if (epsHead.PayHeadDetails != null && epsHead.PayHeadDetails.Any())
                            {
                                 var detail = epsHead.PayHeadDetails.FirstOrDefault();
                                 if(detail != null && decimal.TryParse(detail.PayHeadValue, out decimal rate) && rate > 0) 
                                    epsRate = rate;
                            }

                            // EPS Cap Amount
                            decimal epsMaxAmount = 0;
                            if (decimal.TryParse(epsHead.PayHeadMaxAmount, out decimal maxAmt) && maxAmt > 0) epsMaxAmount = maxAmt;

                            decimal statutoryWageEps = (epsWageLimit > 0 && basicValue > epsWageLimit) ? epsWageLimit : basicValue;
                            epsValue = Math.Round(statutoryWageEps * (epsRate/100m));
                            if (epsMaxAmount > 0 && epsValue > epsMaxAmount) epsValue = epsMaxAmount;

                            var existingEps = employeeCtcDetailList.FirstOrDefault(d => d.PayHeadId == epsHead.PayHeadId);
                            if (existingEps != null)
                            {
                                if (existingEps.Value == 0) existingEps.Value = epsValue;
                                else epsValue = existingEps.Value;
                            }
                            else
                            {
                                employeeCtcDetailList.Add(new EmployeeCtcDetail 
                                { 
                                    EmployeeCtcDetailId = Guid.NewGuid(), 
                                    EmployeeCtcId = employeeCtc.EmployeeCtcId,
                                    PayHeadId = epsHead.PayHeadId, 
                                    Value = epsValue,
                                    Status = 1 
                                });
                            }
                        }
                        
                        // 2. PF_ER
                        if (pfErHead != null)
                        {
                            var existingPfEr = employeeCtcDetailList.FirstOrDefault(d => d.PayHeadId == pfErHead.PayHeadId);
                            if (existingPfEr == null || existingPfEr.Value == 0)
                            {
                                // PF Rate from PayHeadDetail
                                decimal pfRate = 0;
                                if (pfErHead.PayHeadDetails != null && pfErHead.PayHeadDetails.Any())
                                {
                                    var detail = pfErHead.PayHeadDetails.FirstOrDefault();
                                    if (detail != null && decimal.TryParse(detail.PayHeadValue, out decimal erRate) && erRate > 0) pfRate = erRate;
                                }

                                // PF Wage Ceiling (Check both fields as UI properties vary)
                                decimal pfLimit = 0; 
                                if (decimal.TryParse(pfErHead.MaxSalaryAmt, out decimal mLimit) && mLimit > 0) pfLimit = mLimit;
                                else if (decimal.TryParse(pfErHead.EligibilityMaxSalaryLimit, out decimal pflimitVal) && pflimitVal > 0) pfLimit = pflimitVal;
                                
                                decimal pfWage = basicValue;
                                bool isFullPf = false;
                                if (pfSettings != null && !string.IsNullOrEmpty(pfSettings.EmployerContributionCalculate))
                                {
                                     if (pfSettings.EmployerContributionCalculate.Contains("Full", StringComparison.OrdinalIgnoreCase)) isFullPf = true;
                                }

                                if (!isFullPf && pfLimit > 0 && basicValue > pfLimit) pfWage = pfLimit;

                                decimal totalPf = Math.Round(pfWage * (pfRate/100m));
                                decimal pfErValue = totalPf - epsValue;
                                 if (pfErValue < 0) pfErValue = 0;

                                 if (existingPfEr != null) existingPfEr.Value = pfErValue;
                                 else
                                 {
                                     employeeCtcDetailList.Add(new EmployeeCtcDetail 
                                     { 
                                         EmployeeCtcDetailId = Guid.NewGuid(),
                                         EmployeeCtcId = employeeCtc.EmployeeCtcId, 
                                         PayHeadId = pfErHead.PayHeadId, 
                                         Value = pfErValue,
                                         Status = 1 
                                     });
                                 }
                            }
                        }

                        // 3. Admin Charges
                        if (adminHead != null)
                        {
                            var existingAdmin = employeeCtcDetailList.FirstOrDefault(d => d.PayHeadId == adminHead.PayHeadId);
                            if (existingAdmin == null || existingAdmin.Value == 0)
                            {
                                decimal adminRate = 0;
                                if (adminHead.PayHeadDetails != null && adminHead.PayHeadDetails.Any())
                                {
                                    var detail = adminHead.PayHeadDetails.FirstOrDefault();
                                    if (detail != null && decimal.TryParse(detail.PayHeadValue, out decimal adRate) && adRate > 0) adminRate = adRate;
                                }
                                
                                // Admin usually follows EPS wage limit
                                decimal epsWageLimitVal = 0;
                                if (epsHead != null && decimal.TryParse(epsHead.MaxSalaryAmt, out decimal wLimit) && wLimit > 0) epsWageLimitVal = wLimit;
                                decimal statutoryWageAdmin = (epsWageLimitVal > 0 && basicValue > epsWageLimitVal) ? epsWageLimitVal : basicValue;

                                decimal adminValue = Math.Round(statutoryWageAdmin * (adminRate/100m)); 
                                 if (existingAdmin != null) existingAdmin.Value = adminValue;
                                 else
                                 {
                                     employeeCtcDetailList.Add(new EmployeeCtcDetail 
                                     { 
                                         EmployeeCtcDetailId = Guid.NewGuid(), 
                                         EmployeeCtcId = employeeCtc.EmployeeCtcId, 
                                         PayHeadId = adminHead.PayHeadId, 
                                         Value = adminValue,
                                         Status = 1 
                                     });
                                 }
                            }
                        }

                        // 4. EDLI
                        if (edliHead != null)
                        {
                            var existingEdli = employeeCtcDetailList.FirstOrDefault(d => d.PayHeadId == edliHead.PayHeadId);
                            if (existingEdli == null || existingEdli.Value == 0)
                            {
                                decimal edliRate = 0;
                                if (edliHead.PayHeadDetails != null && edliHead.PayHeadDetails.Any())
                                {
                                    var detail = edliHead.PayHeadDetails.FirstOrDefault();
                                    if (detail != null && decimal.TryParse(detail.PayHeadValue, out decimal edRate) && edRate > 0) edliRate = edRate;
                                }

                                // EDLI usually follows EPS wage limit
                                decimal epsWageLimitVal = 0;
                                if (epsHead != null && decimal.TryParse(epsHead.MaxSalaryAmt, out decimal wLimit) && wLimit > 0) epsWageLimitVal = wLimit;
                                decimal statutoryWageEdli = (epsWageLimitVal > 0 && basicValue > epsWageLimitVal) ? epsWageLimitVal : basicValue;

                                decimal edliValue = Math.Round(statutoryWageEdli * (edliRate/100m));
                                 if (existingEdli != null) existingEdli.Value = edliValue;
                                 else
                                 {
                                     employeeCtcDetailList.Add(new EmployeeCtcDetail 
                                     { 
                                         EmployeeCtcDetailId = Guid.NewGuid(), 
                                         EmployeeCtcId = employeeCtc.EmployeeCtcId, 
                                         PayHeadId = edliHead.PayHeadId, 
                                         Value = edliValue,
                                         Status = 1 
                                     });
                                 }
                            }
                        }
                    }

                    // --- ESI SECTION ---
                    var esiEeHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Contains("ESI_EE", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("ESI-EE", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("ESI - Employee", StringComparison.OrdinalIgnoreCase));
                    var esiEeDetail = employeeCtcDetailList.FirstOrDefault(d => esiEeHead != null && d.PayHeadId == esiEeHead.PayHeadId);

                    if (esiEeDetail != null && esiEeDetail.Value > 0)
                    {
                         var esiErHead = allPayHeads.FirstOrDefault(x => x.PayHeadName.Equals("ESI_ER", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("ESI-ER", StringComparison.OrdinalIgnoreCase) || x.PayHeadName.Contains("ESI - Employer", StringComparison.OrdinalIgnoreCase));
                         if (esiErHead != null)
                         {
                             var existingEsiEr = employeeCtcDetailList.FirstOrDefault(d => d.PayHeadId == esiErHead.PayHeadId);
                             if (existingEsiEr == null || existingEsiEr.Value == 0)
                             {
                                 decimal esiErRate = 0;
                                 if (esiErHead.PayHeadDetails != null && esiErHead.PayHeadDetails.Any())
                                 {
                                     var detail = esiErHead.PayHeadDetails.FirstOrDefault();
                                     if (detail != null && decimal.TryParse(detail.PayHeadValue, out decimal erRate) && erRate > 0) esiErRate = erRate;
                                 }

                                 decimal grossSalaryVal = 0;
                                 foreach(var detail in employeeCtcDetailList)
                                 {
                                     var head = allPayHeads.FirstOrDefault(h => h.PayHeadId == detail.PayHeadId);
                                     if (head != null && (string.Equals(head.PayHeadType, "Earnings", StringComparison.OrdinalIgnoreCase) || string.Equals(head.PayHeadType, "Earning", StringComparison.OrdinalIgnoreCase)))
                                     {
                                         grossSalaryVal += detail.Value;
                                     }
                                 }
                                 // ESI Ceiling logic
                                 if (decimal.TryParse(esiErHead.MaxSalaryAmt, out decimal esiLimit) && esiLimit > 0)
                                 {
                                     if (grossSalaryVal > esiLimit) grossSalaryVal = esiLimit;
                                 }

                                 decimal esiErValue = Math.Round(grossSalaryVal * (esiErRate/100m));
                                 if (existingEsiEr != null) existingEsiEr.Value = esiErValue;
                                 else
                                 {
                                     employeeCtcDetailList.Add(new EmployeeCtcDetail 
                                     { 
                                         EmployeeCtcDetailId = Guid.NewGuid(), 
                                         EmployeeCtcId = employeeCtc.EmployeeCtcId, 
                                         PayHeadId = esiErHead.PayHeadId, 
                                         Value = esiErValue,
                                         Status = 1 
                                     });
                                 }
                             }
                         }
                    }
                }
            } 
            catch (Exception ex)
            {
               _logger.LogError(ex, "Error calculating Statutory components in EmployeeCtcUpdateComman");
            }

            var resultsemployeeCtc = await _PayRoll_DL.EmployeeCtcUpdateComman(employeeCtc);
            foreach (var data in employeeCtcDetailList)
            {
                data.EmployeeCtcId = resultsemployeeCtc.EmployeeCtcId;
            }

            var resultesEmployeeCtcUpdateCommanlList = await _PayRoll_DL.EmployeeCtcDetailUpdateComman(employeeCtcDetailList);


            EmployeeCtcResponseDto employeeCtcResponseDto = new EmployeeCtcResponseDto();
            if (resultsemployeeCtc != null || resultesEmployeeCtcUpdateCommanlList != null)
            {
                employeeCtcResponseDto.IsSuccessfulEmployeeCtc = true;
            }
            else
            {
                employeeCtcResponseDto.Errors = new List<string>();
            }
            return employeeCtcResponseDto;
        }



        public async  Task<List<Audit_EmployeeCTC>> GetAuditemployeectcsAsync()
        {
            var data = await _PayRoll_DL.GetAuditemployeectcsAsync();
            return data;
        }


        public async Task<List<Audit_EmployeeCTC>> GetAudit_Audit_EmployeeCtcIdAsync(Guid id)
        {
            var data = await _PayRoll_DL.GetAudit_Audit_EmployeeCtcIdAsync(id);
            return data;
        }


        public async  Task<List<Audit_PayHeadTemplate>> GetAudit_PayHeadTemplatebyidAsync(Guid id)
        {
            var data = await _PayRoll_DL.GetAudit_PayHeadTemplatebyidAsync(id);
            return data;
        }


        public async  Task<List<Audit_PayHeadTemplateDetail>> GetAudit_PayHeadTemplatedetailsbyidAsync(Guid PayHeadTemplateDetailsId)
        {
            var data = await _PayRoll_DL.GetAudit_PayHeadTemplatedetailsbyidAsync(PayHeadTemplateDetailsId);
            return data;    
              
        }



        public async Task<List<Audit_EmployeeCtcDetail>> GetAudit_EmployeeCtcDetails()
        {
            var data = await _PayRoll_DL.GetAudit_EmployeeCtcDetails();
            return data;
        }


        public async  Task<List<Audit_EmployeeCtcDetail>> GetAudit_Audit_EmployeeCtcDetailIdAsync(Guid id)
        {
            var data = await _PayRoll_DL.GetAudit_Audit_EmployeeCtcDetailIdAsync(id);
            return data;
        }

        public async Task<List<EmployeeCtcFieldResponse>> EmployeeCtcCommanList(Guid? companyBranchId = null)
        {
            List<EmployeeCtc> Employeefromdb = await _PayRoll_DL.EmployeeCtcCommanList(companyBranchId);
            List<EmployeeCtcFieldResponse> employeeCtcFieldResponses = _mapper.Map<List<EmployeeCtcFieldResponse>>(Employeefromdb);

            foreach (var ctc in employeeCtcFieldResponses)
            {
                if (ctc.EmployeeCtcDetailFeildResponseDtos != null)
                {
                    ctc.EmployeeCtcDetailFeildResponseDtos = ctc.EmployeeCtcDetailFeildResponseDtos
                        .Where(d => d.PayHead != null &&
                                    !(string.Equals(d.PayHead.IsIncludeInCTC, "false", StringComparison.OrdinalIgnoreCase) ||
                                      string.Equals(d.PayHead.IsIncludeInCTC, "no", StringComparison.OrdinalIgnoreCase)))
                        .ToList();
                }
            }

            return employeeCtcFieldResponses;
        }



        public async Task<List<EmployeeCtcDto>> GetEmployeeCtcList(Guid? companyBranchId = null)
        {
            var entities = await _PayRoll_DL.EmployeeCtcCommanAllList(companyBranchId);

            var result = entities.Select(ctc => new EmployeeCtcDto
            {
                EmployeeCtcId = ctc.EmployeeCtcId,
                companyBranchId = ctc.EmployeeBasicDetail.CompanyBranchId,
                EmployeeCode = ctc.EmployeeBasicDetail.EmployeeCode,
                EmployeeName =
                    (ctc.EmployeeBasicDetail.EmployeeFirstName ?? "") + " " +
                    (ctc.EmployeeBasicDetail.EmployeeMiddleName ?? "") + " " +
                    (ctc.EmployeeBasicDetail.EmployeeLastName ?? ""),

                PayHeadTemplateId = ctc.PayHeadTemplate.PayHeadTemplateId,
                PayHeadTemplateName = ctc.PayHeadTemplate.PayHeadTemplateName,
                EffectiveDate = ctc.EffectiveDate,
                CtcAmount = ctc.CtcAmount,
                Status = ctc.Status
            }).ToList();
            return result;
        }




        public async Task<EmployeeCtcFieldResponse> EmployeeCtcCommanById(Guid EmployeeCtcById)
        {
            var employeerequest = await _PayRoll_DL.EmployeeCtcCommanById(EmployeeCtcById);
            EmployeeCtcFieldResponse employeeCtcFieldResponse = _mapper.Map<EmployeeCtcFieldResponse>(employeerequest);
            return employeeCtcFieldResponse;
        }



        public async Task<bool> DeleteEmployeeCtc(Guid GuidEmployeeId)
        {
            var EmployeeToDelete = await _PayRoll_DL.DeleteEmployeeCtc(GuidEmployeeId);
            return EmployeeToDelete != null;
        }

        //=============TDS================================
        public async Task<List<EmployeeCtc>> GetEmployeesWithTDSAsync(Guid? companyBranchId = null)
        {
            var result = await _PayRoll_DL.GetEmployeesWithTDSAsync(companyBranchId);
            return result;
        }


        public async Task<List<TDSSalaryResponseDto>> GetEmployeeSalaryByYear(Guid employeeId, Guid financialYearId)
        {
            var financialYear = _PayRoll_DL.GetFinancialYearById(financialYearId);

            if (financialYear == null)
            {
                throw new KeyNotFoundException($"FinancialYear with ID {financialYearId} not found.");
            }

            var yearMonthRange = _PayRoll_DL.GetYearMonthRange(financialYear.FinancialYearStarts, financialYear.FinancialYearEnds);

            List<TDSSalaryResponseDto> allSalaries = new List<TDSSalaryResponseDto>();

            foreach (var ym in yearMonthRange)
            {
                var salaries = await _PayRoll_DL.GetEmployeeDetailFixedSalary(employeeId, ym.Year, ym.Month);

                if (salaries != null && salaries.Count > 0)
                {
                    allSalaries.AddRange(salaries.Select(s => new TDSSalaryResponseDto
                    {
                        SalaryID = s.SalaryID,
                        Month = s.Month,
                        SalaryYear = s.SalaryYear,
                        EmployeeId = s.EmployeeId,
                        TDSAmmount= s.FixedBasicValue
                    }));
                }
            }

            return allSalaries;
        }



        public async Task<bool> UpdateEmployeeTdsAsync(List<UpdateEmployeeTdsDto> requestList)
        {
            if (requestList == null || !requestList.Any())
                throw new ArgumentNullException(nameof(requestList), "Request list cannot be null or empty.");

            var result = await _PayRoll_DL.UpdateEmployeeTds(requestList);

            if (result == null)
                throw new Exception("Failed to update Employee TDS details.");

            return result;
        }




        //public async Task<Guid?> APIEmployeeExists(string employeeCode)
        //{
        //    var employeeId = await _PayRoll_DL.APIEmployeeExists(employeeCode);
        //    return employeeId;
        //}

        //public async Task<List<EmployeeBasicShortViewDto>> GetEmployeesByBranchId(Guid branchId)
        //{
        //    return await _PayRoll_DL.GetEmployeesByBranchId(branchId);
        //}

        public async Task<List<string>> CheckEmployeesExistenceAsync(List<string> employeeCodes)
        {
            var existingCodes = await _PayRoll_DL.GetExistingEmployeeCodesAsync(employeeCodes);

            // Return only codes that are not in the DB
            var notMatched = employeeCodes
                .Where(code => !existingCodes.Contains(code, StringComparer.OrdinalIgnoreCase))
                .ToList();

            return notMatched;
        }



        public async Task<Guid?> EmployeeCTCExist(Guid employeeId)
        {
            var data = await _PayRoll_DL.EmployeeCTCExist(employeeId);
            return data;
        }



        public async Task<string> InactiveCurrentCTC(Guid employeeCtcId)
        {
            var result = await _PayRoll_DL.InactiveCurrentCTC(employeeCtcId);

            if (result)
            {
                return "CTC marked as inactive successfully.";
            }
            else
            {
                return "No active CTC found to mark as inactive.";
            }
        }


        public async Task<List<EmployeePayHeadDto>> GetBasicAndDAByEmployeeAsync(Guid employeeId)
        {
            var entities = await _PayRoll_DL.GetBasicAndDAByEmployeeAsync(employeeId);

            var dtos = entities.Select(x => new EmployeePayHeadDto
            {
                PayHeadName = x.PayHead.PayHeadName,
                Value = x.Value,
                Status = x.Status,
                EmployeeId = x.EmployeeCtc.EmployeeId
            }).ToList();

            return dtos;
        }




    }
}
