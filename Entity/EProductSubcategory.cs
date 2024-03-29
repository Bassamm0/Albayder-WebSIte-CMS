using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class EProductSubcategory
    {
        [Key]
        public int ProductSubcategoryId { get; set; }

        public int productCategoryId { get; set; }
        public string ProductSubcategoryName { get; set; }
        public DateTime? endDate { get; set; }
        public int userId { get; set; }
        public  string subCategoryThumb { get; set; }
        public string subDescription { get; set; }


        [NotMapped]
        public List<EProducts>? lProducts { get; set; }
        [NotMapped]
        public string? fileName { get; set; }
		[NotMapped]
		public string? description { get; set; }

	}
}
