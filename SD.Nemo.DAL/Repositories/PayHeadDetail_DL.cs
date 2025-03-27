using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using SD.Nemo.DAL.Data;
using SD.Nemo.DAL.IRepositories;
using SD.Nemo.DAL.Migrations;
using SD.Nemo.DAL.Models;
using SD_Nemo_API.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class PayHeadDetail_DL : IPayHeadDetail_DL
    {
        private readonly ITenantDbContextFactory _dbContextFactory;
        public PayHeadDetail_DL(ITenantDbContextFactory dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        private SD_NemoDbContext GetDbContext() => _dbContextFactory.CreateDbContext();
        public async Task<PayHeadDetail> CreatePayHeadDetail(PayHeadDetail payHeadDetails)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadDetails);
            _SD_NemoDbContext.SaveChanges();
            return payHeadDetails;
        }


        public async Task<PayHeadDetail> CreatePayHeadOnUpdate(PayHeadDetail payHeadDetails)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadDetails);
                _SD_NemoDbContext.SaveChanges();
                return payHeadDetails;
        }


        public async Task<PayHeadDetail> PayHeadCommanUpdate(PayHeadDetail payHeadDetail)
        {
            using var _SD_NemoDbContext = GetDbContext();
            _SD_NemoDbContext.Entry(payHeadDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadDetail;
        }


        public List<PayHeadDetail> PayHeadDetailList(Guid PayheadId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.PayHeadDetails.Where(X => X.PayHeadId == PayheadId).ToList();


        }

        public async Task<bool> DeletePayHeadDetail(Guid PayHeaddetailId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var payheaddetailToDelet = await _SD_NemoDbContext.PayHeadDetails.FirstOrDefaultAsync(x => x.PayHeadDetailId == PayHeaddetailId);

            var result = _SD_NemoDbContext.PayHeadDetails.Remove(payheaddetailToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<PayHeadSlab> CreatePayHeadSlab(PayHeadSlab payHeadSlab)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadSlab);
            _SD_NemoDbContext.SaveChanges();
            return payHeadSlab;
        }

        public async Task<PayHeadSlab> CreatePayHeadOnUpdate(PayHeadSlab payHeadSlab)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadSlab);
            _SD_NemoDbContext.SaveChanges();
            return payHeadSlab;
        }

        public async Task PayHeadSlabUpdate(PayHeadSlab slabToUpdate)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var existingSlab = await _SD_NemoDbContext.PayHeadSlabs.FindAsync(slabToUpdate.PayHeadSlabId);

            if (existingSlab != null)
            {
                // Update the existing entity with new values
                _SD_NemoDbContext.Entry(existingSlab).CurrentValues.SetValues(slabToUpdate);
            }
            else
            {
                // If the slab is not found in the current context, add it
                _SD_NemoDbContext.PayHeadSlabs.Update(slabToUpdate);
            }

            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public List<PayHeadSlab> GetSlabsByDetailId(Guid PayheadDetaillId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.PayHeadSlabs.Where(X => X.PayHeadDetailId == PayheadDetaillId).ToList();

        }

        public async Task<bool> DeletePayHeadSlab(Guid PayHeadSlabId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var payheadSlabToDelet = await _SD_NemoDbContext.PayHeadSlabs.FirstOrDefaultAsync(x => x.PayHeadSlabId == PayHeadSlabId);

            var result = _SD_NemoDbContext.PayHeadSlabs.Remove(payheadSlabToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<PayHeadSlabMapping> CreatePayHeadSlabMapping(PayHeadSlabMapping payHeadSlabMapping)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadSlabMapping);
            _SD_NemoDbContext.SaveChanges();
            return payHeadSlabMapping;
        }

        public async Task<PayHeadSlabMapping> CreatePayHeadOnUpdate(PayHeadSlabMapping payHeadSlabMapping)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = await _SD_NemoDbContext.AddAsync(payHeadSlabMapping);
            _SD_NemoDbContext.SaveChanges();
            return payHeadSlabMapping;
        }

        public async Task PayHeadSlabMappingUpdate(PayHeadSlabMapping slabMappingToUpdate)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var existingSlabmapping = await _SD_NemoDbContext.PayHeadSlabMappings.FindAsync(slabMappingToUpdate.PayHeadSlabMappingId);

            if (existingSlabmapping != null)
            {
                // Update the existing entity with new values
                _SD_NemoDbContext.Entry(existingSlabmapping).CurrentValues.SetValues(slabMappingToUpdate);
            }
            else
            {
                // If the slab mapping is not found in the current context, add it
                _SD_NemoDbContext.PayHeadSlabMappings.Update(slabMappingToUpdate);
            }

            await _SD_NemoDbContext.SaveChangesAsync();
        }

        public List<PayHeadSlabMapping> GetSlabMappingsBySlabId(Guid PayHeadSlabId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var result = _SD_NemoDbContext;
            return result.PayHeadSlabMappings.Where(X => X.PayHeadSlabId == PayHeadSlabId).ToList();


        }

        public async Task<bool> DeletePayHeadSlabMapping(Guid PayHeadSlabMappingId)
        {
            using var _SD_NemoDbContext = GetDbContext();
            var payheadSlabMappingToDelet = await _SD_NemoDbContext.PayHeadSlabMappings.FirstOrDefaultAsync(x => x.PayHeadSlabMappingId == PayHeadSlabMappingId);

            var result = _SD_NemoDbContext.PayHeadSlabMappings.Remove(payheadSlabMappingToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }

    }
}
