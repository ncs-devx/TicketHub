using Microsoft.AspNetCore.Mvc;
using TicketHub.API.DTOs;
using TicketHub.API.Services;

namespace TicketHub.API.Controllers;

[ApiController]
[Route("tickets")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    // Controller responsável por expor os endpoints de gerenciamento de chamados (tickets)
    // Atua como camada de entrada, delegando a lógica de negócio para o serviço
    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    // GET /tickets
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tickets = await _ticketService.GetAllAsync();
        return Ok(tickets);
    }

    // GET /tickets/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ticket = await _ticketService.GetByIdAsync(id);
        if (ticket is null)
            return NotFound(new { message = $"Ticket {id} não encontrado." });

        return Ok(ticket);
    }

    // POST /tickets
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Titulo) || string.IsNullOrWhiteSpace(dto.Descricao))
            return BadRequest(new { message = "Título e descrição são obrigatórios." });

        if (dto.Titulo.Length > 100 || dto.Descricao.Length > 500)
            return BadRequest(new { message = "Título: máx. 100 caracteres. Descrição: máx. 500 caracteres." });

        var ticket = await _ticketService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

    // PUT /tickets/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTicketStatusDto dto)
    {
        var ticket = await _ticketService.UpdateStatusAsync(id, dto);
        if (ticket is null)
            return NotFound(new { message = $"Ticket {id} não encontrado." });

        return Ok(ticket);
    }
}
