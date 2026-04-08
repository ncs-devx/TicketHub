using Microsoft.EntityFrameworkCore;
using TicketHub.API.Data;
using TicketHub.API.DTOs;
using TicketHub.API.Models;

namespace TicketHub.API.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _context;

    public TicketService(AppDbContext context)
    {
        _context = context;
    }
    // Retorna todos os chamados cadastrados no sistema,
    // ordenando do mais recente para o mais antigo
    public async Task<IEnumerable<Ticket>> GetAllAsync()
    {
        return await _context.Tickets
            .OrderByDescending(t => t.DataCriacao)
            .ToListAsync();
    }
    // Busca um chamado pelo seu identificador único
    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets.FindAsync(id);
    }
    // Cria um novo chamado com status inicial "Aberto"
    // e registra a data em UTC para evitar inconsistências de fuso horário
    public async Task<Ticket> CreateAsync(CreateTicketDto dto)
    {
        var ticket = new Ticket
        {
            Titulo = dto.Titulo.Trim(),
            Descricao = dto.Descricao.Trim(),
            Status = TicketStatus.Aberto,
            DataCriacao = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return ticket;
    }
    // Atualiza apenas o status do chamado,
    // mantendo as demais informações originais preservadas
    public async Task<Ticket?> UpdateStatusAsync(int id, UpdateTicketStatusDto dto)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket is null)
            return null;

        ticket.Status = dto.Status;
        await _context.SaveChangesAsync();

        return ticket;
    }
}
