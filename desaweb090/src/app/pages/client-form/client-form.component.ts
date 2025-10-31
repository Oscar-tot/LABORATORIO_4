import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { Client, ClientCreate, ClientUpdate } from '../../models/client';
import { ClientService } from '../../services/client.service';

@Component({
  selector: 'app-client-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './client-form.component.html',
  styleUrl: './client-form.component.css'
})
export class ClientFormComponent implements OnInit {
  clientForm: FormGroup;
  isEditMode = false;
  clientId: number | null = null;
  loading = false;
  submitting = false;

  constructor(
    private fb: FormBuilder,
    private clientService: ClientService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.clientForm = this.createForm();
  }

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.isEditMode = true;
        this.clientId = +params['id'];
        this.loadClient();
      }
    });
  }

  private createForm(): FormGroup {
    return this.fb.group({
      firstName: ['', [Validators.required, Validators.maxLength(50)]],
      lastName: ['', [Validators.required, Validators.maxLength(50)]],
      email: ['', [Validators.email, Validators.maxLength(100)]],
      nit: ['', [Validators.required, Validators.maxLength(20)]]
    });
  }

  private loadClient(): void {
    if (this.clientId) {
      this.loading = true;
      this.clientService.getById(this.clientId).subscribe({
        next: (client) => {
          this.clientForm.patchValue({
            firstName: client.firstName,
            lastName: client.lastName,
            email: client.email,
            nit: client.nit
          });
          this.loading = false;
        },
        error: (error) => {
          console.error('Error loading client:', error);
          this.loading = false;
          alert('Error al cargar los datos del cliente');
          this.router.navigate(['/clients']);
        }
      });
    }
  }

  onSubmit(): void {
    if (this.clientForm.valid) {
      this.submitting = true;
      
      const formValue = this.clientForm.value;
      
      if (this.isEditMode && this.clientId) {
        const updateData: ClientUpdate = formValue;
        this.clientService.update(this.clientId, updateData).subscribe({
          next: () => {
            this.submitting = false;
            alert('Cliente actualizado exitosamente');
            this.router.navigate(['/clients']);
          },
          error: (error) => {
            console.error('Error updating client:', error);
            this.submitting = false;
            alert('Error al actualizar el cliente: ' + (error.error?.message || error.message));
          }
        });
      } else {
        const createData: ClientCreate = formValue;
        this.clientService.create(createData).subscribe({
          next: () => {
            this.submitting = false;
            alert('Cliente creado exitosamente');
            this.router.navigate(['/clients']);
          },
          error: (error) => {
            console.error('Error creating client:', error);
            this.submitting = false;
            alert('Error al crear el cliente: ' + (error.error?.message || error.message));
          }
        });
      }
    } else {
      this.markFormGroupTouched();
    }
  }

  private markFormGroupTouched(): void {
    Object.keys(this.clientForm.controls).forEach(key => {
      const control = this.clientForm.get(key);
      control?.markAsTouched();
    });
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.clientForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  getFieldError(fieldName: string): string {
    const field = this.clientForm.get(fieldName);
    if (field?.errors) {
      if (field.errors['required']) return 'Este campo es requerido';
      if (field.errors['maxlength']) return `Máximo ${field.errors['maxlength'].requiredLength} caracteres`;
      if (field.errors['email']) return 'Formato de email inválido';
    }
    return '';
  }

  onCancel(): void {
    this.router.navigate(['/clients']);
  }
}
