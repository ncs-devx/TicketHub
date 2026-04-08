using TicketHub.API.Models;

namespace TicketHub.API.DTOs;
// DTO utilizado para receber os dados necessários para criação de um novo chamado
// Representa apenas os campos que o cliente pode enviar na requisição
public record CreateTicketDto(string Titulo, string Descricao);
// DTO responsável por atualizar o status de um chamado existente
// Garante que apenas o campo de status seja alterado, evitando mudanças indevidas em outros dados
public record UpdateTicketStatusDto(TicketStatus Status);
