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
        // Task<List<PayHeadDetail>> CreatePayHeadCommon(List<PayHeadDetail> payHeadDetail);
        Task<PayHeadDetail> CreatePayHeadDetail(PayHeadDetail payHeadDetail);

        Task<PayHeadDetail> CreatePayHeadOnUpdate(PayHeadDetail payHeadDetail);

        Task<PayHeadDetail> PayHeadCommanUpdate(PayHeadDetail payHeadDetail);

        List<PayHeadDetail> PayHeadDetailList(Guid PayheadId);
        Task<bool> DeletePayHeadDetail(Guid PayHeadDetailId);


        //PayheadSlab..............x.................x.................x....................x.....................x

        //Task<List<PayHeadSlab>> CreatePayHeadCommon(List<PayHeadSlab> payHeadSlabs);
        Task<PayHeadSlab> CreatePayHeadSlab(PayHeadSlab payHeadSlab);

        Task<PayHeadSlab> CreatePayHeadOnUpdate(PayHeadSlab payHeadSlab);
        //Task<PayHeadSlab> PayHeadSlabUpdate(PayHeadSlab payHeadSlab);
        Task PayHeadSlabUpdate(PayHeadSlab slabToUpdate);


        List<PayHeadSlab> GetSlabsByDetailId(Guid PayHeadDetailId);
        Task<bool> DeletePayHeadSlab(Guid PayHeadSlabId);

        //PayheadSlabMapping..............x...............x..................x.................x......................x

        //Task<List<PayHeadSlabMapping>> CreatePayHeadCommon(List<PayHeadSlabMapping> payHeadSlabMappings);
        Task<PayHeadSlabMapping> CreatePayHeadSlabMapping(PayHeadSlabMapping payHeadSlabMapping);

        Task<PayHeadSlabMapping> CreatePayHeadOnUpdate(PayHeadSlabMapping payHeadSlabMapping);
        //Task<PayHeadSlabMapping> PayHeadSlabMappingUpdate(PayHeadSlabMapping payHeadSlabMapping);
        Task PayHeadSlabMappingUpdate(PayHeadSlabMapping slabMappingToUpdate);


        List<PayHeadSlabMapping> GetSlabMappingsBySlabId(Guid PayHeadSlabId);
        Task<bool> DeletePayHeadSlabMapping(Guid PayHeadSlabMappingId);








    }
}
