using Microsoft.AspNetCore.Http;
using SD.Nemo.DAL.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Repositories
{
    public class UserResolverService : IUserResolverService
    {
        private readonly IHttpContextAccessor _context;
        public UserResolverService(IHttpContextAccessor context)
        {
            _context = context;
        }
        public string GetUserEmail()
        {
            return _context?.HttpContext?.Items["user"]?.ToString();
        }
    }
}
