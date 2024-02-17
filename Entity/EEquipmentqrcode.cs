using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace Entity
{
    public class EEquipmentqrcode
    {
        [Key]
        public int EquipmentqrcodeId { get; set; }
        public int EquipmentId { get; set; }
        public string SerialNo { get; set; }
        public string? Model { get; set; }
        [NotMapped]
        public string? Equipmentname { get; set; }
        public string? fileName { get; set; }
        public DateTime? createdDate { get; set; }
        public DateTime? endDate { get; set; }
        public int? createdBy { get; set; }
        public string? EquipmentPicture { get; set; }
    }
}
