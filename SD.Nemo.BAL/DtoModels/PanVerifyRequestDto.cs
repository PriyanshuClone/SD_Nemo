using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PanVerifyRequestDto
    {
        [JsonPropertyName("@entity")]
        public string Entity { get; set; } = "in.co.sandbox.kyc.pan_verification.request";

        [JsonPropertyName("pan")]
        public string Pan { get; set; }

        [JsonPropertyName("name_as_per_pan")]
        public string NameAsPerPan { get; set; }

        [JsonPropertyName("date_of_birth")]
        public string DateOfBirth { get; set; }  // keep as string (dd/MM/yyyy)

        [JsonPropertyName("consent")]
        public string Consent { get; set; } = "Y";

        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }



   
}
