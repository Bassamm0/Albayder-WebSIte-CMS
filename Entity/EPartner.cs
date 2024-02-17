using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class EPartner
    {
        [Key]
        public int PartnerId { get; set; }

        public string fileName { get; set;}
        public string URL { get; set;}
        public int UserId { get; set; }

        public DateTime? endDate { get; set;}
    }
}
