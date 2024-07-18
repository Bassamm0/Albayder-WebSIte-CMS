using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace Entity
{
    public class EUserDevices
    {

        [Key]
        public int userDeviceId { get; set; }

        public int deviceId { get; set; }
        public int userId { get; set; }
     
        public DateTime? EndDate { get; set; }

    }
}
