using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
	public class ENews
	{
		[Key]
		public int newsId { get; set; }
		public string title { get; set; }
		public string brief { get; set; }
		public string? details { get; set; }
		public string? fileName { get; set; }
		public DateTime? endDate { get; set; }
		
		public DateTime createdDate { get; set; }
	}
}
