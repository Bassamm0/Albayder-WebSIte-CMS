using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class EofferService
    {
        [Key]
        public int offerServiceId { get; set; }
        public int? serviceCategoryId { get; set; }
        public string offerServiceName { get; set; }
        public string offerServiceContent { get; set; }
        public string? fileName { get; set; }

        public DateTime? endDate { get; set; }
        [NotMapped]
        public string? serviceCategoryName { get; set; }
        [NotMapped]
        public string? headerFile { get; set; }
        public int userId { get; set; }
    }
}
