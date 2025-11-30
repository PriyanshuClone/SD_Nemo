using AutoMapper;
using Microsoft.Extensions.Logging;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System.Text.Json;

namespace SD.Nemo.BAL.Service
{
    public class PayRollNew_BL : IPayRollNew_BL
    {

        private readonly IPayHeadGroup_DL _PayHeadGroup_DL;
        private readonly IPayHeadGroupMapping_DL _PayHeadGroupMapping_DL;
        private readonly IMapper _mapper;
        private readonly IPayHead_DL _PayHead_DL;
        private readonly IPayHeadDetail_DL _PayHeadDetail_DL;
        private readonly IPayHeadCalculation_DL _PayHeadCalculation_DL;
        private readonly ILogger<PayRollNew_BL> _logger;

        public PayRollNew_BL(IMapper mapper, IPayHeadGroup_DL PayHeadGroup_DL, IPayHeadGroupMapping_DL PayHeadGroupMapping_DL, IPayHead_DL payHead_DL, IPayHeadDetail_DL payHeadDetail_DL, IPayHeadCalculation_DL payHeadCalculation_DL, ILogger<PayRollNew_BL> logger)
        {
            _mapper = mapper;
            _PayHeadGroup_DL = PayHeadGroup_DL;
            _PayHeadGroupMapping_DL = PayHeadGroupMapping_DL;
            _PayHead_DL = payHead_DL;
            _PayHeadDetail_DL = payHeadDetail_DL;
            _PayHeadCalculation_DL = payHeadCalculation_DL;
            _logger = logger;
        }




        //new create payhead Comman Code .............................x...................................x....................................x........................................x
        //public async Task<PayHeadResponseDto> CreatePayHeadCommon(PayHeadCommonDto obj_PayHeadCommanDto)
        //{
        //    var payHead = _mapper.Map<PayHead>(obj_PayHeadCommanDto.payHeadDto);
        //    var payHeadDetailList = _mapper.Map<List<PayHeadDetail>>(obj_PayHeadCommanDto.payHeadDetailDto);

        //    var resultsPayHead = await _PayHead_DL.CreatePayHeadCommon(payHead);
        //    var resultsPayHeaddetail = await _PayHeadDetail_DL.CreatePayHeadCommon(payHeadDetailList);

        //    foreach (var data in obj_PayHeadCommanDto.payHeadDetailDto)
        //    {
        //        var payHeadCalculation = data.payHeadCalculationDtos;
        //        var payHeadCalculationList = _mapper.Map<List<PayHeadCalculation>>(payHeadCalculation);


        //        var resultDetail = resultsPayHeaddetail
        //            .FirstOrDefault(x => x.PayHeadDetailId == data.PayHeadDetailId);

        //        foreach (var DataPayHeadCalculation in payHeadCalculationList)
        //        {

        //            if (resultDetail != null)
        //            {
        //                DataPayHeadCalculation.PayHeadDetailId = resultDetail.PayHeadDetailId;
        //            }


        //        }

        //        var resultesPayHeadCalculationList = await _PayHeadCalculation_DL.CreatePayHeadCommon(payHeadCalculationList);
        //    }

        //    PayHeadResponseDto payHeadResponseDto = new PayHeadResponseDto();
        //    if (resultsPayHead != null)
        //    {
        //        payHeadResponseDto.IsSuccessfulPayHead = true;
        //    }
        //    else
        //    {
        //        payHeadResponseDto.Errors = new List<string>();
        //    }
        //    return payHeadResponseDto;
        //}
        //furry payheadSlabMapping Code ...................x.............................x................................x...............................x

        // public async Task CreatePayHeadCommon(PayHeadCommonDto payHeadDto)
        public async Task<PayHeadResponseDto> CreatePayHeadCommon(PayHeadCommonDto payHeadDto)
        {
            // Map PayHeadDto to PayHead entity
            var payHead = _mapper.Map<PayHead>(payHeadDto.payHeadDto);

            // Add PayHead to repository
            var resultsPayHead = await _PayHead_DL.CreatePayHeadCommon(payHead);

            // Process PayHeadDetails
            foreach (var detailDto in payHeadDto.payHeadDetailDto)
            {
                var payHeadDetail = _mapper.Map<PayHeadDetail>(detailDto);
                payHeadDetail.PayHeadId = payHead.PayHeadId;

                // Add PayHeadDetail to repository
                await _PayHeadDetail_DL.CreatePayHeadDetail(payHeadDetail);

                // Process PayHeadSlabs
                if (detailDto.CalculationType == "Range")
                {

                    foreach (var slabDto in detailDto.payHeadSlabDtos)
                    {
                        var payHeadSlab = _mapper.Map<PayHeadSlab>(slabDto);
                        payHeadSlab.PayHeadDetailId = payHeadDetail.PayHeadDetailId;

                        // Add PayHeadSlab to repository
                        await _PayHeadDetail_DL.CreatePayHeadSlab(payHeadSlab);

                        // Process PayHeadSlabMappings
                        if (payHeadSlab.SlabCalculationType == "Percent")
                        {
                            foreach (var mappingDto in slabDto.PayHeadSlabMappingDtos)
                            {
                                var payHeadSlabMapping = _mapper.Map<PayHeadSlabMapping>(mappingDto);
                                payHeadSlabMapping.PayHeadSlabId = payHeadSlab.PayHeadSlabId;

                                // Add PayHeadSlabMapping to repository
                                await _PayHeadDetail_DL.CreatePayHeadSlabMapping(payHeadSlabMapping);
                            }
                        }
                    }
                }

                // Process PayHeadCalculations
                foreach (var calculationDto in detailDto.payHeadCalculationDtos)
                {
                    var payHeadCalculation = _mapper.Map<PayHeadCalculation>(calculationDto);
                    payHeadCalculation.PayHeadDetailId = payHeadDetail.PayHeadDetailId;

                    // Add PayHeadCalculation to repository
                    await _PayHeadCalculation_DL.CreatePayHeadCalculation(payHeadCalculation);
                }
            }

            // Save all changes
            PayHeadResponseDto payHeadResponseDto = new PayHeadResponseDto();
            if (resultsPayHead != null)
            {
                payHeadResponseDto.IsSuccessfulPayHead = true;
            }
            else
            {
                payHeadResponseDto.Errors = new List<string>();
            }
            return payHeadResponseDto;


        }







        //new payheadSlabMapping Code ...................x.............................x................................x...............................x

        //public async Task<PayHeadResponseDto> CreatePayHeadCommon(PayHeadCommonDto obj_PayHeadCommanDto)
        //{
        //    // Map PayHead and PayHeadDetail DTOs to entities
        //    var payHead = _mapper.Map<PayHead>(obj_PayHeadCommanDto.payHeadDto);
        //    var payHeadDetailList = _mapper.Map<List<PayHeadDetail>>(obj_PayHeadCommanDto.payHeadDetailDto);

        //    // Create PayHead
        //    var resultsPayHead = await _PayHead_DL.CreatePayHeadCommon(payHead);

        //    // Create PayHeadDetails
        //    var resultsPayHeaddetail = await _PayHeadDetail_DL.CreatePayHeadCommon(payHeadDetailList);

        //    foreach (var data in obj_PayHeadCommanDto.payHeadDetailDto)
        //    {
        //        var payHeadCalculation = data.payHeadCalculationDtos;
        //        var payHeadCalculationList = _mapper.Map<List<PayHeadCalculation>>(payHeadCalculation);

        //        // Map PayHeadDetailId for calculations
        //        var resultDetail = resultsPayHeaddetail
        //            .FirstOrDefault(x => x.PayHeadDetailId == data.PayHeadDetailId);

        //        foreach (var DataPayHeadCalculation in payHeadCalculationList)
        //        {
        //            if (resultDetail != null)
        //            {
        //                DataPayHeadCalculation.PayHeadDetailId = resultDetail.PayHeadDetailId;
        //            }
        //        }

        //        // Handle PayHeadSlab and PayHeadSlabMapping based on CalculationType
        //        if (data.CalculationType == "Range")
        //        {
        //            var payHeadSlabList = _mapper.Map<List<PayHeadSlab>>(data.payHeadSlabDtos);
        //            var payHeadSlabMappingList = new List<PayHeadSlabMapping>();

        //            foreach (var payHeadSlab in payHeadSlabList)
        //            {
        //                if (resultDetail != null)
        //                {
        //                    payHeadSlab.PayHeadDetailId = resultDetail.PayHeadDetailId;
        //                }

        //                // Create PayHeadSlabMapping if SlabCalculationType is "Range"
        //                if (payHeadSlab.SlabCalculationType == "Percent")
        //                {
        //                    foreach (var slabMappingDto in data.payHeadSlabDtos
        //                                               .Where(dto => dto.SlabCalculationType == "Percent")
        //                                               .SelectMany(dto => dto.PayHeadSlabMappingDtos))

        //                    {
        //                        var slabMappingEntity = _mapper.Map<PayHeadSlabMapping>(slabMappingDto);
        //                        slabMappingEntity.PayHeadSlabId = payHeadSlab.PayHeadSlabId; // Assign the current PayHeadSlabId
        //                        payHeadSlabMappingList.Add(slabMappingEntity);
        //                    }
        //                }
        //            }

        //            // Save PayHeadSlabs
        //            await _PayHeadDetail_DL.CreatePayHeadCommon(payHeadSlabList);

        //            // Save PayHeadSlabMappings if any
        //            if (payHeadSlabMappingList.Any())
        //            {
        //                await _PayHeadDetail_DL.CreatePayHeadCommon(payHeadSlabMappingList);
        //            }
        //        }

        //        // Save PayHeadCalculations
        //        await _PayHeadCalculation_DL.CreatePayHeadCommon(payHeadCalculationList);
        //    }

        //    PayHeadResponseDto payHeadResponseDto = new PayHeadResponseDto();
        //    if (resultsPayHead != null)
        //    {
        //        payHeadResponseDto.IsSuccessfulPayHead = true;
        //    }
        //    else
        //    {
        //        payHeadResponseDto.Errors = new List<string>();
        //    }
        //    return payHeadResponseDto;
        //}



        //slab Mapping update .....................x.......................x....................x...........................x.............................x.....................x

        public async Task<PayHeadResponseDto> PayHeadCommanUpdate(PayHeadCommonDto obj_PayHeadCommanDto)
        {
            var payHead = _mapper.Map<PayHead>(obj_PayHeadCommanDto.payHeadDto);
            var resultsPayHead = await _PayHead_DL.PayHeadCommanUpdate(payHead);
            var PayheadId = resultsPayHead.PayHeadId;

            // Get existing details from the database
            List<PayHeadDetail> PayHeadDetailfromdb = _PayHeadDetail_DL.PayHeadDetailList(PayheadId);

            foreach (var dataDetail in obj_PayHeadCommanDto.payHeadDetailDto)
            {
                var payHeadDetailList = _mapper.Map<PayHeadDetail>(dataDetail);
                List<Guid> result = PayHeadDetailfromdb.Select(x => x.PayHeadDetailId).ToList();
                Guid IDFORmatch = dataDetail.PayHeadDetailId;

                if (dataDetail.PayHeadDetailId == Guid.Empty || !result.Contains(IDFORmatch))
                {
                    // Insert new detail
                    dataDetail.PayHeadId = PayheadId;
                    var resultsPayHeadDetail = await _PayHeadDetail_DL.CreatePayHeadOnUpdate(payHeadDetailList);

                    // Insert calculation
                    foreach (var DataPayHeadCalculation in dataDetail.payHeadCalculationDtos)
                    {
                        var payHeadCalculationList = _mapper.Map<PayHeadCalculation>(DataPayHeadCalculation);
                        DataPayHeadCalculation.PayHeadDetailId = resultsPayHeadDetail.PayHeadDetailId;
                        await _PayHeadCalculation_DL.CreatePayHeadOnUpdate(payHeadCalculationList);
                    }

                    // Insert slabs if CalculationType is "Range"
                    if (dataDetail.CalculationType == "Range")
                    {
                        foreach (var payHeadSlabDto in dataDetail.payHeadSlabDtos)
                        {
                            var payHeadSlabEntity = _mapper.Map<PayHeadSlab>(payHeadSlabDto);
                            payHeadSlabEntity.PayHeadDetailId = resultsPayHeadDetail.PayHeadDetailId;
                            var resultslab = await _PayHeadDetail_DL.CreatePayHeadOnUpdate(payHeadSlabEntity);

                            // Insert slab mappings if SlabCalculationType is "Range"
                            if (payHeadSlabDto.SlabCalculationType == "Percent")
                            {
                                foreach (var slabMappingDto in payHeadSlabDto.PayHeadSlabMappingDtos)
                                {
                                    var payHeadSlabMappingEntity = _mapper.Map<PayHeadSlabMapping>(slabMappingDto);
                                    payHeadSlabMappingEntity.PayHeadSlabId = resultslab.PayHeadSlabId;
                                    await _PayHeadDetail_DL.CreatePayHeadOnUpdate(payHeadSlabMappingEntity);
                                }
                            }
                        }
                    }
                }
                else
                {
                    // Update existing Detail
                    var existingDetail = PayHeadDetailfromdb.FirstOrDefault(x => x.PayHeadDetailId == dataDetail.PayHeadDetailId);
                    if (existingDetail != null)
                    {
                        dataDetail.PayHeadId = PayheadId;
                        _mapper.Map(dataDetail, existingDetail); // Map changes to the existing entity
                        await _PayHeadDetail_DL.PayHeadCommanUpdate(existingDetail);

                        // Update or insert calculation
                        foreach (var DataPayHeadCalculation in dataDetail.payHeadCalculationDtos)
                        {
                            var payHeadCalculationList = _mapper.Map<PayHeadCalculation>(DataPayHeadCalculation);
                            DataPayHeadCalculation.PayHeadDetailId = existingDetail.PayHeadDetailId;

                            if (DataPayHeadCalculation.PayHeadCalculationId == Guid.Empty)
                            {
                                await _PayHeadCalculation_DL.CreatePayHeadOnUpdate(payHeadCalculationList);
                            }
                            else
                            {
                                await _PayHeadCalculation_DL.PayHeadCommanUpdate(payHeadCalculationList);
                            }
                        }

                        // Handle slabs update or creation only if CalculationType is "Range"
                        if (dataDetail.CalculationType == "Range")
                        {
                            var existingSlabs = _PayHeadDetail_DL.GetSlabsByDetailId(existingDetail.PayHeadDetailId).ToList();

                            foreach (var payHeadSlabDto in dataDetail.payHeadSlabDtos)
                            {
                                var payHeadSlabEntity = _mapper.Map<PayHeadSlab>(payHeadSlabDto);
                                payHeadSlabEntity.PayHeadDetailId = existingDetail.PayHeadDetailId;


                                if (payHeadSlabDto.PayHeadSlabId == Guid.Empty || !existingSlabs.Any(s => s.PayHeadSlabId == payHeadSlabDto.PayHeadSlabId))
                                {
                                    await _PayHeadDetail_DL.CreatePayHeadOnUpdate(payHeadSlabEntity);
                                }
                                else
                                {
                                    var slabToUpdate = existingSlabs.FirstOrDefault(s => s.PayHeadSlabId == payHeadSlabDto.PayHeadSlabId);
                                    if (slabToUpdate != null)
                                    {
                                        var SlabDataToUpdate = _mapper.Map(payHeadSlabEntity, slabToUpdate);
                                        SlabDataToUpdate.PayHeadDetailId = existingDetail.PayHeadDetailId;

                                        await _PayHeadDetail_DL.PayHeadSlabUpdate(SlabDataToUpdate);
                                    }
                                }
                                var slabToMappingUpdate = existingSlabs.FirstOrDefault(s => s.PayHeadSlabId == payHeadSlabDto.PayHeadSlabId);

                                if (slabToMappingUpdate != null)
                                {

                                    // Handle slab mappings update or creation only if SlabCalculationType is "Range"
                                    if (payHeadSlabDto.SlabCalculationType == "Percent")
                                    {
                                        var existingMappings = _PayHeadDetail_DL.GetSlabMappingsBySlabId(slabToMappingUpdate.PayHeadSlabId).ToList();
                                        foreach (var slabMappingDto in payHeadSlabDto.PayHeadSlabMappingDtos)
                                        {
                                            var payHeadSlabMappingEntity = _mapper.Map<PayHeadSlabMapping>(slabMappingDto);
                                            payHeadSlabMappingEntity.PayHeadSlabId = slabToMappingUpdate.PayHeadSlabId;

                                            if (slabMappingDto.PayHeadSlabMappingId == Guid.Empty || !existingMappings.Any(m => m.PayHeadSlabMappingId == slabMappingDto.PayHeadSlabMappingId))
                                            {
                                                await _PayHeadDetail_DL.CreatePayHeadOnUpdate(payHeadSlabMappingEntity);
                                            }
                                            else
                                            {
                                                var mappingToUpdate = existingMappings.FirstOrDefault(m => m.PayHeadSlabMappingId == slabMappingDto.PayHeadSlabMappingId);
                                                if (mappingToUpdate != null)
                                                {
                                                    var MappingDataToUpdate = _mapper.Map(payHeadSlabMappingEntity, mappingToUpdate);
                                                    MappingDataToUpdate.PayHeadSlabId = payHeadSlabDto.PayHeadSlabId;

                                                    await _PayHeadDetail_DL.PayHeadSlabMappingUpdate(MappingDataToUpdate);
                                                }
                                            }
                                        }

                                        // Delete mappings not present in the request
                                        foreach (var existingMapping in existingMappings)
                                        {
                                            if (!payHeadSlabDto.PayHeadSlabMappingDtos.Any(m => m.PayHeadSlabMappingId == existingMapping.PayHeadSlabMappingId))
                                            {
                                                await _PayHeadDetail_DL.DeletePayHeadSlabMapping(existingMapping.PayHeadSlabMappingId);
                                            }
                                        }
                                    }
                                }
                            }

                            // Delete slabs not present in the request
                            foreach (var existingSlab in existingSlabs)
                            {
                                if (!dataDetail.payHeadSlabDtos.Any(s => s.PayHeadSlabId == existingSlab.PayHeadSlabId))
                                {
                                    await _PayHeadDetail_DL.DeletePayHeadSlab(existingSlab.PayHeadSlabId);
                                }
                            }
                        }
                    }
                }
            }

            // Delete details and calculations not present in the request
            foreach (var PayHeadDetailData in PayHeadDetailfromdb)
            {
                if (!obj_PayHeadCommanDto.payHeadDetailDto.Any(m => m.PayHeadDetailId == PayHeadDetailData.PayHeadDetailId))
                {
                    await _PayHeadDetail_DL.DeletePayHeadDetail(PayHeadDetailData.PayHeadDetailId);
                }
            }

            PayHeadResponseDto payHeadResponseDto = new PayHeadResponseDto
            {
                IsSuccessfulPayHead = resultsPayHead != null,
                Errors = resultsPayHead == null ? new List<string>() : null
            };

            return payHeadResponseDto;
        }




        /// end new slabmapping payheadcommanuodate...................x.........................................x...........................................x.................................x


        //previous code ...................................................x..........................................................................x

        //public async Task<PayHeadResponseDto> PayHeadCommanUpdate(PayHeadCommonDto obj_PayHeadCommanDto)
        //{
        //    var payHead = _mapper.Map<PayHead>(obj_PayHeadCommanDto.payHeadDto);
        //    var resultsPayHead = await _PayHead_DL.PayHeadCommanUpdate(payHead);

        //    var PayheadId = resultsPayHead.PayHeadId;

        //    // Get existing detail  from the database
        //    List<PayHeadDetail> PayHeadDetailfromdb = _PayHeadDetail_DL.PayHeadDetailList(PayheadId);

        //    foreach (var dataDetail in obj_PayHeadCommanDto.payHeadDetailDto)
        //    {
        //        var payHeadDetailList = _mapper.Map<PayHeadDetail>(dataDetail);
        //        List<Guid> result = PayHeadDetailfromdb.Select(x => x.PayHeadDetailId).ToList();
        //        Guid IDFORmatch = dataDetail.PayHeadDetailId;

        //        if (dataDetail.PayHeadDetailId == Guid.Empty || !result.Contains(IDFORmatch))
        //        {
        //            // Insert new detail
        //            dataDetail.PayHeadId = PayheadId;
        //            var resultsPayHeadDetail = await _PayHeadDetail_DL.CreatePayHeadOnUpdate(payHeadDetailList);



        //            // Insert calculation
        //            foreach (var DataPayHeadCalculation in dataDetail.payHeadCalculationDtos)
        //            {
        //                var payHeadCalculationList = _mapper.Map<PayHeadCalculation>(DataPayHeadCalculation);


        //                DataPayHeadCalculation.PayHeadDetailId = resultsPayHeadDetail.PayHeadDetailId;


        //                var resultPayHeadCalculation = await _PayHeadCalculation_DL.CreatePayHeadOnUpdate(payHeadCalculationList);

        //                // Insert PayHeadSlabs
        //               

        //            }
        //        }
        //        else
        //        {
        //            // Update existing Detail
        //            var existingMapping = PayHeadDetailfromdb.FirstOrDefault(x => x.PayHeadDetailId == dataDetail.PayHeadDetailId);
        //            if (existingMapping != null)
        //            {

        //                dataDetail.PayHeadId = PayheadId;

        //                _mapper.Map(dataDetail, existingMapping); // Map changes to the existing entity
        //                await _PayHeadDetail_DL.PayHeadCommanUpdate(existingMapping);


        //                // Update or insert calculation
        //                foreach (var DataPayHeadCalculation in dataDetail.payHeadCalculationDtos)
        //                {
        //                    var payHeadCalculationList = _mapper.Map<PayHeadCalculation>(DataPayHeadCalculation);


        //                    DataPayHeadCalculation.PayHeadDetailId = existingMapping.PayHeadDetailId;

        //                    if (DataPayHeadCalculation.PayHeadCalculationId == Guid.Empty)
        //                    {
        //                        var resultPayHeadCalculation = await _PayHeadCalculation_DL.CreatePayHeadOnUpdate(payHeadCalculationList);

        //                       

        //                    }
        //                    else
        //                    {
        //                        await _PayHeadCalculation_DL.PayHeadCommanUpdate(payHeadCalculationList);
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    // Delete detail and calculation not present in the request
        //    foreach (var PayHeadDetailData in PayHeadDetailfromdb)
        //    {
        //        if (!obj_PayHeadCommanDto.payHeadDetailDto.Any(m => m.PayHeadDetailId == PayHeadDetailData.PayHeadDetailId))
        //        {
        //            await _PayHeadDetail_DL.DeletePayHeadDetail(PayHeadDetailData.PayHeadDetailId);
        //        }
        //    }

        //    PayHeadResponseDto payHeadResponseDto = new PayHeadResponseDto
        //    {
        //        IsSuccessfulPayHead = resultsPayHead != null,
        //        Errors = resultsPayHead == null ? new List<string>() : null
        //    };

        //    return payHeadResponseDto;
        //}


        //new code end ...................................................x..........................................................................x





        public async Task<List<PayHeadFieldResponseList>> PayHeadCommanById(Guid guidPayHeadId)
        {
            _logger.LogInformation(" PayHeadCommanById in BAL start here with Request{Guid}", guidPayHeadId);
            List<PayHead> payheadrequest = await _PayHead_DL.PayHeadCommanById(guidPayHeadId);
            List<PayHeadFieldResponseList> payHeadFieldResponse = _mapper.Map<List<PayHeadFieldResponseList>>(payheadrequest);
            _logger.LogInformation("PayHeadCommanById in BAL end here with Response: {Response}", JsonSerializer.Serialize(payHeadFieldResponse));
            return payHeadFieldResponse;
        }




        ///payheadgroupcomman..................x...................................x..........................................x.....................................x


        public async Task<PayHeadGroupResponse> CreatePayheadGroupComman(PayHeadGroupCommanDto obj_PayHeadGroupCommanDto)
        {
            var payHeadGroup = _mapper.Map<PayHeadGroup>(obj_PayHeadGroupCommanDto);
            var payHeadGroupMapping = _mapper.Map<PayHeadGroupMapping>(obj_PayHeadGroupCommanDto);


            var resultpayHeadGroup = await _PayHeadGroup_DL.CreatePayheadGroupComman(payHeadGroup);
            payHeadGroupMapping.PayHeadGroupId = resultpayHeadGroup.PayHeadGroupId;
            var resultspayHeadGroupMapping = await _PayHeadGroupMapping_DL.CreatePayheadGroupComman(payHeadGroupMapping);


            PayHeadGroupResponse payHeadGroupResponse = new PayHeadGroupResponse();
            if (resultpayHeadGroup != null || resultspayHeadGroupMapping != null)
            {
                payHeadGroupResponse.IsSuccessfulPayHeadGroup = true;
            }
            else
            {
                payHeadGroupResponse.Errors = new List<string>();
            }
            return payHeadGroupResponse;

        }


        //ESI....................................x....................................................x..................................................x............................x
        public async Task<ProfessionalTaxResponse> CreateESICalculationMonthLimit(ESICalculationMonthLimitDto eSICalculationMonthLimitDto)
        {
            var model = _mapper.Map<ESICalculationMonthLimit>(eSICalculationMonthLimitDto);
            var result = await _PayHead_DL.CreateESICalculationMonthLimit(model);

            var response = new ProfessionalTaxResponse();
            if (result != null)
            {
                response.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                response.Errors = new List<string>();
            }
            return response;
        }

        public List<ESICalculationMonthLimitDto> ESICalculationMonthLimitList()
        {
            var data = _PayHead_DL.ESICalculationMonthLimitList();
            return _mapper.Map<List<ESICalculationMonthLimitDto>>(data);
        }

        public async Task<ESICalculationMonthLimitDto> ESICalculationMonthLimitListById(Guid ESICalculationMonthLimitID)
        {
            var entity = await _PayHead_DL.ESICalculationMonthLimitListById(ESICalculationMonthLimitID);
            return _mapper.Map<ESICalculationMonthLimitDto>(entity);
        }

        public async Task<ProfessionalTaxResponse> ESICalculationMonthLimitUpdate(ESICalculationMonthLimitDto eSICalculationMonthLimitDto)
        {
            var entity = _mapper.Map<ESICalculationMonthLimit>(eSICalculationMonthLimitDto);
            var result = await _PayHead_DL.ESICalculationMonthLimitUpdate(entity);

            var response = new ProfessionalTaxResponse();
            if (result != null)
            {
                response.IsSuccessfulProfessionalTax = true;
            }
            else
            {
                response.Errors = new List<string>();
            }
            return response;
        }





    }
}
