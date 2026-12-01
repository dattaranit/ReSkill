import { Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  form = this.fb.group({ username: ['', Validators.required], password: ['', Validators.required] });
  submitting = false;
  error = '';

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.submitting) return;
    this.submitting = true;
    this.error = '';
    this.auth.login({ username: this.form.controls.username.value!, password: this.form.controls.password.value! }).subscribe({
      next: () => this.router.navigateByUrl('/admin/categories'),
      error: () => { this.error = 'That sign-in did not work. Check your details and try again.'; this.submitting = false; }
    });
  }
}
