using ApiExamenAzureFinalDPG.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiExamenAzureFinalDPG.Data
{
    public class CubosContext : DbContext
    {
        public CubosContext(DbContextOptions options) : base(options) { }
        public DbSet<Cubo> Cubos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<CompraCubos> CompraCubos { get; set; }
    }
}
