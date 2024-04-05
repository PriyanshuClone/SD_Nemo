using SD.Nemo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IPayHeadGroupMapping_DL
    {
        Task<PayHeadGroupMapping> CreatePayheadGroupComman(PayHeadGroupMapping payHeadGroupMapping);

    }
}
