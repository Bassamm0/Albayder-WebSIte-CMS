using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Entity
{
    public class EserviceCategory
    {
        [Key]
        public int serviceCategoryId { get; set; }
        public string serviceCategoryName { get; set; }
        public string fileName { get; set; }
        public string headerFile { get; set; }
        public string description { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
