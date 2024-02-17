using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class Esupplier
    {
        [Key]
        public int supplierId { get; set; }

        public string supplierName { get; set; }

        public DateTime? endDate { get; set; }

        public int userId { get; set; }
    }
}
