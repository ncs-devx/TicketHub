import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Ticket, TicketStatus } from '../../models/ticket.model';
import { TicketService } from '../../services/ticket.service';
import { TicketFormComponent } from '../ticket-form/ticket-form.component';

@Component({
  selector: 'app-ticket-list',
  standalone: true,
  imports: [CommonModule, TicketFormComponent],
  templateUrl: './ticket-list.component.html',
  styleUrls: ['./ticket-list.component.css'],
})
export class TicketListComponent implements OnInit {
  tickets: Ticket[] = [];
  filtroAtual: TicketStatus | 'todos' = 'todos';
  carregando = true;
  erro = '';

  readonly TicketStatus = TicketStatus;

  readonly statusLabel: Record<TicketStatus, string> = {
    [TicketStatus.Aberto]: 'Aberto',
    [TicketStatus.EmAndamento]: 'Em Andamento',
    [TicketStatus.Concluido]: 'Concluído',
  };

  constructor(private ticketService: TicketService) {}

  ngOnInit(): void {
    this.carregarTickets();
  }

  carregarTickets(): void {
    this.carregando = true;
    this.ticketService.getAll().subscribe({
      next: (tickets) => {
        this.tickets = tickets;
        this.carregando = false;
      },
      error: () => {
        this.erro = 'Não foi possível conectar à API.';
        this.carregando = false;
      },
    });
  }

  get ticketsFiltrados(): Ticket[] {
    if (this.filtroAtual === 'todos') return this.tickets;
    return this.tickets.filter((t) => t.status === this.filtroAtual);
  }

  get totalAbertos(): number {
    return this.tickets.filter((t) => t.status === TicketStatus.Aberto).length;
  }

  get totalConcluidos(): number {
    return this.tickets.filter((t) => t.status === TicketStatus.Concluido)
      .length;
  }

  filtrar(valor: TicketStatus | 'todos'): void {
    this.filtroAtual = valor;
  }

  alterarStatus(id: number, status: TicketStatus): void {
    this.ticketService.updateStatus(id, { status }).subscribe({
      next: () => this.carregarTickets(),
      error: () => alert('Erro ao atualizar status.'),
    });
  }

  concluir(id: number): void {
    this.alterarStatus(id, TicketStatus.Concluido);
  }

  onTicketCriado(): void {
    this.carregarTickets();
  }

  formatarData(data: string): string {
    return new Date(data).toLocaleString('pt-BR');
  }
}
