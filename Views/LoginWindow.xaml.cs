using RoleBasedApp.Helpers;
using RoleBasedApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace RoleBasedApp.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;
            string hash = PasswordHasher.HashPassword(password);

            var dataService = new FileDataService();
            var users = dataService.LoadUsers();
            var user = users.FirstOrDefault(u => u.Login == login && u.PasswordHash == hash);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            if (user.IsBlocked)
            {
                MessageBox.Show("Ваша учётная запись заблокирована");
                return;
            }

            // Открываем главное окно приложения, передавая пользователя
            MainWindow mainWindow = new MainWindow(user);
            mainWindow.Show();
            this.Close();
        }
    }
}
