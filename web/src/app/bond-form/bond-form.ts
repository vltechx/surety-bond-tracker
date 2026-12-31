import { CurrencyPipe } from '@angular/common';
import { HttpClient, HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Bond, BondType } from '../bond';
import { Principal } from '../principal';

@Component({
  selector: 'app-bond-form',
  imports: [CurrencyPipe, ReactiveFormsModule, RouterLink],
  templateUrl: './bond-form.html',
  styleUrl: './bond-form.css',
})
export class BondForm {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  protected readonly bondTypes: BondType[] = ['Bid', 'Performance', 'Payment'];
  protected readonly principals = httpResource<Principal[]>(() => '/api/principals');
  protected readonly saving = signal(false);
  protected readonly apiErrors = signal<string[]>([]);

  // Only simple checks here. The API owns the business rules, and its messages are shown as they are.
  protected readonly form = inject(NonNullableFormBuilder).group({
    bondNumber: ['', Validators.required],
    type: [null as BondType | null, Validators.required],
    principalId: [null as number | null, Validators.required],
    obligee: ['', Validators.required],
    bondAmount: [null as number | null, [Validators.required, Validators.min(0.01)]],
    premium: [null as number | null, [Validators.required, Validators.min(0)]],
    effectiveDate: ['', Validators.required],
    expiryDate: ['', Validators.required],
  });

  protected save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    this.apiErrors.set([]);
    this.http.post<Bond>('/api/bonds', this.form.getRawValue()).subscribe({
      next: () => this.router.navigateByUrl('/bonds'),
      error: (response: HttpErrorResponse) => {
        this.apiErrors.set(readApiErrors(response));
        this.saving.set(false);
      },
    });
  }

  protected fieldError(name: keyof typeof this.form.controls): string {
    const control = this.form.controls[name];
    if (!control.touched || control.valid) {
      return '';
    }
    return control.hasError('required') ? 'Required' : 'Amount is too low';
  }
}

/** ASP.NET Core sends broken business rules in 'detail' and invalid fields in 'errors'. */
function readApiErrors(response: HttpErrorResponse): string[] {
  const problem = response.error as { detail?: string; errors?: Record<string, string[]> } | null;
  if (problem?.errors) {
    return Object.values(problem.errors).flat();
  }
  return [problem?.detail ?? 'The bond could not be saved. Please try again.'];
}
