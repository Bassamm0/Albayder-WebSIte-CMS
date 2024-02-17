using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class Einventery
    {
        [Key]
        public int inventeryId { get; set; }

        public int quantity { get; set; }
       
        public DateTime? endDate { get; set; }
        public DateTime createdDate { get; set; }
        public int userId { get; set; }
    }
}
