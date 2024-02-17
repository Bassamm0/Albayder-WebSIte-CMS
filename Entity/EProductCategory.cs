using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class EProductCategory
    {
        [Key]
        public int productCategoryId { get; set; }
        public string productCategoryName { get; set; }
        public DateTime createdDate { get; set; }
        public DateTime? endDate { get; set; }
        public int userId { get; set; }
        public string fileName { get; set; }
        public string? description { get; set; }
        [NotMapped]
        public List<EProducts>? lProducts { get; set; }

    }
}
