using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class EwebSettings
    {
        [Key]
        public int webSettingId { get; set; }

        public string value { get; set; }
        public string parameter { get; set; }

        public DateTime? endDate { get; set; }

        public int userId { get; set; }
    }
}
