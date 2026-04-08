using System.ComponentModel.DataAnnotations;

namespace TicketHub.API.Models;

public enum TicketStatus
{
    Aberto,
    EmAndamento,
    Concluido
}

public class Ticket
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Descricao { get; set; } = string.Empty;

    public TicketStatus Status { get; set; } = TicketStatus.Aberto;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
