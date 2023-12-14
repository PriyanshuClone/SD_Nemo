using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IPayRoll_DL
    {
        Task<PayHead> CreatePayHead(PayHead payHead);
        List<PayHead> PayHeadList();
        Task<PayHead> PayHeadById(Guid guidPayHeadId);

        Task<PayHead> PayHeadUpdate(PayHead payHead);

        Task<bool> DeletePayHead(Guid guidPayHeadId);


    }
}
