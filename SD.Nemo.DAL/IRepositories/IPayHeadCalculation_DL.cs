using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IPayHeadCalculation_DL
    {
        Task<List<PayHeadCalculation>> CreatePayHeadCommon(List<PayHeadCalculation> payHeadCalculation);
        Task<List<PayHeadCalculation>> PayHeadCommanUpdate(List<PayHeadCalculation> payHeadCalculation);
        Task<PayHeadCalculation> PayHeadCommanByCalculationId(Guid guidPayHeadCalCulationId);



    }
}
