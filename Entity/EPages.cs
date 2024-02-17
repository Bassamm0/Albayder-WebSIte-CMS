using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class EPages
    {
        [Key]
        public int pageId { get; set; }

        public string pageName { get; set; }
        public string pageTitle { get; set; }
        public string pageContent { get; set; }

        public DateTime? endDate { get; set; }

        public int userId { get; set; }
    }
}
