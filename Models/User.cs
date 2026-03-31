using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoleBasedApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string PasswordHash { get; set; }  // храним хэш пароля
        public string Role { get; set; }          // "Admin", "Manager", "Client"
        public bool IsBlocked { get; set; }
    }
}
