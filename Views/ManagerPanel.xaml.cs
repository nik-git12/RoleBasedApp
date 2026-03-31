using RoleBasedApp.Models;
using RoleBasedApp.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace RoleBasedApp.Views
{
    public partial class ManagerPanel : UserControl
    {
        private FileDataService _dataService = new FileDataService();
        private ObservableCollection<Request> _requests;
        private DateTime _lastLoadTime;
        private DispatcherTimer _refreshTimer;
        private bool _isRefreshing = false;

        public ManagerPanel()
        {
            InitializeComponent();
            LoadRequests();
            StartRefreshTimer();
        }

        private void LoadRequests()
        {
            try
            {
                var requests = _dataService.LoadRequests(out DateTime lastWrite);
                _requests = new ObservableCollection<Request>(requests);
                RequestsGrid.ItemsSource = _requests;
                _lastLoadTime = lastWrite;
                UpdateLastUpdateLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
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
                    LoadRequests();
                }
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadRequests();
        }

        private void ChangeStatusButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = RequestsGrid.SelectedItem as Request;
            if (selected != null)
            {
                string newStatus = null;
                if (selected.Status == "Новая")
                    newStatus = "Принят в работу";
                else if (selected.Status == "Принят в работу")
                    newStatus = "Выполнена";
                else
                {
                    MessageBox.Show("Заявка уже выполнена");
                    return;
                }

                selected.Status = newStatus;
                SaveWithConflictCheck();
            }
        }

        private void SaveWithConflictCheck()
        {
            if (!_dataService.TrySaveRequestsWithCheck(_requests.ToList(), _lastLoadTime, out string conflictMessage))
            {
                var result = MessageBox.Show($"{conflictMessage}\n\nЧто сделать?\nДа – перезагрузить данные\nНет – сохранить принудительно\nОтмена – отменить",
                    "Конфликт версий", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);
                switch (result)
                {
                    case MessageBoxResult.Yes:
                        LoadRequests();
                        break;
                    case MessageBoxResult.No:
                        ForceSave();
                        break;
                }
            }
            else
            {
                LoadRequests(); // успешно сохранили, обновляем
            }
        }

        private void ForceSave()
        {
            try
            {
                _dataService.SaveRequests(_requests.ToList());
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}