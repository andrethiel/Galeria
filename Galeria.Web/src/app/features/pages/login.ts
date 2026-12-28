import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { AlertService } from '../../core/services/alert.service';
import { ResponseHandlerService } from '../../core/services/response-handler.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
})
export class Login {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly alert = inject(AlertService);
  private readonly responseHandler = inject(ResponseHandlerService);

  protected readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    senha: ['', [Validators.required]],
  });
  protected enviando = false;

  entrar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.enviando = true;
    this.auth.login(this.form.getRawValue()).subscribe({
      next: (response) => {
        this.responseHandler.handle(response, () => {
          const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl') || '/';
          this.alert.sucesso('Login realizado com sucesso!');
          void this.router.navigateByUrl(returnUrl);
        });
      },
      error: (error) => this.responseHandler.handleErro(error),
      complete: () => (this.enviando = false),
    });
  }
}
