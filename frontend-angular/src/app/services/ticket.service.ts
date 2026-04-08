import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  Ticket,
  CreateTicketDto,
  UpdateTicketStatusDto,
} from '../models/ticket.model';

@Injectable({
  providedIn: 'root',
})
export class TicketService {
  //testar local
  //private readonly apiUrl = 'http://localhost:5000/tickets';
  //Porta do Docker
  private readonly apiUrl = 'http://localhost:8080/tickets';

  constructor(private http: HttpClient) {}

  getAll(): Observable<Ticket[]> {
    return this.http.get<Ticket[]>(this.apiUrl);
  }

  create(dto: CreateTicketDto): Observable<Ticket> {
    return this.http.post<Ticket>(this.apiUrl, dto);
  }

  updateStatus(id: number, dto: UpdateTicketStatusDto): Observable<Ticket> {
    return this.http.put<Ticket>(`${this.apiUrl}/${id}`, dto);
  }
}
