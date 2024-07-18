using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class NotificationRequest
    {
        public string Title { get; set; }
        public string Body { get; set; }
        public List<string> Tokens { get; set; }
        public Dictionary<string, object> Data { get; set; } // Additional parameters
    }
}
