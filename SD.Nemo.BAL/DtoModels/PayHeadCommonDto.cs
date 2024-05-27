using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.DtoModels
{
    public class PayHeadCommonDto
    {
        // payhead table.............................x..................x....................x
        public PayHeadDto payHeadDto { get; set; }

        // PayHeadDetailId......................x.....................x......................x

        public PayHeadDetailDto payHeadDetailDto { get; set; }


        //PayHeadCalculationId...........x..........................x...................................x.......................................x.....................x.....................x.....x


        public IEnumerable<PayHeadCalculationDto> payHeadCalculationDtos { get; set; }













    }
}
