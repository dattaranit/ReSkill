import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Product, ProductPage, ProductQuery } from '../models/product.model';

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly url = `${environment.apiUrl}/products`;

  constructor(private readonly http: HttpClient) {}

  getProducts(query: ProductQuery): Observable<ProductPage> {
    let params = new HttpParams()
      .set('page', query.page)
      .set('pageSize', query.pageSize)
      .set('sortBy', query.sortBy)
      .set('sortOrder', query.sortOrder);
    if (query.categoryId !== undefined) params = params.set('categoryId', query.categoryId);
    return this.http.get<ProductPage>(this.url, { params });
  }

  getProduct(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.url}/${id}`);
  }

  create(product: Omit<Product, 'productId'>): Observable<Product> {
    return this.http.post<Product>(this.url, product);
  }

  update(product: Product): Observable<void> {
    return this.http.put<void>(`${this.url}/${product.productId}`, product);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
