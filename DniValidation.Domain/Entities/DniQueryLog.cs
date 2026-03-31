using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DniValidation.Domain.Entities
{
    public class DniQueryLog
    {
        public Guid Id { get; set; }
        public string Dni { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int ClientId { get; set; }
    }
}
