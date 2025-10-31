import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Client, ClientCreate, ClientUpdate } from '../models/client';

@Injectable({
  providedIn: 'root'
})
export class ClientService {
  private readonly API_URL = 'http://localhost:5000/api/client';

  constructor(private http: HttpClient) { }

  /**
   * Obtiene todos los clientes
   */
  getAll(): Observable<Client[]> {
    return this.http.get<Client[]>(this.API_URL);
  }

  /**
   * Obtiene un cliente por ID
   */
  getById(id: number): Observable<Client> {
    return this.http.get<Client>(`${this.API_URL}/${id}`);
  }

  /**
   * Crea un nuevo cliente
   */
  create(client: ClientCreate): Observable<Client> {
    return this.http.post<Client>(this.API_URL, client);
  }

  /**
   * Actualiza un cliente existente
   */
  update(id: number, client: ClientUpdate): Observable<Client> {
    return this.http.put<Client>(`${this.API_URL}/${id}`, client);
  }

  /**
   * Elimina un cliente
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.API_URL}/${id}`);
  }

  /**
   * Busca clientes por término de búsqueda
   */
  search(searchTerm: string): Observable<Client[]> {
    const params = new HttpParams().set('searchTerm', searchTerm);
    return this.http.get<Client[]>(`${this.API_URL}/search`, { params });
  }
}