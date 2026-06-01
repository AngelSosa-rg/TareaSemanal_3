using System.ComponentModel.DataAnnotations;

namespace TareaSemanal_3.Models
{
    public class ClientesModel
    {
        [Key]
        public int ClienteId { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombres { get; set; }

        [Required]
        [StringLength(50)]
        public string Apellidos { get; set; }

        [Required]
        [StringLength(10)]
        public string Cedula { get; set; }

        [Required]
        [StringLength(15)]
        public string Telefono { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(150)]
        public string Direccion { get; set; }

        [Required]
        [StringLength(50)]
        public string Ciudad { get; set; }

        [Required]
        [StringLength(50)]
        public string Provincia { get; set; }

        [Required]
        [StringLength(50)]
        public string Pais { get; set; }

        [Required]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        [StringLength(20)]
        public string Genero { get; set; }

        [StringLength(20)]
        public string EstadoCivil { get; set; }

        [StringLength(100)]
        public string Ocupacion { get; set; }

        [StringLength(100)]
        public string Empresa { get; set; }

        [StringLength(20)]
        public string EstadoCliente { get; set; } = "Activo";

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relaciones
        public ICollection<PedidosModel>? Pedidos { get; set; }
        public ICollection<FacturaModel>? Facturas { get; set; }
    }
}
