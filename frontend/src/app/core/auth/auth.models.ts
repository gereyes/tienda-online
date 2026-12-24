export interface Sesion {
  token: string;
  expiraEn: string;
  email: string;
  rol: 'Admin' | 'Cliente';
}

export interface DatosLogin {
  email: string;
  password: string;
}

export interface DatosRegistro extends DatosLogin {
  nombre: string;
  apellidos: string;
  direccion: string;
}
