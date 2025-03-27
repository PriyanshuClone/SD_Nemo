using Microsoft.EntityFrameworkCore;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Models;

namespace SD.Nemo.DAL.Repositories
{
    public class AddressDetail_DL : IAddressDetail_DL
    {

        private readonly ITenantDbContextFactory _dbContextFactory;
        public AddressDetail_DL (ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<AddressDetail> CreateAddressDetail(AddressDetail tblAddressDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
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
            using var _SD_NemoDbContext = GetDbContext();
            var companyBranchaddress = _SD_NemoDbContext.AddressDetails.Include(C => C.Country).Include(S => S.State).Include(t => t.City)
                .Where(x => x.EmployeeId == guidEmployeeId).ToList();
            return companyBranchaddress;
        }

        public async Task<AddressDetail> AddressDetailById(Guid guidAddressId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var Address = await _SD_NemoDbContext.AddressDetails.Include(C => C.Country).Include(S => S.State).Include(t => t.City)
            .FirstOrDefaultAsync(x => x.Id == guidAddressId);

            return Address;

        }
        public async Task<AddressDetail> AddressDetailUpdate(AddressDetail tblAddressDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(tblAddressDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return tblAddressDetail;
        }

        public async Task<bool> DeleteAddressDetail(Guid guidAddressId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var AddressToDelet = await _SD_NemoDbContext.AddressDetails.FirstOrDefaultAsync(x => x.Id == guidAddressId);
            var result = _SD_NemoDbContext.AddressDetails.Remove(AddressToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }


    }
}
