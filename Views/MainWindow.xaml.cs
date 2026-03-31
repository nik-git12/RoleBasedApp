using RoleBasedApp.Models;
using System.Windows;

namespace RoleBasedApp.Views
{
    public partial class MainWindow : Window
    {
        private User currentUser;
        public MainWindow(User currentUser)
        {
            InitializeComponent();
            this.currentUser = currentUser;
            LoadRolePanel();
        }

        private void LoadRolePanel()
        {
            switch (currentUser.Role)
            {
                case "Admin":
                    ContentControl.Content = new AdminPanel();
                    break;
                case "Manager":
                    ContentControl.Content = new ManagerPanel();
                    break;
                case "Client":
                    ContentControl.Content = new ClientPanel(currentUser.Id, currentUser.Login);
                    break;
            }
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите выйти из приложения?",
                "Подтверждение выхода",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }
    }
}