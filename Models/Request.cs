using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoleBasedApp.Models
{
    public class Request
    {
        public int Id { get; set; }
        public int ClientId { get; set; }         // ID клиента, создавшего заявку
        public string ClientLogin { get; set; }   // для отображения
        public string Description { get; set; }
        public string Status { get; set; }        // "Новая", "Принят в работу", "Выполнена"
        public DateTime CreatedAt { get; set; }
    }
}
