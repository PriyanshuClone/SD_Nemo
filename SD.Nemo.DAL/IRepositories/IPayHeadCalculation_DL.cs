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
        Task<PayHeadCalculation> CreatePayHeadAndDetailCommon(PayHeadCalculation payHeadCalculation);
        Task<PayHeadCalculation> PayHeadCommanUpdate(PayHeadCalculation payHeadCalculation);
        Task<PayHeadCalculation> PayHeadCommanByCalculationId(Guid guidPayHeadCalCulationId);



    }
}
