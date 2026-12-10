using BrincaSpace.Models;
using Microsoft.EntityFrameworkCore;

namespace BrincaSpace.Data;

public class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Brinquedo> Brinquedos => Set<Brinquedo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Brinquedo>()
            .HasOne(l => l.Usuario)
            .WithMany(u => u.Brinquedos)
            .HasForeignKey(l => l.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
