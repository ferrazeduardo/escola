import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { NgSelectComponent } from '@ng-select/ng-select';
import { PerfilService } from '../../core/services/perfil.service';
import { Perfil } from '../../core/models/listPerfilOutput';
import { ActivatedRoute } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { UsuarioService } from '../../core/services/usuario.service';
import { ProblemDetailsResponse } from '../../core/models/problemDetailsResponse';
import { UsuarioListResponse } from '../../core/models/UsuarioListResponse';


@Component({
  selector: 'app-usuario-perfil',
  imports: [ReactiveFormsModule, NgSelectComponent],
  templateUrl: './usuario-perfil.component.html',
  styleUrls: ['./usuario-perfil.component.css']
})
export class UsuarioPerfilComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly perfilService = inject(PerfilService);
  private readonly usuarioService = inject(UsuarioService);
  private readonly route = inject(ActivatedRoute);
  readonly isLoading = signal(false);
  readonly perfis = signal<Perfil[]>([]);
  private usuario: UsuarioListResponse | null = null;

  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);
  readonly usuarioId = signal<number | null>(null);

  readonly form = this.fb.nonNullable.group({
    perfilIds: [[] as number[], Validators.required],
  });

  constructor() { }

  ngOnInit() {
    this.usuarioId.set(Number(this.route.snapshot.paramMap.get('id')));
    this.listPerfil();
    this.carregarUsuario(this.usuarioId()!);
  }

  listPerfil() {
    this.isLoading.set(true);
    this.perfilService.list().subscribe({
      next: (result) => {
        this.perfis.set(result.perfis);
        this.isLoading.set(false);
      },
      error: (error) => {
        this.isLoading.set(false);
        this.errorMessage.set('Erro ao carregar perfis: ' + error.message);
      }
    });
  }

  private carregarUsuario(id: number): void {
    this.isLoading.set(true);

    this.usuarioService.obter(id).subscribe({
      next: res => {
        this.isLoading.set(false);
        this.usuario = res.usuario;
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(this.resolveErrorUsuario(err));
      }
    });
  }

  submit(): void {
    this.errorMessage.set(null);
    this.successMessage.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { perfilIds } = this.form.getRawValue();
    const usuarioId = this.usuarioId()!;

    this.isLoading.set(true);
    this.perfilService.vincular(usuarioId, perfilIds).subscribe({
      next: () => {
        this.isLoading.set(false);
        this.successMessage.set('Perfis salvos com sucesso.');
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(this.resolveErrorUsuario(err));
      }
    });
  }

  private resolveErrorUsuario(err: HttpErrorResponse): string {
    const apiError = err.error as ProblemDetailsResponse;
    if (err.status === 400 && apiError?.detail) return apiError.detail;
    if (err.status === 404) return 'Usuário não encontrado.';
    if (err.status === 401 || err.status === 403) return 'Você não tem permissão para realizar esta ação.';
    if (err.status === 500) return 'Ocorreu um erro interno no servidor. Tente novamente mais tarde.';
    if (err.status === 0) return 'Não foi possível conectar ao servidor. Verifique sua conexão com a internet.';
    return 'Não foi possível salvar o usuário. Tente novamente.';
  }

}
