using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Entity
{
    public class EShippingAddress
    {
        [Key]
        public int AddressId { get; set; }
        public int UserId { get; set; }
        public string? RecipientName { get; set; }
        public string? StreetAddress { get; set; }
        public string City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        [NotMapped]
        public string? CountryName { get; set; }
        public int Country { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsDefault { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }


    }
}
