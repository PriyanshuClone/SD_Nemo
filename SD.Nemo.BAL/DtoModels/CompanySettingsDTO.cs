using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class CompanySettingsDTO
    {
        public Guid CompanySettingsId { get; set; }
        public Guid CompanyId { get; set; }
        public string DateFormat { get; set; }
        public string DateSeparator { get; set; }
        public string TimeFormat { get; set; }
        public string TimeDisplayFormat { get; set; }
        public string Timezone { get; set; }
        public bool AdjustForDST { get; set; }
    }
}
