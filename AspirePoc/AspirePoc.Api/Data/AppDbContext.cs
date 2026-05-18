using AspirePoc.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AspirePoc.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>().Property(c => c.DataCadastro).HasDefaultValueSql("NOW()");
        base.OnModelCreating(modelBuilder);
    }
}
