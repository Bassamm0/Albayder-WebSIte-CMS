using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Einquiry
    {
        [Key]
        public int inquiryId { get; set; }
        public string firstName { get; set; }
        public string email { get; set; }
        public string message { get; set; }
        public string? mobile { get; set; }
        public string? company { get; set; }
        public int productId { get; set; }
        public int sparepartId { get; set; }
        public int type { get; set; }
        public DateTime? Enddate { get; set; }

        [NotMapped]
        public EProducts? product { get; set; }
        [NotMapped]
        public ESpareParts? part { get; set; }

    }
}
