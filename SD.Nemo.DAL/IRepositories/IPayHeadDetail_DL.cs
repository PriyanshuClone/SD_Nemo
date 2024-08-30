using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IPayHeadDetail_DL
    {
        Task<List<PayHeadDetail>> CreatePayHeadCommon(List<PayHeadDetail> payHeadDetail);
        Task<PayHeadDetail> CreatePayHeadOnUpdate(PayHeadDetail payHeadDetail);

        Task<PayHeadDetail> PayHeadCommanUpdate(PayHeadDetail payHeadDetail);

        List<PayHeadDetail> PayHeadDetailList(Guid PayheadId);
        Task<bool> DeletePayHeadDetail(Guid PayHeadDetailId);


        //PayheadSlab

        Task<List<PayHeadSlab>> CreatePayHeadCommon(List<PayHeadSlab> payHeadCalculation);



    }
}
