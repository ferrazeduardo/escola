import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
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
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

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
  readonly usuarioId = signal<number | null>(null);
  readonly editando = computed(() => this.usuarioId() !== null);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) return;

    this.usuarioId.set(id);
    this.form.controls.dataNascimento.disable();
    this.form.controls.email.disable();
    this.form.controls.senha.disable();
    this.form.controls.confirmarSenha.disable();
    this.carregarUsuario(id);
  }

  invalido(campo: keyof typeof this.form.controls): boolean {
    const c = this.form.controls[campo];
    return c.invalid && c.touched;
  }

  submit(): void {
    if (this.form.invalid || this.isLoading()) {
      this.form.markAllAsTouched();
      return;
    }

    this.errorMessage.set(null);
    this.successMessage.set(null);

    if (this.editando()) {
      this.atualizar();
    } else {
      this.cadastrar();
    }
  }

  cancelar(): void {
    this.router.navigate(['/sistema/usuario/listar']);
  }

  private carregarUsuario(id: number): void {
    this.isLoading.set(true);

    this.usuarioService.obter(id).subscribe({
      next: res => {
        this.isLoading.set(false);
        this.form.patchValue({
          nome: res.usuario.nome,
          cpf: res.usuario.cpf,
          dataNascimento: res.usuario.dataNascimento?.substring(0, 10),
          email: res.usuario.email,
        });
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(this.resolveError(err));
      }
    });
  }

  private cadastrar(): void {
    const redeId = this.authService.redeId();
    if (!redeId) {
      this.errorMessage.set('Não foi possível identificar a sua rede. Faça login novamente.');
      return;
    }

    this.isLoading.set(true);

    const { nome, cpf, dataNascimento, email, senha } = this.form.getRawValue();

    this.usuarioService.salvar({
      nome: nome!.trim(),
      cpf: cpf!.replace(/\D/g, ''),
      dataNascimento: dataNascimento!,
      email: email!.trim(),
      senha: senha!,
      redeId: redeId,
    }).subscribe({
      next: () => {
        this.isLoading.set(false);
        this.successMessage.set('Usuário cadastrado com sucesso!');
        this.form.reset();
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(this.resolveError(err));
      }
    });
  }

  private atualizar(): void {
    this.isLoading.set(true);

    const { nome, cpf } = this.form.getRawValue();

    this.usuarioService.atualizar({
      usuarioId: this.usuarioId()!,
      nome: nome!.trim(),
      cpf: cpf!.replace(/\D/g, ''),
    }).subscribe({
      next: () => {
        this.isLoading.set(false);
        this.successMessage.set('Usuário atualizado com sucesso!');
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(this.resolveError(err));
      }
    });
  }

  private resolveError(err: HttpErrorResponse): string {
    const apiError = err.error as ProblemDetailsResponse;
    if (err.status === 400 && apiError?.detail) return apiError.detail;
    if (err.status === 404) return 'Usuário não encontrado.';
    if (err.status === 401 || err.status === 403) return 'Você não tem permissão para realizar esta ação.';
    if (err.status === 500) return 'Ocorreu um erro interno no servidor. Tente novamente mais tarde.';
    if (err.status === 0) return 'Não foi possível conectar ao servidor. Verifique sua conexão com a internet.';
    return 'Não foi possível salvar o usuário. Tente novamente.';
  }
}
