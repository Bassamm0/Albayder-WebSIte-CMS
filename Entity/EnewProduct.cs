using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class EnewProduct
    {
        [Key]
        public int newProductId { get; set; }

        public int productId { get; set; }


        public DateTime endDate { get; set; }

        public int userId { get; set; }

        [NotMapped]
        public EProducts? oEProducts { get; set; }
    }
}
