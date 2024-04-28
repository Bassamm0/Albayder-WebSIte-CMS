using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class ESpareparteCategory
    {
        [Key]
        public int SpareparteCategoryId { get; set; }
        public string SpareparteCategoryName { get; set; }
        public string? description { get; set; }
        public DateTime? EndDate { get; set; }
        public string fileName { get; set; }
        public string icon { get; set; }
        public int UserId { get; set; } 
    }
}
