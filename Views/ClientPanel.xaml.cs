using RoleBasedApp.Models;
using RoleBasedApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Threading;

namespace RoleBasedApp.Views
{
    public partial class ClientPanel : Window
    {
        private int _clientId;
        private string _clientLogin;
        private FileDataService _dataService = new FileDataService();
        private ObservableCollection<Request> _myRequests;
        private DateTime _lastLoadTime;
        private DispatcherTimer _refreshTimer;
        private bool _isRefreshing = false;

        public ClientPanel(int clientId, string clientLogin)
        {
            InitializeComponent();
            _clientId = clientId;
            _clientLogin = clientLogin;
            LoadMyRequests();
            StartRefreshTimer();
        }

        private void LoadMyRequests()
        {
            var allRequests = _dataService.LoadRequests(out DateTime lastWrite);
            var my = allRequests.Where(r => r.ClientId == _clientId).ToList();
            _myRequests = new ObservableCollection<Request>(my);
            MyRequestsGrid.ItemsSource = _myRequests;
            _lastLoadTime = lastWrite;
            UpdateLastUpdateLabel();
        }

        private void UpdateLastUpdateLabel()
        {
            lblLastUpdate.Text = $"Последнее обновление: {DateTime.Now:HH:mm:ss}";
        }

        private void StartRefreshTimer()
        {
            _refreshTimer = new DispatcherTimer();
            _refreshTimer.Interval = TimeSpan.FromSeconds(10);
            _refreshTimer.Tick += (s, e) => RefreshDataIfChanged();
            _refreshTimer.Start();
        }

        private void RefreshDataIfChanged()
        {
            if (_isRefreshing) return;
            _isRefreshing = true;
            try
            {
                var currentTime = _dataService.GetRequestsLastWriteTime();
                if (currentTime > _lastLoadTime)
                {
                    LoadMyRequests();
                }
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadMyRequests();
        }

        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            string description = txtDescription.Text.Trim();
            if (string.IsNullOrEmpty(description))
            {
                MessageBox.Show("Введите описание заявки");
                return;
            }

            // Получаем актуальные заявки с проверкой конфликта
            var allRequests = _dataService.LoadRequests(out DateTime currentLastWrite);
            if (currentLastWrite != _lastLoadTime)
            {
                var result = MessageBox.Show("Данные заявок изменились. Перезагрузить и повторить?",
                    "Конфликт версий", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    LoadMyRequests();
                    return;
                }
                else
                {
                    // Продолжаем, но будем использовать текущие данные для сохранения
                    allRequests = _dataService.LoadRequests();
                }
            }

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

            // Пытаемся сохранить с проверкой
            if (!_dataService.TrySaveRequestsWithCheck(allRequests, _lastLoadTime, out string conflictMessage))
            {
                MessageBox.Show($"{conflictMessage}\nПожалуйста, обновите данные и попробуйте снова.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                LoadMyRequests();
                return;
            }

            LoadMyRequests();
            txtDescription.Clear();
            MessageBox.Show("Заявка отправлена");
        }
    }
}