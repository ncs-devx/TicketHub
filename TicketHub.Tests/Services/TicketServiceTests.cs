using Microsoft.EntityFrameworkCore;
using TicketHub.API.Data;
using TicketHub.API.DTOs;
using TicketHub.API.Models;
using TicketHub.API.Services;
using Xunit;

namespace TicketHub.Tests.Services;

public class TicketServiceTests
{
    private AppDbContext CriarContextoEmMemoria()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_DeveCriarTicketComStatusAberto()
    {
        // Arrange
        var context = CriarContextoEmMemoria();
        var service = new TicketService(context);
        var dto = new CreateTicketDto("Erro no sistema", "Sistema não carrega ao logar.");

        // Act
        var ticket = await service.CreateAsync(dto);

        // Assert
        Assert.NotNull(ticket);
        Assert.Equal("Erro no sistema", ticket.Titulo);
        Assert.Equal(TicketStatus.Aberto, ticket.Status);
    }

    [Fact]
    public async Task GetAllAsync_DeveRetornarTodosOsTickets()
    {
        // Arrange
        var context = CriarContextoEmMemoria();
        var service = new TicketService(context);
        await service.CreateAsync(new CreateTicketDto("Ticket 1", "Descrição 1"));
        await service.CreateAsync(new CreateTicketDto("Ticket 2", "Descrição 2"));

        // Act
        var tickets = await service.GetAllAsync();

        // Assert
        Assert.Equal(2, tickets.Count());
    }

    [Fact]
    public async Task GetByIdAsync_DeveRetornarTicketCorreto()
    {
        // Arrange
        var context = CriarContextoEmMemoria();
        var service = new TicketService(context);
        var criado = await service.CreateAsync(new CreateTicketDto("Impressora offline", "Impressora do 2º andar não responde."));

        // Act
        var ticket = await service.GetByIdAsync(criado.Id);

        // Assert
        Assert.NotNull(ticket);
        Assert.Equal(criado.Id, ticket!.Id);
    }

    [Fact]
    public async Task GetByIdAsync_DeveRetornarNullQuandoNaoEncontrado()
    {
        // Arrange
        var context = CriarContextoEmMemoria();
        var service = new TicketService(context);

        // Act
        var ticket = await service.GetByIdAsync(999);

        // Assert
        Assert.Null(ticket);
    }

    [Fact]
    public async Task UpdateStatusAsync_DeveAtualizarStatusCorretamente()
    {
        // Arrange
        var context = CriarContextoEmMemoria();
        var service = new TicketService(context);
        var criado = await service.CreateAsync(new CreateTicketDto("VPN instável", "Conexão cai a cada 10 minutos."));
        var dto = new UpdateTicketStatusDto(TicketStatus.Concluido);

        // Act
        var atualizado = await service.UpdateStatusAsync(criado.Id, dto);

        // Assert
        Assert.NotNull(atualizado);
        Assert.Equal(TicketStatus.Concluido, atualizado!.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_DeveRetornarNullQuandoTicketNaoExiste()
    {
        // Arrange
        var context = CriarContextoEmMemoria();
        var service = new TicketService(context);
        var dto = new UpdateTicketStatusDto(TicketStatus.EmAndamento);

        // Act
        var resultado = await service.UpdateStatusAsync(999, dto);

        // Assert
        Assert.Null(resultado);
    }
}