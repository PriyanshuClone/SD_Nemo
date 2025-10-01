using Microsoft.Extensions.Options;
using SD.Nemo.BAL.DtoModels;
using SD.Nemo.BAL.DtoModels.ApiSettings;
using SD.Nemo.BAL.IService;
using SD.Nemo.BAL.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.Service
{
    public class SandBoxApiService
    {
        private readonly ApiClientService _apiClient;
        //private readonly ExternalApiSettings _apiSettings;
        private readonly SandboxAuthService _authService;
        private readonly IExternalApiConfigService_BL _configService;

        //IOptions<ExternalApiSettings> apiSettings 
        public SandBoxApiService(ApiClientService apiClient, SandboxAuthService authService, IExternalApiConfigService_BL configService)
        {
            _apiClient = apiClient;
            _authService = authService;
            //_apiSettings = apiSettings.Value;
            _configService = configService;

        }



        public async Task<PanVerifyResponseDto> VerifyPanAsync(PanVerifyRequestDto requestDto)
        {
            //var settings = _apiSettings.TestEnv;
            var settings = await _configService.GetConfigAsync(1);
            if (settings == null)
                throw new Exception("API configuration not found in DB");
            // get token
            var token = await _authService.AuthenticateAsync(settings);
            Console.WriteLine("Token: " + token);

            // configure client
            _apiClient.ConfigureWithToken(settings.BaseUrl, token, settings.ApiKey);

            // endpoint (as per Postman – no "api/" prefix)
            const string endpoint = "kyc/pan/verify";
            try
            {
                return await _apiClient.PostAsync<PanVerifyRequestDto, PanVerifyResponseDto>(endpoint, requestDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling PAN verify:");
                Console.WriteLine(ex.Message);
                throw;
            }
            // return await _apiClient.PostAsync<PanVerifyRequestDto, PanVerifyResponseDto>(endpoint, requestDto);
        }

       
    }
}
