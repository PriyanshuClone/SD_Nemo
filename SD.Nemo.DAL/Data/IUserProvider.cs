using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Data
{
    public interface IUserProvider
    {
        string GetCurrentUser();
        void SetCurrentUser(string email);
    }
}
