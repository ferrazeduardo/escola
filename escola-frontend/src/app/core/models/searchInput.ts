import { SearchOrder } from '../enum/searchOrder';

export interface SearchInput {
    pagina: number;
    quantidade: number;
    order: SearchOrder;
    pesquisa: string
}