using DesafioUnicont.Models;
using Microsoft.EntityFrameworkCore;

namespace DesafioUnicont.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<NfModel>? NotaFiscal { get; set; }
    }
}
