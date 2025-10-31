import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Client } from '../../models/client';
import { ClientService } from '../../services/client.service';

@Component({
  selector: 'app-client-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './client-list.component.html',
  styleUrl: './client-list.component.css'
})
export class ClientListComponent implements OnInit {
  clients: Client[] = [];
  loading = false;
  searchTerm = '';

  constructor(private clientService: ClientService) { }

  ngOnInit(): void {
    this.loadClients();
  }

  loadClients(): void {
    this.loading = true;
    this.clientService.getAll().subscribe({
      next: (clients) => {
        this.clients = clients;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading clients:', error);
        this.loading = false;
      }
    });
  }

  searchClients(): void {
    if (this.searchTerm.trim() === '') {
      this.loadClients();
      return;
    }

    this.loading = true;
    this.clientService.search(this.searchTerm).subscribe({
      next: (clients) => {
        this.clients = clients;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error searching clients:', error);
        this.loading = false;
      }
    });
  }

  deleteClient(client: Client): void {
    if (client.id && confirm(`¿Estás seguro de que quieres eliminar a ${client.firstName} ${client.lastName}?`)) {
      this.clientService.delete(client.id).subscribe({
        next: () => {
          this.clients = this.clients.filter(c => c.id !== client.id);
        },
        error: (error) => {
          console.error('Error deleting client:', error);
          alert('Error al eliminar el cliente');
        }
      });
    }
  }

  clearSearch(): void {
    this.searchTerm = '';
    this.loadClients();
  }
}
