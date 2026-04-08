using Microsoft.EntityFrameworkCore;
using TicketHub.API.Models;

namespace TicketHub.API.Data;
// DbContext responsável por gerenciar a conexão com o banco de dados
// e mapear as entidades da aplicação para suas respectivas tabelas
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Titulo).IsRequired().HasMaxLength(100);
            entity.Property(t => t.Descricao).IsRequired().HasMaxLength(500);
            entity.Property(t => t.Status).HasConversion<string>();
        });
    }
}
