using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entity
{
    public class EmainScroll
    {
            [Key]
            public int mainScrollId { get; set; }

            public string mainScrollImage { get; set; }
            public string mainScrollContent { get; set; }

            public DateTime? endDate { get; set; }

            public int userId { get; set; }
    }
}
