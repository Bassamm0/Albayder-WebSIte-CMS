using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class ENotifications
    {
        [Key]
        public int NotificationId { get; set; }
        public int UserID { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string Data { get; set; }
        public DateTime SentTime { get; set; }
        public DateTime? ReceivedTime { get; set; }
        public string Status { get; set; }
        public int? DeviceId { get; set; }
        public string FCMToken { get; set; }
        public DateTime? endDate { get; set; }
    }
}
