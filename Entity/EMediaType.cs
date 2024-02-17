using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class EMediaType
    {
        public int mediaTypeId { get; set; }

         public string mediaName { get; set; }
       
    }
}
