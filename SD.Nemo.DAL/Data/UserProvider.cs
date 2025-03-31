using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SD.Nemo.DAL.Data
{
    public class UserProvider :IUserProvider
    {
        private static readonly AsyncLocal<string> _currentUser = new();

        public string GetCurrentUser()
        {
            return _currentUser.Value ?? "anonymous@user.com"; // Default 
        }

        public void SetCurrentUser(string email)
        {
            _currentUser.Value = email;
        }
    }
}
