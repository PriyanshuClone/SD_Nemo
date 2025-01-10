using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.IRepositories
{
    public interface IAddressDetail_DL
    {

        Task<AddressDetail> CreateAddressDetail(AddressDetail tblAddressDetail);
        List<AddressDetail> AddressDetailList(Guid guidEmployeeId);
        Task<AddressDetail> AddressDetailById(Guid guidAddressId);

        Task<AddressDetail> AddressDetailUpdate(AddressDetail tblAddressDetail);

        Task<bool> DeleteAddressDetail(Guid guidAddressId);

    }
}
