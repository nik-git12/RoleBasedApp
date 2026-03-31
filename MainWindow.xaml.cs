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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RoleBasedApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(User currentUser)
        {
            InitializeComponent();
            this.currentUser = currentUser;
            LoadRolePanel();
        }

        private void LoadRolePanel()
        {
            switch(currentUser.Role)
            {
                case "Admin":
                    ContentControl.Content = new AdminPanel();
                    break;
                case "Manager":
                    ContentControl.Content = new ManagerPanel();
                    break;
                case "Client":
                    ContentControl.Content = new ClientPanel(currentUser.Id);
                    break;
            }
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        
    }
}
