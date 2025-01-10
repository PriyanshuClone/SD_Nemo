using SD.Nemo.BAL.DtoModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.BAL.IService
{
    public interface IAddressDetail_BL
    {
        Task<AddressDetailResponseDto> CreateAddressDetail(AddressDetailRequestDto UserForAddressDetail);

        List<AddressDetaillFieldResponseDto> AddressDetailList(Guid guidEmployeeId);

        Task<AddressDetaillFieldResponseDto> AddressDetailById(Guid guidAddressId);

        Task<AddressDetailResponseDto> AddressDetailUpdate(AddressDetailRequestDto UserForAddressDetail);

        Task<bool> DeleteAddressDetail(Guid guidAddressId);
    }
}
