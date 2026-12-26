import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { SearchInput } from '../models/searchInput';
import { ListPerfilOutput } from '../models/listPerfilOutput';

@Injectable({
  providedIn: 'root'
})
export class PerfilService {

  private readonly http = inject(HttpClient);

  list(): Observable<ListPerfilOutput> {
    return this.http.get<ListPerfilOutput>(`${environment.apiUrl}/auth/perfil`);
  }

  vincular(usuarioId: number, perfilIds: number[]): Observable<void> {
    return this.http.post<void>(`${environment.apiUrl}/auth/perfil/vincular`, { usuarioId, perfilIds });
  }

}
