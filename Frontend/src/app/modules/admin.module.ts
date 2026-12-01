import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from '../guards/auth.guard';
import { AdminShellComponent } from '../components/admin-shell/admin-shell.component';
import { ProductCreateComponent } from '../components/product-create/product-create.component';
import { ProductEditComponent } from '../components/product-edit/product-edit.component';
import { CategoryManagementComponent } from '../components/category-management/category-management.component';

const routes: Routes = [{
  path: '', component: AdminShellComponent, canActivate: [AuthGuard], children: [
    { path: '', redirectTo: 'categories', pathMatch: 'full' },
    { path: 'products/new', component: ProductCreateComponent },
    { path: 'products/:id/edit', component: ProductEditComponent },
    { path: 'categories', component: CategoryManagementComponent }
  ]
}];

@NgModule({
  declarations: [AdminShellComponent, ProductCreateComponent, ProductEditComponent, CategoryManagementComponent],
  imports: [CommonModule, FormsModule, ReactiveFormsModule, RouterModule.forChild(routes)]
})
export class AdminModule {}
