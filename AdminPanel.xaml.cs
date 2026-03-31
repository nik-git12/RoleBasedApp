using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace RoleBasedApp
{
    public partial class AdminPAnel : UserControl
    {
        private FileDataService _dataService = new FileDataService();
        private ObservableCollection<User> _users;

        public AdminPanel()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            var users = _dataService.LoadUsers();
            _users = new ObservableCollection<User>(users);
            UsersGrid.ItemSource = _users;
        }

        private void BlockButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = UsersGrid.SelectedItem as User;
            if(selected != null && selected.Role != "Admin")
            {
                selected.IsBlocked = true;
                _dataService.SaveUsers(_users.ToList());
                LoadUsers();
            }
        }

        private void UnblockButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = UserGrid.SelectedItem as User;
            if(selected != null)
            {
                selected.IsBlocked = false;
                _dataService.SaveUsers(_users.ToList());
                LoadUsers();
            }
        }
    }
}
