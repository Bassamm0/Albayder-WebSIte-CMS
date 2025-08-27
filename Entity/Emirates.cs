using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Entity
{
    public class Emirates
    {
        [Key]
        public int EmirateId { get; set; }
        public string EmirateNameAr { get; set; }
        public string EmirateName { get; set; }
        public int CountryId { get; set; }





    }
}
