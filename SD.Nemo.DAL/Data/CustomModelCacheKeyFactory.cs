using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Data
{
    public class CustomModelCacheKeyFactory : IModelCacheKeyFactory
    {
        public object Create(DbContext context, bool designTime)
        {
            if (context is SD_NemoDbContext tenantDbContext)
            {
                return (tenantDbContext.__currentSchema, designTime); // Use schema as part of the cache key
            }

            return designTime;
        }
    }

}
