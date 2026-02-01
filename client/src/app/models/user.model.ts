export interface UserDto {
  id: number;
  displayName: string;
  email: string;
  imageUrl?: string;
  token: string;
}

export interface LoginDto {
  email: string;
  password: string;
}

export interface RegisterDto {
  email: string;
  password: string;
  displayName: string;
}
