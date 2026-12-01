import { Component, OnInit } from '@angular/core';
import { finalize } from 'rxjs';
import { Category } from '../../models/category.model';
import { Product, ProductPage } from '../../models/product.model';
import { AuthService } from '../../services/auth.service';
import { CategoryService } from '../../services/category.service';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-product-list',
  templateUrl: './product-list.component.html',
  styleUrls: ['./product-list.component.scss']
})
export class ProductListComponent implements OnInit {
  readonly Math = Math;
  categories: Category[] = [];
  result: ProductPage = { items: [], page: 1, pageSize: 10, totalCount: 0, totalPages: 0 };
  page = 1;
  pageSize = 10;
  categoryId = '';
  sortBy = 'name';
  sortOrder: 'asc' | 'desc' = 'asc';
  loading = true;
  isAdmin = false;
  error = '';

  constructor(
    private readonly products: ProductService,
    private readonly categoryService: CategoryService,
    private readonly auth: AuthService
  ) {}

  ngOnInit(): void {
    this.categoryService.getAll().subscribe({ next: items => this.categories = items });
    this.auth.isAdmin$.subscribe(value => this.isAdmin = value);
    this.loadProducts();
  }

  loadProducts(preserveScrollPosition = false): void {
    const scrollPosition = preserveScrollPosition ? window.scrollY : null;
    this.loading = true;
    this.error = '';
    this.products.getProducts({
      page: this.page,
      pageSize: this.pageSize,
      sortBy: this.sortBy,
      sortOrder: this.sortOrder,
      ...(this.categoryId ? { categoryId: Number(this.categoryId) } : {})
    }).pipe(finalize(() => {
      this.loading = false;
      if (scrollPosition !== null) {
        requestAnimationFrame(() => window.scrollTo(0, scrollPosition));
      }
    })).subscribe({
      next: page => this.result = page,
      error: () => this.error = 'We could not load products. Check that the API is running and try again.'
    });
  }

  filterByCategory(): void { this.page = 1; this.loadProducts(); }

  sort(field: string): void {
    if (this.sortBy === field) this.sortOrder = this.sortOrder === 'asc' ? 'desc' : 'asc';
    else { this.sortBy = field; this.sortOrder = 'asc'; }
    this.page = 1;
    this.loadProducts();
  }

  changeSort(value: string): void {
    const [field, order] = value.split(':');
    this.sortBy = field;
    this.sortOrder = order as 'asc' | 'desc';
    this.page = 1;
    this.loadProducts();
  }

  pageBack(): void { if (this.page > 1) { this.page--; this.loadProducts(true); } }
  pageForward(): void { if (this.page < this.result.totalPages) { this.page++; this.loadProducts(true); } }

  categoryName(id: number): string {
    return this.categories.find(category => category.categoryId === id)?.name ?? 'Uncategorized';
  }

  categoryIcon(id: number): string {
    return ['✳', '⌁', '⌂', '↗', '▤'][((id - 1) % 5 + 5) % 5];
  }

  remove(product: Product): void {
    if (!confirm(`Remove ${product.name}? This cannot be undone.`)) return;
    this.products.delete(product.productId).subscribe({
      next: () => this.loadProducts(),
      error: () => this.error = 'The product could not be removed.'
    });
  }
}
