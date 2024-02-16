using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ItInvestmentOptionDto
    {
        public Guid Id { get; set; }
        //public Guid ItInvestmentOptionsId { get; set; }
        public Guid ItInvestmentSectionsId { get; set; }

        public string TInvestmentName { get; set; } = null!;

    }
}
