using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TareaSemanal_3.Models
{
    public class FacturaModel
    {
        [Key]
        public int FacturaId { get; set; }

        [Required]
        public DateTime FechaFactura { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal IVA { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [StringLength(30)]
        public string MetodoPago { get; set; }

        [StringLength(30)]
        public string EstadoFactura { get; set; } = "Pagada";

        // Clave foránea
        public int ClienteId { get; set; }

        [ForeignKey("ClienteId")]
        [ValidateNever]
        public ClientesModel? Cliente { get; set; }
    }
}
