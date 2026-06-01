using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TareaSemanal_3.Models;

namespace TareaSemanal_3.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<ClientesModel> Clientes { get; set; }
        public DbSet<PedidosModel> Pedidos { get; set; }
        public DbSet<FacturaModel> Facturas { get; set; }
    }
}
