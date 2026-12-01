import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Category } from '../models/category.model';

@Injectable({ providedIn: 'root' })
export class CategoryService {
  private readonly url = `${environment.apiUrl}/categories`;

  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<Category[]> { return this.http.get<Category[]>(this.url); }
  create(name: string): Observable<Category> { return this.http.post<Category>(this.url, { name }); }
  update(category: Category): Observable<void> {
    return this.http.put<void>(`${this.url}/${category.categoryId}`, category);
  }
  delete(id: number): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }
}
