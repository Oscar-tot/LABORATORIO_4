import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Product, ProductCreate, ProductUpdate } from '../models/product';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private readonly API_URL = 'http://localhost:5000/api/product';

  constructor(private http: HttpClient) { }

  /**
   * Obtiene todos los productos
   */
  getAll(): Observable<Product[]> {
    return this.http.get<Product[]>(this.API_URL);
  }

  /**
   * Obtiene un producto por ID
   */
  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.API_URL}/${id}`);
  }

  /**
   * Crea un nuevo producto
   */
  create(product: ProductCreate): Observable<Product> {
    return this.http.post<Product>(this.API_URL, product);
  }

  /**
   * Actualiza un producto existente
   */
  update(id: number, product: ProductUpdate): Observable<Product> {
    return this.http.put<Product>(`${this.API_URL}/${id}`, product);
  }

  /**
   * Elimina un producto
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.API_URL}/${id}`);
  }
}