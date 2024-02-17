using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class ESpareParts
    {
        [Key]
        public int sparepartId { get; set; }
        public string sparepartCode { get; set; }

        public string sparepartName { get; set; }
        public string sparepartDescription { get; set; }
		public string? brief { get; set; }
        public int? supplierId { get; set; }
        public int? inventeryId { get; set; }
        public decimal Price { get; set; }
        public DateTime createdDate { get; set; }
        public DateTime? endDate { get; set; }
        public int userId { get; set; }
        [NotMapped]
        public string? supplierName { get; set; }
        [NotMapped]
        public int? quantity { get; set; }
 
        [NotMapped]
        public List<EsparepartMedia>? lSpareMedia { get; set; }
  
        public int? SpareparteCategoryId { get; set; }
        [NotMapped]
        public string? SpareparteCategoryName { get; set; }
        [NotMapped]
        public string? fileName { get; set; }
		[NotMapped]
		public string? description { get; set; }
	}
}
