using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public PayRollNew_BL(IMapper mapper, IPayHeadGroup_DL PayHeadGroup_DL, IPayHeadGroupMapping_DL PayHeadGroupMapping_DL, IPayHead_DL payHead_DL, IPayHeadDetail_DL payHeadDetail_DL, IPayHeadCalculation_DL payHeadCalculation_DL)
        {
            _mapper = mapper;
            _PayHeadGroup_DL = PayHeadGroup_DL;
            _PayHeadGroupMapping_DL = PayHeadGroupMapping_DL;
            _PayHead_DL = payHead_DL;
            _PayHeadDetail_DL = payHeadDetail_DL;
            _PayHeadCalculation_DL = payHeadCalculation_DL;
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

        //payheadSlab New Comman Code to Create  ...................x.......................x........................x....................x.......................x

        //public async Task<PayHeadResponseDto> CreatePayHeadCommon(PayHeadCommonDto obj_PayHeadCommanDto)
        //{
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

        //        // Check if CalculationType is "Range"
        //        if (data.CalculationType == "Range")
        //        {
        //            var payHeadSlabList = _mapper.Map<List<PayHeadSlab>>(data.payHeadSlabDtos);

        //            foreach (var payHeadSlab in payHeadSlabList)
        //            {
        //                if (resultDetail != null)
        //                {
        //                    payHeadSlab.PayHeadDetailId = resultDetail.PayHeadDetailId;
        //                }
        //            }

        //            // Save PayHeadSlabs
        //            await _PayHeadDetail_DL.CreatePayHeadCommon(payHeadSlabList);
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

        //new payheadSlabMapping Code ...................x.............................x................................x...............................x

        public async Task<PayHeadResponseDto> CreatePayHeadCommon(PayHeadCommonDto obj_PayHeadCommanDto)
        {
            // Map PayHead and PayHeadDetail DTOs to entities
            var payHead = _mapper.Map<PayHead>(obj_PayHeadCommanDto.payHeadDto);
            var payHeadDetailList = _mapper.Map<List<PayHeadDetail>>(obj_PayHeadCommanDto.payHeadDetailDto);

            // Create PayHead
            var resultsPayHead = await _PayHead_DL.CreatePayHeadCommon(payHead);

            // Create PayHeadDetails
            var resultsPayHeaddetail = await _PayHeadDetail_DL.CreatePayHeadCommon(payHeadDetailList);

            foreach (var data in obj_PayHeadCommanDto.payHeadDetailDto)
            {
                var payHeadCalculation = data.payHeadCalculationDtos;
                var payHeadCalculationList = _mapper.Map<List<PayHeadCalculation>>(payHeadCalculation);

                // Map PayHeadDetailId for calculations
                var resultDetail = resultsPayHeaddetail
                    .FirstOrDefault(x => x.PayHeadDetailId == data.PayHeadDetailId);

                foreach (var DataPayHeadCalculation in payHeadCalculationList)
                {
                    if (resultDetail != null)
                    {
                        DataPayHeadCalculation.PayHeadDetailId = resultDetail.PayHeadDetailId;
                    }
                }

                // Handle PayHeadSlab and PayHeadSlabMapping based on CalculationType
                if (data.CalculationType == "Range")
                {
                    var payHeadSlabList = _mapper.Map<List<PayHeadSlab>>(data.payHeadSlabDtos);
                    var payHeadSlabMappingList = new List<PayHeadSlabMapping>();

                    foreach (var payHeadSlab in payHeadSlabList)
                    {
                        if (resultDetail != null)
                        {
                            payHeadSlab.PayHeadDetailId = resultDetail.PayHeadDetailId;
                        }

                        // Create PayHeadSlabMapping if SlabCalculationType is "Range"
                        if (payHeadSlab.SlabCalculationType == "Range")
                        {
                            foreach (var slabMappingDto in data.payHeadSlabDtos.SelectMany(dto => dto.PayHeadSlabMappingDtos))
                            {
                                var slabMappingEntity = _mapper.Map<PayHeadSlabMapping>(slabMappingDto);
                                slabMappingEntity.PayHeadSlabId = payHeadSlab.PayHeadSlabId; // Assign the current PayHeadSlabId
                                payHeadSlabMappingList.Add(slabMappingEntity);
                            }
                        }
                    }

                    // Save PayHeadSlabs
                    await _PayHeadDetail_DL.CreatePayHeadCommon(payHeadSlabList);

                    // Save PayHeadSlabMappings if any
                    if (payHeadSlabMappingList.Any())
                    {
                        await _PayHeadDetail_DL.CreatePayHeadCommon(payHeadSlabMappingList);
                    }
                }

                // Save PayHeadCalculations
                await _PayHeadCalculation_DL.CreatePayHeadCommon(payHeadCalculationList);
            }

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



        //new create payhead Comman Code end .............................x...................................x....................................x........................................x


        //public async Task<PayHeadResponseDto> CreatePayHeadCommon(PayHeadCommonDto obj_PayHeadCommonDto)
        //{
        //    var payHead = _mapper.Map<PayHead>(obj_PayHeadCommonDto.payHeadDto);
        //    var payHeadDetail = _mapper.Map<PayHeadDetail>(obj_PayHeadCommonDto.payHeadDetailDto);
        //    var payHeadCalculationLList = _mapper.Map<IEnumerable<PayHeadCalculation>>(obj_PayHeadCommonDto.payHeadCalculationDtos);



        //    var resultspayHead = await _PayHead_DL.CreatePayHeadCommon(payHead);
        //    payHeadDetail.PayHeadId = resultspayHead.PayHeadId;
        //    var resultspayHeadDetail = await _PayHeadDetail_DL.CreatePayHeadCommon(payHeadDetail);


        //    foreach (var data in payHeadCalculationLList)
        //    {
        //        //data.PayHeadId = resultspayHead.PayHeadId;
        //        data.PayHeadDetailId = resultspayHeadDetail.PayHeadDetailId;
        //    }
        //    var resultespayHeadCalculationList = await _PayHeadCalculation_DL.CreatePayHeadCommon(payHeadCalculationLList.ToList());


        //    PayHeadResponseDto payHeadResponse = new PayHeadResponseDto();
        //    if (resultspayHead != null || resultspayHeadDetail != null || resultespayHeadCalculationList != null)
        //    {
        //        payHeadResponse.IsSuccessfulPayHead = true;
        //    }
        //    else
        //    {
        //        payHeadResponse.Errors = new List<string>();
        //    }
        //    return payHeadResponse;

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
                            var resultslab =  await _PayHeadDetail_DL.CreatePayHeadOnUpdate(payHeadSlabEntity);

                            // Insert slab mappings if SlabCalculationType is "Range"
                            if (payHeadSlabDto.SlabCalculationType == "Range")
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
                                    if (payHeadSlabDto.SlabCalculationType == "Range")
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




        /// new slab payheadcommanuodate...................x.........................................x...........................................x.................................x

        //public async Task<PayHeadResponseDto> PayHeadCommanUpdate(PayHeadCommonDto obj_PayHeadCommanDto)
        //{
        //    var payHead = _mapper.Map<PayHead>(obj_PayHeadCommanDto.payHeadDto);
        //    var resultsPayHead = await _PayHead_DL.PayHeadCommanUpdate(payHead);
        //    var PayheadId = resultsPayHead.PayHeadId;

        //    // Get existing details from the database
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
        //                await _PayHeadCalculation_DL.CreatePayHeadOnUpdate(payHeadCalculationList);
        //            }

        //            // Insert slabs
        //            foreach (var payHeadSlabDto in dataDetail.payHeadSlabDtos)
        //            {
        //                var payHeadSlabEntity = _mapper.Map<PayHeadSlab>(payHeadSlabDto);
        //                payHeadSlabEntity.PayHeadDetailId = resultsPayHeadDetail.PayHeadDetailId;
        //               var savedSlab = await _PayHeadDetail_DL.CreatePayHeadOnUpdate(payHeadSlabEntity);

        //                // Handle slab mappings
        //               // await HandlePayHeadSlabMappings(payHeadSlabDto, savedSlab);

        //            }
        //        }
        //        else
        //        {
        //            // Update existing Detail
        //            var existingDetail = PayHeadDetailfromdb.FirstOrDefault(x => x.PayHeadDetailId == dataDetail.PayHeadDetailId);
        //            if (existingDetail != null)
        //            {
        //                dataDetail.PayHeadId = PayheadId;
        //                _mapper.Map(dataDetail, existingDetail); // Map changes to the existing entity
        //                await _PayHeadDetail_DL.PayHeadCommanUpdate(existingDetail);

        //                // Update or insert calculation
        //                foreach (var DataPayHeadCalculation in dataDetail.payHeadCalculationDtos)
        //                {
        //                    var payHeadCalculationList = _mapper.Map<PayHeadCalculation>(DataPayHeadCalculation);
        //                    DataPayHeadCalculation.PayHeadDetailId = existingDetail.PayHeadDetailId;

        //                    if (DataPayHeadCalculation.PayHeadCalculationId == Guid.Empty)
        //                    {
        //                        await _PayHeadCalculation_DL.CreatePayHeadOnUpdate(payHeadCalculationList);
        //                    }
        //                    else
        //                    {
        //                        await _PayHeadCalculation_DL.PayHeadCommanUpdate(payHeadCalculationList);
        //                    }
        //                }

        //                // Handle slabs update or creation
        //                var existingSlabs = _PayHeadDetail_DL.GetSlabsByDetailId(existingDetail.PayHeadDetailId)
        //                    .ToList(); 

        //                foreach (var payHeadSlabDto in dataDetail.payHeadSlabDtos)
        //                {
        //                    var payHeadSlabEntity = _mapper.Map<PayHeadSlab>(payHeadSlabDto);
        //                    payHeadSlabEntity.PayHeadDetailId = existingDetail.PayHeadDetailId;

        //                    if (payHeadSlabDto.PayHeadSlabId == Guid.Empty || !existingSlabs.Any(s => s.PayHeadSlabId == payHeadSlabDto.PayHeadSlabId))
        //                    {
        //                       var savedSlab = await _PayHeadDetail_DL.CreatePayHeadOnUpdate(payHeadSlabEntity);
        //                       //  await HandlePayHeadSlabMappings(payHeadSlabDto, savedSlab);

        //                    }
        //                    else
        //                    {
        //                        var slabToUpdate = existingSlabs.FirstOrDefault(s => s.PayHeadSlabId == payHeadSlabDto.PayHeadSlabId);
        //                        if (slabToUpdate != null)
        //                        {
        //                            var SlabDataToUpdate = _mapper.Map(payHeadSlabEntity, slabToUpdate); // Map changes to existing slab
        //                            SlabDataToUpdate.PayHeadDetailId = existingDetail.PayHeadDetailId;

        //                            await _PayHeadDetail_DL.PayHeadSlabUpdate(SlabDataToUpdate);

        //                            // Update or create slab mappings
        //                          //  await HandlePayHeadSlabMappings(payHeadSlabDto, SlabDataToUpdate);

        //                        }
        //                    }
        //                }

        //                // Delete slabs not present in the request
        //                foreach (var existingSlab in existingSlabs)
        //                {
        //                    if (!dataDetail.payHeadSlabDtos.Any(s => s.PayHeadSlabId == existingSlab.PayHeadSlabId))
        //                    {
        //                        await _PayHeadDetail_DL.DeletePayHeadSlab(existingSlab.PayHeadSlabId);
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    // Delete details and calculations not present in the request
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

        //// Method to handle PayHeadSlabMappings based on conditions
        //private async Task HandlePayHeadSlabMappings(PayHeadSlabDto payHeadSlabDto, PayHeadSlab savedSlab)
        //{
        //    // Get existing mappings from the database for the slab
        //    var existingMappings = _PayHeadDetail_DL.GetSlabMappingsBySlabId(savedSlab.PayHeadSlabId).ToList();

        //    foreach (var mappingDto in payHeadSlabDto.PayHeadSlabMappingDtos)
        //    {
        //        var mappingEntity = _mapper.Map<PayHeadSlabMapping>(mappingDto);
        //        mappingEntity.PayHeadSlabId = savedSlab.PayHeadSlabId;

        //        if (mappingDto.PayHeadSlabMappingId == Guid.Empty || !existingMappings.Any(m => m.PayHeadSlabMappingId == mappingDto.PayHeadSlabMappingId))
        //        {
        //            // Create new mapping
        //            await _PayHeadDetail_DL.CreatePayHeadSlabMapping(mappingEntity);
        //        }
        //        else
        //        {
        //            // Update existing mapping
        //            var mappingToUpdate = existingMappings.FirstOrDefault(m => m.PayHeadSlabMappingId == mappingDto.PayHeadSlabMappingId);
        //            if (mappingToUpdate != null)
        //            {
        //                var mappedDataToUpdate = _mapper.Map(mappingEntity, mappingToUpdate);
        //                await _PayHeadDetail_DL.UpdatePayHeadSlabMapping(mappedDataToUpdate);
        //            }
        //        }
        //    }

        //    // Delete mappings not present in the request
        //    foreach (var existingMapping in existingMappings)
        //    {
        //        if (!payHeadSlabDto.PayHeadSlabMappingDtos.Any(m => m.PayHeadSlabMappingId == existingMapping.PayHeadSlabMappingId))
        //        {
        //            await _PayHeadDetail_DL.DeletePayHeadSlabMapping(existingMapping.PayHeadSlabMappingId);
        //        }
        //    }
        //}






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





        public List<PayHeadFieldResponseList> PayHeadCommanById(Guid guidPayHeadId)
        {
            List<PayHead> payheadrequest = _PayHead_DL.PayHeadCommanById(guidPayHeadId);
            List<PayHeadFieldResponseList> payHeadFieldResponse = _mapper.Map<List<PayHeadFieldResponseList>>(payheadrequest);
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
            if (resultpayHeadGroup != null || resultspayHeadGroupMapping != null )
            {
                payHeadGroupResponse.IsSuccessfulPayHeadGroup = true;
            }
            else
            {
                payHeadGroupResponse.Errors = new List<string>();
            }
            return payHeadGroupResponse;

        }




    }
}
