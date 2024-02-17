using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class EproductMedia
    {
        [Key]
        public int productMediaId { get; set; }

        public int productId { get; set; }
        public string thumbFileName { get; set; }
        public string fileName { get; set; }
        public int mediaTypeId { get; set; }
        public DateTime? endDate { get; set; }
        public int userId { get; set; }
    }
}
