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
    public partial class AdminPanel : UserControl
    {
        private FileDataService _dataService = new FileDataService();
        private ObservableCollection<User> _users;
        private DateTime _lastLoadTime;
        private DispatcherTimer _refreshTimer;
        private bool _isRefreshing = false;

        public AdminPanel()
        {
            InitializeComponent();
            LoadUsers();
            StartRefreshTimer();
        }

        private void LoadUsers()
        {
            var users = _dataService.LoadUsers(out DateTime lastWrite);
            _users = new ObservableCollection<User>(users);
            UsersGrid.ItemsSource = _users;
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
                var currentTime = _dataService.GetUsersLastWriteTime();
                if (currentTime > _lastLoadTime)
                {
                    LoadUsers();
                }
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void BlockButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = UsersGrid.SelectedItem as User;
            if (selected != null && selected.Role != "Admin")
            {
                selected.IsBlocked = true;
                SaveWithConflictCheck();
            }
        }

        private void UnblockButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = UsersGrid.SelectedItem as User;
            if (selected != null)
            {
                selected.IsBlocked = false;
                SaveWithConflictCheck();
            }
        }

        private void SaveWithConflictCheck()
        {
            if (!_dataService.TrySaveUsersWithCheck(_users.ToList(), _lastLoadTime, out string conflictMessage))
            {
                var result = MessageBox.Show($"{conflictMessage}\n\nЧто сделать?\nДа – перезагрузить данные\nНет – сохранить принудительно\nОтмена – отменить",
                    "Конфликт версий", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);
                switch (result)
                {
                    case MessageBoxResult.Yes:
                        LoadUsers();
                        break;
                    case MessageBoxResult.No:
                        ForceSave();
                        break;
                }
            }
            else
            {
                LoadUsers(); // успешно сохранили, обновляем
            }
        }

        private void ForceSave()
        {
            try
            {
                _dataService.SaveUsers(_users.ToList());
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}