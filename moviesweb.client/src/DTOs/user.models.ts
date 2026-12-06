export interface UserLogin {
    Email: string,
    Password: string
}

export interface UserRegister {
    Login: string,
    Password: string,
    ConfirmPassword: string,
    UserName: string,
    Surname: string,
    Age: number,
    Email: string,
    City?: string | null,
    FavouriteGenre?: string | null
}

export interface UserUpdate {
    Password: string,
    NewGenre?: string | null,
    NewLogin?: string | null,
    NewCity?: string | null
}

export interface PasswordUpdate {
    OldPassword: string,
    NewPassword: string
}

export interface AuthResponse {
    token: string,
    expTime: string | null
    refreshToken?: string | null,
    refreshExpiration?: string | null
}

export interface UserResponse {
    id: string,
    login: string,
    email: string,
    roles: string[],
    permissions: string[],
}

export interface AdminUserResponse {
    id: string,
    login: string,
    userName: string,
    surname: string,
    email: string | null,
    city: string | null,
    favouriteGenre: string | null,
    roles: string[],
    isBlocked: boolean
}

export interface UserProfile {
    id: string,
    login: string,
    email: string,
    userName: string,
    surname: string,
    city: string | null,
    favouriteGenre: string | null
}