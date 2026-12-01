import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { Category } from '../../models/category.model';
import { CategoryService } from '../../services/category.service';

@Component({
  selector: 'app-category-management',
  templateUrl: './category-management.component.html',
  styleUrls: ['./category-management.component.scss']
})
export class CategoryManagementComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(CategoryService);
  categories: Category[] = [];
  editingId: number | null = null;
  loading = true;
  saving = false;
  error = '';
  form = this.fb.group({ name: ['', [Validators.required, Validators.maxLength(80)]] });

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading = true;
    this.api.getAll().subscribe({
      next: categories => { this.categories = categories; this.loading = false; },
      error: () => { this.error = 'Categories could not be loaded.'; this.loading = false; }
    });
  }

  edit(category: Category): void {
    this.editingId = category.categoryId;
    this.form.patchValue({ name: category.name });
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  cancelEdit(): void { this.editingId = null; this.form.reset(); }

  save(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.saving) return;
    this.saving = true;
    this.error = '';
    const name = this.form.controls.name.value!.trim();
    const request: Observable<unknown> = this.editingId === null
      ? this.api.create(name)
      : this.api.update({ categoryId: this.editingId, name });
    request.subscribe({
      next: () => { this.saving = false; this.cancelEdit(); this.load(); },
      error: () => { this.saving = false; this.error = 'Could not save this category. Check your Admin session.'; }
    });
  }

  remove(category: Category): void {
    const productCount = category.products?.length ?? 0;
    const warning = productCount
      ? `This category contains ${productCount} products. Deleting it will also delete those products.`
      : `Delete the ${category.name} category?`;
    if (!confirm(warning)) return;
    this.api.delete(category.categoryId).subscribe({
      next: () => this.load(),
      error: () => this.error = 'Could not delete this category.'
    });
  }
}
