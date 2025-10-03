using AutoMapper;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.IService;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD.Nemo.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class TaxSandBox_BL : ITaxSandBox_BL
    {
        private readonly SandBoxApiService _SandBoxApiService;
        private readonly ITaxSandBox_DL _TaxSandBox_DL;
        private readonly IMapper _mapper;

        public TaxSandBox_BL(ITaxSandBox_DL TaxSandBox_DL, SandBoxApiService tdsApiService, IMapper mapper)
        {
            _SandBoxApiService = tdsApiService;
            _TaxSandBox_DL = TaxSandBox_DL;
            _mapper = mapper;

        }

        public async Task<PanVerifyResponseDto> PanVerifyAsync(PanVerifyRequestDto requestDto, Guid branchId, string schemaName)
        {
            // Save request copy
            //var requestEntity = _mapper.Map<SandBoxAPIRequest>(requestDto);
            //requestEntity.DateTime = DateTime.UtcNow;

            var requestEntity = new SandBoxAPIRequest
            {
                SandBoxAPIRequestID = Guid.NewGuid(),
                DateTime = DateTime.UtcNow,
                Data = JsonSerializer.Serialize(requestDto) // store full request
            };

            await _TaxSandBox_DL.SaveRequestAsync(requestEntity);

            // Call external API
            var apiResponse = await _SandBoxApiService.VerifyPanAsync(requestDto);

            // Save response copy
            var responseEntity = new SandBoxAPIResponse
            {
                SandBoxAPIResponseID = Guid.NewGuid(),
                Code = apiResponse.code,
                Timestamp = apiResponse.timestamp,
                Data = JsonSerializer.Serialize(apiResponse.data),
                Transaction_ID = apiResponse.transaction_id,
                SandBoxAPIRequestID = requestEntity.SandBoxAPIRequestID
            };

            await _TaxSandBox_DL.SaveResponseAsync(responseEntity);
            await TrackApiHitAsync(branchId, schemaName);


            return apiResponse;
        }



        public async Task TrackApiHitAsync(Guid branchId, string schemaName)
        {
            var now = DateTime.UtcNow;
            int month = now.Month;
            int year = now.Year;

            // Check existing record
            var subscription = await _TaxSandBox_DL.GetByBranchAndMonthAsync(branchId, month, year);

            if (subscription == null)
            {
                // Create new entry
                subscription = new TenantTDSSubscription
                {
                    TenantTDSSubscriptionID = Guid.NewGuid(),
                    BranchID = branchId,
                    SchemaName = schemaName,
                    Month = month,
                    Year = year,
                    APIHitCount = 1
                };

                await _TaxSandBox_DL.InsertAsync(subscription);
            }
            else
            {
                // Update hit count
                subscription.APIHitCount += 1;
                await _TaxSandBox_DL.UpdateAsync(subscription);
            }
        }



    }
}
