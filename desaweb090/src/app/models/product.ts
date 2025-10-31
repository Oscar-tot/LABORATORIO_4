export interface Product {
  id?: number;
  name: string;
  createdAt?: Date;
  updatedAt?: Date;
}

export interface ProductCreate {
  name: string;
}

export interface ProductUpdate {
  name: string;
}
