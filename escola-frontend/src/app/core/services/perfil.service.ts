import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { SearchInput } from '../models/searchInput';
import { SearchPerfilOutput } from '../models/searchPerfilOutput';

@Injectable({
  providedIn: 'root'
})
export class PerfilService {

  private readonly http = inject(HttpClient);

  search(searchInput: SearchInput): Observable<SearchPerfilOutput[]> {
    return this.http.post<SearchPerfilOutput[]>(`${environment.apiUrl}/auth/perfil`, searchInput);
  }

}
