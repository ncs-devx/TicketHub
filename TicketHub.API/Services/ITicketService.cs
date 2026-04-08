using TicketHub.API.DTOs;
using TicketHub.API.Models;

namespace TicketHub.API.Services;

public interface ITicketService
{
    Task<IEnumerable<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(int id);
    Task<Ticket> CreateAsync(CreateTicketDto dto);
    Task<Ticket?> UpdateStatusAsync(int id, UpdateTicketStatusDto dto);
}
