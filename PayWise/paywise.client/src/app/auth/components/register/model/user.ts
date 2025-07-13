import { UserRole } from "../enum/user-role.enum";

export interface User {
    userId: number;
    userName: string;
    email: string;
    phone?: string;
    userRole: UserRole;
}