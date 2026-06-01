using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TareaSemanal_3.Models
{
    public class PedidosModel
    {
        [Key]
        public int PedidoId { get; set; }

        [Required]
        [StringLength(100)]
        public string Descripcion { get; set; }

        [Required]
        public DateTime FechaPedido { get; set; } = DateTime.Now;

        [Required]
        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [Required]
        [StringLength(30)]
        public string Estado { get; set; }

        // Clave foránea
        public int ClienteId { get; set; }

        [ForeignKey("ClienteId")]
        [ValidateNever]
        public ClientesModel? Cliente { get; set; }
    }
}
