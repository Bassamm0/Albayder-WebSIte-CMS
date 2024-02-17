using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class EProducts
    {
        [Key]
        public int productId { get; set; }
        public string productName { get; set; }
        public string productCode { get; set; }
        public string productDescription { get; set; }
        public string? brief { get; set; }
        public int? supplierId { get; set; }
        public int productCategoryId { get; set; }
        public int? inventeryId { get; set; }
        public decimal Price { get; set; }
        public DateTime createdDate { get; set; }
        public DateTime? endDate { get; set; }
        public int? ProductSubcategoryId { get; set; }
        public int userId { get; set; }
        [NotMapped]
        public string? productCategoryName { get; set; }
        [NotMapped]
        public string? ProductSubcategoryName { get; set; }
        [NotMapped]
        public List<EproductMedia>? lProductMedia { get; set; }


    }
}
