using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class EsparepartMedia
    {
        [Key]
        public int sparepartMediaId { get; set; }

        public int sparepartId { get; set; }
        public string thumbFileName { get; set; }
        public string fileName { get; set; }
        public int mediaTypeId { get; set; }
        public DateTime? endDate { get; set; }
        public int userId { get; set; }
    }
}
