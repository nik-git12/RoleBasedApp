using RoleBasedApp.Helpers;
using RoleBasedApp.Models;
using RoleBasedApp.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace RoleBasedApp
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var dataService = new FileDataService();
            var users = dataService.LoadUsers();
            if (!users.Any())
            {
                var defaultUsers = new List<User>
        {
            new User { Id = 1, Login = "admin", PasswordHash = PasswordHasher.HashPassword("admin"), Role = "Admin", IsBlocked = false },
            new User { Id = 2, Login = "manager", PasswordHash = PasswordHasher.HashPassword("manager"), Role = "Manager", IsBlocked = false },
            new User { Id = 3, Login = "client", PasswordHash = PasswordHasher.HashPassword("client"), Role = "Client", IsBlocked = false }
        };
                dataService.SaveUsers(defaultUsers);
            }
        }
    }
}
