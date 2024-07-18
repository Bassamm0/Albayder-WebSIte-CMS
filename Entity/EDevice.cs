using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Entity
{
    public class EDevice
    {
        [Key]
        public int deviceId { get; set; }
        public string deviceUniqueId { get; set; }
        public string deviceName { get; set; }
        public string fcmToken { get; set; }

        public DateTime createdDate { get; set; }
        public DateTime? EndDate { get; set; }



    }
}
