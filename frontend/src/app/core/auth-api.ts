import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { RegisterRequest } from '../features/auth/models/register-request';

export interface AccountResponse {
  id: number;
  email: string;
  societe: string;
}

@Injectable({ providedIn: 'root' })
export class AuthApi {
  private readonly http = inject(HttpClient);

  register(request: RegisterRequest) {
    return this.http.post<AccountResponse>(
      'http://localhost:5167/api/register',
      request
    );
  }
}