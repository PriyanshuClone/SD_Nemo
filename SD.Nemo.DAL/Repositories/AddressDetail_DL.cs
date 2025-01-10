using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class AddressDetail_DL : IAddressDetail_DL
    {

        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public AddressDetail_DL (SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }
        public async Task<AddressDetail> CreateAddressDetail(AddressDetail tblAddressDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(tblAddressDetail);
            _SD_NemoDbContext.SaveChanges();
            return tblAddressDetail;
        }

        //public List<AddressDetail> AddressDetailList()
        //{
        //    var result = _SD_NemoDbContext;
        //    return result.AddressDetails.Include(C => C.Country).Include(S => S.State).Include(t => t.City)
        //        .ToList();
        //}
        public List<AddressDetail> AddressDetailList(Guid guidEmployeeId)
        {
            var companyBranchaddress = _SD_NemoDbContext.AddressDetails.Include(C => C.Country).Include(S => S.State).Include(t => t.City)
                .Where(x => x.EmployeeId == guidEmployeeId).ToList();
            return companyBranchaddress;
        }

        public async Task<AddressDetail> AddressDetailById(Guid guidAddressId)
        {

            var Address = await _SD_NemoDbContext.AddressDetails.Include(C => C.Country).Include(S => S.State).Include(t => t.City)
            .FirstOrDefaultAsync(x => x.Id == guidAddressId);

            return Address;

        }
        public async Task<AddressDetail> AddressDetailUpdate(AddressDetail tblAddressDetail)
        {
            _SD_NemoDbContext.Entry(tblAddressDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return tblAddressDetail;
        }

        public async Task<bool> DeleteAddressDetail(Guid guidAddressId)
        {
            var AddressToDelet = await _SD_NemoDbContext.AddressDetails.FirstOrDefaultAsync(x => x.Id == guidAddressId);
            var result = _SD_NemoDbContext.AddressDetails.Remove(AddressToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
