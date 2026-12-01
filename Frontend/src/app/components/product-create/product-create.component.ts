import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Category } from '../../models/category.model';
import { CategoryService } from '../../services/category.service';
import { ProductService } from '../../services/product.service';

@Component({
  selector: 'app-product-create',
  templateUrl: './product-create.component.html',
  styleUrls: ['./product-create.component.scss']
})
export class ProductCreateComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly categoriesApi = inject(CategoryService);
  private readonly products = inject(ProductService);
  private readonly router = inject(Router);
  categories: Category[] = [];
  saving = false;
  error = '';
  form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: ['', [Validators.required, Validators.maxLength(500)]],
    price: [null as number | null, [Validators.required, Validators.min(0)]],
    stock: [0, [Validators.required, Validators.min(0)]],
    categoryId: [null as number | null, Validators.required]
  });

  ngOnInit(): void {
    this.categoriesApi.getAll().subscribe({ next: categories => this.categories = categories });
  }

  invalid(field: string): boolean {
    const control = this.form.get(field);
    return Boolean(control && control.invalid && (control.dirty || control.touched));
  }

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.saving) return;
    const value = this.form.getRawValue();
    this.saving = true;
    this.products.create({
      name: value.name!.trim(), description: value.description!.trim(),
      price: Number(value.price), stock: Number(value.stock), categoryId: Number(value.categoryId)
    }).subscribe({
      next: () => this.router.navigateByUrl('/'),
      error: () => { this.error = 'Could not save the product. Check your Admin session and try again.'; this.saving = false; }
    });
  }
}
