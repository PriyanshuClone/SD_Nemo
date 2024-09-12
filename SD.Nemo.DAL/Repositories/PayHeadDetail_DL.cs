using Microsoft.EntityFrameworkCore;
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


        private readonly SD_NemoDbContext _SD_NemoDbContext;
        public PayHeadDetail_DL(SD_NemoDbContext SD_NemoDbContext)
        {
            _SD_NemoDbContext = SD_NemoDbContext;
        }




        //public async Task<List<PayHeadDetail>> CreatePayHeadDetail(List<PayHeadDetail> payHeadDetails)
        //{
        //    foreach (var Data in payHeadDetails)
        //    {
        //        var result = await _SD_NemoDbContext.AddAsync(Data);
        //        _SD_NemoDbContext.SaveChanges();
        //    }

        //    return payHeadDetails;
        //}
        public async Task<PayHeadDetail> CreatePayHeadDetail(PayHeadDetail payHeadDetails)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadDetails);
            _SD_NemoDbContext.SaveChanges();
            return payHeadDetails;
        }


        public async Task<PayHeadDetail> CreatePayHeadOnUpdate(PayHeadDetail payHeadDetails)
        {
                var result = await _SD_NemoDbContext.AddAsync(payHeadDetails);
                _SD_NemoDbContext.SaveChanges();
                return payHeadDetails;
        }


        public async Task<PayHeadDetail> PayHeadCommanUpdate(PayHeadDetail payHeadDetail)
        {
            _SD_NemoDbContext.Entry(payHeadDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadDetail;
        }


        public List<PayHeadDetail> PayHeadDetailList(Guid PayheadId)
        {

            var result = _SD_NemoDbContext;
            return result.PayHeadDetails.Where(X => X.PayHeadId == PayheadId).ToList();


        }



        public async Task<bool> DeletePayHeadDetail(Guid PayHeaddetailId)
        {
            var payheaddetailToDelet = await _SD_NemoDbContext.PayHeadDetails.FirstOrDefaultAsync(x => x.PayHeadDetailId == PayHeaddetailId);

            var result = _SD_NemoDbContext.PayHeadDetails.Remove(payheaddetailToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //PayheadSlab..........................x.........................x.....................x....................x....................x

        //public async Task<List<PayHeadSlab>> CreatePayHeadSlab(List<PayHeadSlab> payHeadSlabs)
        //{
        //    foreach (var Data in payHeadSlabs)
        //    {
        //        var result = await _SD_NemoDbContext.AddAsync(Data);
        //        _SD_NemoDbContext.SaveChanges();
        //    }

        //    return payHeadSlabs;
        //}

        public async Task<PayHeadSlab> CreatePayHeadSlab(PayHeadSlab payHeadSlab)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadSlab);
            _SD_NemoDbContext.SaveChanges();
            return payHeadSlab;
        }



        public async Task<PayHeadSlab> CreatePayHeadOnUpdate(PayHeadSlab payHeadSlab)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadSlab);
            _SD_NemoDbContext.SaveChanges();
            return payHeadSlab;
        }


        //public async Task<PayHeadSlab> PayHeadSlabUpdate(PayHeadSlab payHeadSlab)
        //{
        //    _SD_NemoDbContext.Entry(payHeadSlab).State = EntityState.Modified; // Mark entity as modified
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return payHeadSlab;
        //}



        public async Task PayHeadSlabUpdate(PayHeadSlab slabToUpdate)
        {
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

            var result = _SD_NemoDbContext;
            return result.PayHeadSlabs.Where(X => X.PayHeadDetailId == PayheadDetaillId).ToList();


        }



        public async Task<bool> DeletePayHeadSlab(Guid PayHeadSlabId)
        {
            var payheadSlabToDelet = await _SD_NemoDbContext.PayHeadSlabs.FirstOrDefaultAsync(x => x.PayHeadSlabId == PayHeadSlabId);

            var result = _SD_NemoDbContext.PayHeadSlabs.Remove(payheadSlabToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }



        //PayheadSlabMapping.............x...................x...................x..................x....................x

        //public async Task<List<PayHeadSlabMapping>> CreatePayHeadCommon(List<PayHeadSlabMapping> payHeadSlabMappings)
        //{
        //    foreach (var Data in payHeadSlabMappings)
        //    {
        //        var result = await _SD_NemoDbContext.AddAsync(Data);
        //        _SD_NemoDbContext.SaveChanges();
        //    }

        //    return payHeadSlabMappings;
        //}

        public async Task<PayHeadSlabMapping> CreatePayHeadSlabMapping(PayHeadSlabMapping payHeadSlabMapping)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadSlabMapping);
            _SD_NemoDbContext.SaveChanges();
            return payHeadSlabMapping;
        }


        public async Task<PayHeadSlabMapping> CreatePayHeadOnUpdate(PayHeadSlabMapping payHeadSlabMapping)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadSlabMapping);
            _SD_NemoDbContext.SaveChanges();
            return payHeadSlabMapping;
        }


        //public async Task<PayHeadSlabMapping> PayHeadSlabMappingUpdate(PayHeadSlabMapping payHeadSlabMapping)
        //{
        //    _SD_NemoDbContext.Entry(payHeadSlabMapping).State = EntityState.Modified; // Mark entity as modified
        //    await _SD_NemoDbContext.SaveChangesAsync();
        //    return payHeadSlabMapping;
        //}

        public async Task PayHeadSlabMappingUpdate(PayHeadSlabMapping slabMappingToUpdate)
        {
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

            var result = _SD_NemoDbContext;
            return result.PayHeadSlabMappings.Where(X => X.PayHeadSlabId == PayHeadSlabId).ToList();


        }



        public async Task<bool> DeletePayHeadSlabMapping(Guid PayHeadSlabMappingId)
        {
            var payheadSlabMappingToDelet = await _SD_NemoDbContext.PayHeadSlabMappings.FirstOrDefaultAsync(x => x.PayHeadSlabMappingId == PayHeadSlabMappingId);

            var result = _SD_NemoDbContext.PayHeadSlabMappings.Remove(payheadSlabMappingToDelet);
            await _SD_NemoDbContext.SaveChangesAsync();
            return true;
        }





    }
}
