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
        public async Task<PayHeadDetail> CreatePayHeadAndDetailCommon(PayHeadDetail payHeadDetail)
        {
            var result = await _SD_NemoDbContext.AddAsync(payHeadDetail);
            _SD_NemoDbContext.SaveChanges();
            return payHeadDetail;
        }


        public async Task<PayHeadDetail> PayHeadCommanUpdate(PayHeadDetail payHeadDetail)
        {
            _SD_NemoDbContext.Entry(payHeadDetail).State = EntityState.Modified;
            await _SD_NemoDbContext.SaveChangesAsync();
            return payHeadDetail;
        }

    }
}
