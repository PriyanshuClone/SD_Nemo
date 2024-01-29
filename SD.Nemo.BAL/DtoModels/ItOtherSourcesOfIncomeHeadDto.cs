using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class ItOtherSourcesOfIncomeHeadDto
    {
        public Guid Id { get; set; }
        //public Guid ItOtherSourcesOfIncomeHeadId { get; set; }
        public string OtherSourcesOfIncomeHeadName { get; set; } = null!;
    }
}
