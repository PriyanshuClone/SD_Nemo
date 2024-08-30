using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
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

        public async Task<PayHeadResponseDto> CreatePayHeadCommon(PayHeadCommonDto obj_PayHeadCommanDto)
        {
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

                // Check if CalculationType is "Range"
                if (data.CalculationType == "Range")
                {
                    var payHeadSlabList = _mapper.Map<List<PayHeadSlab>>(data.payHeadSlabDtos);

                    foreach (var payHeadSlab in payHeadSlabList)
                    {
                        if (resultDetail != null)
                        {
                            payHeadSlab.PayHeadDetailId = resultDetail.PayHeadDetailId;
                        }
                    }

                    // Save PayHeadSlabs
                    await _PayHeadDetail_DL.CreatePayHeadCommon(payHeadSlabList);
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




        ///payheadcommanuodate...................x.........................................x...........................................x.................................x


        //new code ...................................................x..........................................................................x

        public async Task<PayHeadResponseDto> PayHeadCommanUpdate(PayHeadCommonDto obj_PayHeadCommanDto)
        {
            var payHead = _mapper.Map<PayHead>(obj_PayHeadCommanDto.payHeadDto);
            var resultsPayHead = await _PayHead_DL.PayHeadCommanUpdate(payHead);

            var PayheadId = resultsPayHead.PayHeadId;

            // Get existing detail  from the database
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


                        var resultPayHeadCalculation = await _PayHeadCalculation_DL.CreatePayHeadOnUpdate(payHeadCalculationList);

                        // Insert PayHeadSlabs
                        //foreach (var payHeadSlabDto in DataPayHeadCalculation.payHeadSlabDtos)
                        //{
                        //    var payHeadSlab = _mapper.Map<PayHeadSlab>(payHeadSlabDto);
                        //    payHeadSlab.PayHeadCalculationId = resultPayHeadCalculation.PayHeadCalculationId;
                        //    await _PayHeadSlab_DL.CreatePayHeadSlab(payHeadSlab);
                        //}

                    }
                }
                else
                {
                    // Update existing Detail
                    var existingMapping = PayHeadDetailfromdb.FirstOrDefault(x => x.PayHeadDetailId == dataDetail.PayHeadDetailId);
                    if (existingMapping != null)
                    {

                        dataDetail.PayHeadId = PayheadId;

                        _mapper.Map(dataDetail, existingMapping); // Map changes to the existing entity
                        await _PayHeadDetail_DL.PayHeadCommanUpdate(existingMapping);


                        // Update or insert calculation
                        foreach (var DataPayHeadCalculation in dataDetail.payHeadCalculationDtos)
                        {
                            var payHeadCalculationList = _mapper.Map<PayHeadCalculation>(DataPayHeadCalculation);

                           
                            DataPayHeadCalculation.PayHeadDetailId = existingMapping.PayHeadDetailId;
                          
                            if (DataPayHeadCalculation.PayHeadCalculationId == Guid.Empty)
                            {
                                var resultPayHeadCalculation = await _PayHeadCalculation_DL.CreatePayHeadOnUpdate(payHeadCalculationList);

                                //foreach (var payHeadSlabDto in DataPayHeadCalculation.payHeadSlabDtos)
                                //{
                                //    var payHeadSlab = _mapper.Map<PayHeadSlab>(payHeadSlabDto);
                                //    payHeadSlab.PayHeadCalculationId = resultPayHeadCalculation.PayHeadCalculationId;
                                //    await _PayHeadSlab_DL.CreatePayHeadSlab(payHeadSlab);
                                //}

                            }
                            else
                            {
                                await _PayHeadCalculation_DL.PayHeadCommanUpdate(payHeadCalculationList);
                            }
                        }
                    }
                }
            }

            // Delete detail and calculation not present in the request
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
