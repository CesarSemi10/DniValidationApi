using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DniValidation.Domain.Entities
{
    public class ApiClient
    {
        public int Id { get; set; }
        public string ApiKey { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Plan { get; set; } = string.Empty;
        public int RequestsCount { get; set; }
        public int RequestLimit { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
