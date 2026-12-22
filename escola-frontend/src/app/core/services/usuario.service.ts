import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { UsuarioSaveRequest } from '../models/usuarioSaveRequest';
import { UsuarioSaveResponse } from '../models/usuarioSaveResponse';
import { SearchInput } from '../models/searchInput';
import { UsuarioListResponse } from '../models/UsuarioListResponse';
import { UsuarioObterResponse } from '../models/usuarioObterResponse';
import { UsuarioUpdateRequest } from '../models/usuarioUpdateRequest';

@Injectable({ providedIn: 'root' })
export class UsuarioService {
  private readonly http = inject(HttpClient);

  salvar(usuario: UsuarioSaveRequest): Observable<UsuarioSaveResponse> {
    // Kong: /auth (strip_path) -> UsuarioController [Route("Usuario")] -> [HttpPost("save")]
    return this.http.post<UsuarioSaveResponse>(`${environment.apiUrl}/login/Usuario/save`, usuario);
  }

  listar(searchInput: SearchInput): Observable<UsuarioListResponse[]> {
    // Kong: /auth (strip_path) -> UsuarioController [Route("Usuario")] -> [HttpGet("list")]
    return this.http.get<UsuarioListResponse[]>(`${environment.apiUrl}/auth/Usuario/list`, { params: searchInput as any });
  }

  obter(id: number): Observable<UsuarioObterResponse> {
    return this.http.get<UsuarioObterResponse>(`${environment.apiUrl}/auth/Usuario/${id}`);
  }

  atualizar(usuario: UsuarioUpdateRequest): Observable<void> {
    return this.http.post<void>(`${environment.apiUrl}/auth/Usuario/update`, usuario);
  }
}
