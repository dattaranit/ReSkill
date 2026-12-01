import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Category } from '../../models/category.model';
import { ProductService } from '../../services/product.service';
import { CategoryService } from '../../services/category.service';

@Component({
  selector: 'app-product-edit',
  templateUrl: './product-edit.component.html',
  styleUrls: ['./product-edit.component.scss']
})
export class ProductEditComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly products = inject(ProductService);
  private readonly categoryService = inject(CategoryService);
  private readonly router = inject(Router);
  readonly productId = Number(this.route.snapshot.paramMap.get('id'));
  categories: Category[] = [];
  loading = true;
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
    this.categoryService.getAll().subscribe({ next: items => this.categories = items });
    this.products.getProduct(this.productId).subscribe({
      next: product => { this.form.patchValue(product); this.loading = false; },
      error: () => { this.error = 'This product could not be found.'; this.loading = false; }
    });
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
    this.products.update({
      productId: this.productId, name: value.name!.trim(), description: value.description!.trim(),
      price: Number(value.price), stock: Number(value.stock), categoryId: Number(value.categoryId)
    }).subscribe({
      next: () => this.router.navigateByUrl('/'),
      error: () => { this.error = 'Could not update the product. Check your Admin session and try again.'; this.saving = false; }
    });
  }
}
