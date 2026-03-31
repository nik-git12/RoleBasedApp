using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace RoleBasedApp
{
    internal class ClientPanel
    {
        public partial class ClientPanel : UserControl
        {
            private int _clientId;
            private string _clientLogin;
            private FileDataService _dataService = new FileDataService();
            private ObservableCollection<Request> _myRequests;

            public ClientPanel(int clientId, string clientLogin)
            {
                InitializeComponent();
                _clientId = clientId;
                _clientLogin = clientLogin;
                LoadMyRequests();
            }

            private void LoadMyRequests()
            {
                var allRequests = _dataService.LoadRequests();
                var my = allRequests.Where(r => r.ClientId == _clientId).ToList();
                _myRequests = new ObservableCollection<Request>(my);
                MyRequestsGrid.ItemsSource = _myRequests;
            }

            private void SubmitButton_Click(object sender, RoutedEventArgs e)
            {
                string description = txtDescription.Text.Trim();
                if (string.IsNullOrEmpty(description))
                {
                    MessageBox.Show("Введите описание заявки");
                    return;
                }

                var allRequests = _dataService.LoadRequests();
                int newId = allRequests.Any() ? allRequests.Max(r => r.Id) + 1 : 1;
                var newRequest = new Request
                {
                    Id = newId,
                    ClientId = _clientId,
                    ClientLogin = _clientLogin,
                    Description = description,
                    Status = "Новая",
                    CreatedAt = DateTime.Now
                };
                allRequests.Add(newRequest);
                _dataService.SaveRequests(allRequests);
                LoadMyRequests(); // обновляем список
                txtDescription.Clear();
                MessageBox.Show("Заявка отправлена");
            }
        }
    }
}
