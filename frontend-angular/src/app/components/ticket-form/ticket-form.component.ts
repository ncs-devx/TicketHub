import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TicketService } from '../../services/ticket.service';
import { Ticket } from '../../models/ticket.model';

@Component({
  selector: 'app-ticket-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './ticket-form.component.html',
  styleUrls: ['./ticket-form.component.css'],
})
export class TicketFormComponent {
  @Output() ticketCriado = new EventEmitter<Ticket>();

  titulo = '';
  descricao = '';
  carregando = false;
  erro = '';

  constructor(private ticketService: TicketService) {}

  submit(): void {
    if (!this.titulo.trim() || !this.descricao.trim()) {
      this.erro = 'Preencha título e descrição.';
      return;
    }

    this.carregando = true;
    this.erro = '';

    this.ticketService
      .create({ titulo: this.titulo.trim(), descricao: this.descricao.trim() })
      .subscribe({
        next: (ticket) => {
          this.titulo = '';
          this.descricao = '';
          this.carregando = false;
          this.ticketCriado.emit(ticket);
        },
        error: () => {
          this.erro = 'Erro ao criar chamado. Tente novamente.';
          this.carregando = false;
        },
      });
  }
}
