using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanbanServer.Models
{
    public class CardLogModel
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public int? CardId { get; set; }

        public string Action { get; set; }

        public int? FromStatus { get; set; }

        public int? ToStatus { get; set; }

        public string Message { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}