using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels.ApiSettings
{
    public class ExternalApiSettings
    {
        public ApiSetting TdsApi { get; set; }
        public ApiSetting TestEnv { get; set; }

    }

    public class ApiSetting
    {
        public string BaseUrl { get; set; }
        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }
        public string ApiVersion { get; set; }
        public bool IsSandbox { get; set; }
    }

    public class AuthenticateResponseDto
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("data")]
        public AuthData Data { get; set; }

        // optional fields
        [JsonPropertyName("code")]
        public int Code { get; set; }

        [JsonPropertyName("timestamp")]
        public long Timestamp { get; set; }

        [JsonPropertyName("transaction_id")]
        public string TransactionId { get; set; }
    }

    public class AuthData
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }
    }


}
