export interface Client {
  id?: number;
  firstName: string;
  lastName: string;
  email: string;
  nit: string;
  createdAt?: Date;
  updatedAt?: Date;
  fullName?: string;
}

export interface ClientCreate {
  firstName: string;
  lastName: string;
  email: string;
  nit: string;
}

export interface ClientUpdate {
  firstName: string;
  lastName: string;
  email: string;
  nit: string;
}
