using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace RoleBasedApp
{
    public class ManagerPanel
    {
        private void ChangeStatusButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = RequestsGrid.SelectedItem as Request;
            if (selected != null)
            {
                if (selected.Status == "Новая")
                    selected.Status = "Принят в работу";
                else if (selected.Status == "Принят в работу")
                    selected.Status = "Выполнена";
                else
                {
                    MessageBox.Show("Заявка уже выполнена");
                    return;
                }
                _dataService.SaveRequests(_requests.ToList());
                LoadRequests(); 
        }
    }
}
