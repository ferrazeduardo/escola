import { Component, inject, OnInit, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { UsuarioService } from '../../core/services/usuario.service';
import { AuthService } from '../../core/services/auth.service';
import { HttpErrorResponse } from '@angular/common/http';
import { ProblemDetailsResponse } from '../../core/models/problemDetailsResponse';

function senhasIguais(group: AbstractControl): ValidationErrors | null {
  const senha = group.get('senha')?.value;
  const confirmar = group.get('confirmarSenha')?.value;
  return senha && confirmar && senha !== confirmar ? { senhasDiferentes: true } : null;
}

@Component({
  selector: 'app-cadastro-usuario',
  templateUrl: './cadastro-usuario.component.html',
  imports: [ReactiveFormsModule],
})
export class CadastroUsuarioComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly usuarioService = inject(UsuarioService);
  private readonly authService = inject(AuthService);
  constructor() { }
  ngOnInit() {
  }

  readonly form = this.fb.group({
    nome: ['', [Validators.required, Validators.maxLength(150)]],
    cpf: ['', [Validators.required, Validators.pattern(/^\d{3}\.?\d{3}\.?\d{3}-?\d{2}$/)]],
    dataNascimento: ['', [Validators.required]],
    email: ['', [Validators.required, Validators.email]],
    senha: ['', [Validators.required, Validators.minLength(6)]],
    confirmarSenha: ['', [Validators.required]],
  }, { validators: senhasIguais });

  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  invalido(campo: keyof typeof this.form.controls): boolean {
    const c = this.form.controls[campo];
    return c.invalid && c.touched;
  }

  submit(): void {
    if(this.form.invalid || this.isLoading()){
      this.form.markAllAsTouched();
      return;
    }

    const redeId = this.authService.redeId();
    if (!redeId) {
      this.errorMessage.set('Não foi possível identificar a sua rede. Faça login novamente.');
      return;
    }

    this.errorMessage.set(null);
    this.isLoading.set(true);
    this.successMessage.set(null);

    const {nome, cpf, dataNascimento, email, senha} = this.form.getRawValue();

    this.usuarioService.salvar({
      nome: nome!.trim(),
      cpf: cpf!.replace(/\D/g, ''),
      dataNascimento: dataNascimento!,
      email: email!.trim(),
      senha: senha!,
      redeId: redeId,
    }).subscribe({
      next: res => {
        this.isLoading.set(false);
        this.successMessage.set('Usuário cadastrado com sucesso!');
        this.form.reset();
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(this.resolveError(err));
      }
    })
  }

  private resolveError(err: HttpErrorResponse): string {
    const apiError = err.error as ProblemDetailsResponse;
    if(err.status === 400 && apiError?.detail) return apiError.detail;
    if(err.status === 401 || err.status === 403) return 'Você não tem permissão para realizar esta ação.';
    if(err.status === 500) return 'Ocorreu um erro interno no servidor. Tente novamente mais tarde.';
    if(err.status === 0) return 'Não foi possível conectar ao servidor. Verifique sua conexão com a internet.';
    return 'Não foi possível cadastrar o usuário. Tente novamente.';
  }


}
