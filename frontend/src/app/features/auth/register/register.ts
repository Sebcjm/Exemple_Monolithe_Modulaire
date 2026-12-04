import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthApi } from '../../../core/auth-api';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule],
  styleUrl: './register.css',
  templateUrl: './register.html',
})
export class Register {
  private readonly formBuilder = inject(FormBuilder);
  private readonly authApi = inject(AuthApi);

  protected readonly form = this.formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    motDePasse: ['', Validators.required],
    societe: ['', Validators.required],
  });

  protected message = '';
  protected envoiEnCours = false;

  protected inscrire(): void {
    if (this.form.invalid || this.envoiEnCours) {
      return;
    }

    this.message = '';
    this.envoiEnCours = true;

    this.authApi.register(this.form.getRawValue()).subscribe({
      next: () => {
        this.message = 'Compte créé !';
        this.form.reset();
        this.envoiEnCours = false;
      },
      error: () => {
        this.message = "L'inscription a échoué. Vérifie que l'API fonctionne.";
        this.envoiEnCours = false;
      },
    });
  }
}