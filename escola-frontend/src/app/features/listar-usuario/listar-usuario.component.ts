import { SearchOrder } from '../../core/enum/searchOrder';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { UsuarioService } from '../../core/services/usuario.service';
import { HttpErrorResponse } from '@angular/common/http';
import { ProblemDetailsResponse } from '../../core/models/problemDetailsResponse';
import { UsuarioListResponse } from '../../core/models/UsuarioListResponse';
import { DatePipe } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-listar-usuario',
  templateUrl: './listar-usuario.component.html',
  styleUrls: ['./listar-usuario.component.css'],
  imports: [DatePipe],
})
export class ListarUsuarioComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly usuarioService = inject(UsuarioService);
  private readonly router = inject(Router);
  readonly form = this.fb.group({
    nome: ['', [Validators.required, Validators.maxLength(150)]],
  });

  constructor() { }

  ngOnInit() {
  }

  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  usuarios: UsuarioListResponse[] = [];

  invalido(campo: keyof typeof this.form.controls): boolean {
    const c = this.form.controls[campo];
    return c.invalid && c.touched;
  }

  submit(pagina: number = 1, quantidade: number = 10, searchOrder: SearchOrder = SearchOrder.Asc): void {
    if (this.form.invalid || this.isLoading()) {
      this.form.markAllAsDirty();
      return;
    }

    this.errorMessage.set(null);
    this.isLoading.set(true);

    const { nome } = this.form.getRawValue();

    this.usuarioService.listar({
      pesquisa: nome!.toString(),
      pagina,
      quantidade,
      order: searchOrder
    }).subscribe({
      next: res => {
        this.isLoading.set(false);
        this.form.reset();
        this.usuarios = res ;
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(this.resolveError(err))
      }
    })
  }

  editar(id: number): void {
    this.router.navigate(['/sistema/usuario/editar', id]);
  }

  vincularPerfil(id: number): void {
    this.router.navigate(['/sistema/perfil/vincular', id]);
  }

  private resolveError(err: HttpErrorResponse): string {
    const apiError = err.error as ProblemDetailsResponse;
    if (err.status === 400 && apiError?.detail) return apiError.detail;
    if (err.status === 401 || err.status === 403) return 'Você não tem permissão para realizar esta ação.';
    if (err.status === 500) return 'Ocorreu um erro interno no servidor. Tente novamente mais tarde.';
    if (err.status === 0) return 'Não foi possível conectar ao servidor. Verifique sua conexão com a internet.';
    return 'Não foi possível Listar os usuários. Tente novamente.';
  }
}
