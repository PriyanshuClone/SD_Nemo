using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IPayHead_DL
    {

        Task<PayHead> CreatePayHeadCommon(PayHead payHead);
        Task<PayHead> PayHeadCommanUpdate(PayHead payHead);

        //List<PayHead> PayHeadCommanById(Guid PayheadId);

        Task<List<PayHead>> PayHeadCommanById(Guid guidPayHeadId);



    }
}
