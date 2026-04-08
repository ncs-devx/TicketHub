export enum TicketStatus {
  Aberto = 0,
  EmAndamento = 1,
  Concluido = 2,
}

export interface Ticket {
  id: number;
  titulo: string;
  descricao: string;
  status: TicketStatus;
  dataCriacao: string;
}

export interface CreateTicketDto {
  titulo: string;
  descricao: string;
}

export interface UpdateTicketStatusDto {
  status: TicketStatus;
}
