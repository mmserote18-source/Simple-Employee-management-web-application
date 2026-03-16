using System.Collections.Generic;
using System.Linq;
using ITHEA3_Deliverable_3.Models;

namespace ITHEA3_Deliverable_3.Services
{
    public class AdminUserService
    {
        private readonly List<AdminUser> _admins = new();

        public AdminUserService()
        {
            // Seed a default admin for first-time use/demo.
            _admins.Add(new AdminUser { Username = "admin", Password = "password" });
        }

        public bool Register(AdminUser user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
                return false;

            if (_admins.Any(a => a.Username == user.Username))
                return false;

            _admins.Add(new AdminUser { Username = user.Username, Password = user.Password });
            return true;
        }

        public bool Validate(AdminUser user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
                return false;

            return _admins.Any(a => a.Username == user.Username && a.Password == user.Password);
        }
    }
}
