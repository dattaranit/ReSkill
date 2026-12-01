export interface Product {
  productId: number;
  name: string;
  description: string;
  price: number;
  stock: number;
  categoryId: number;
}

export interface ProductPage {
  items: Product[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface ProductQuery {
  page: number;
  pageSize: number;
  sortBy: string;
  sortOrder: 'asc' | 'desc';
  categoryId?: number;
}
