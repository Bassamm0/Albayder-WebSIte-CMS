using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class ERequestVisit
    {
        [Key]
        public int requestVisitId { get; set; }
        public string company { get; set; }
        public string note { get; set; }
        public int statusId { get; set; }
        public DateTime creationDate { get; set; }
        public DateTime requestVisitDate { get; set; }
        public int SiteVistTypeId { get; set; }
        public int UserId { get; set; }
        public DateTime? endDate { get; set; }

        [NotMapped]
        public string? StatusName { get; set; }
        [NotMapped]
        public string? VistTypeName { get; set; }



    }
}
