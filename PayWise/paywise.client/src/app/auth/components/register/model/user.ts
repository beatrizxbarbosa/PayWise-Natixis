import { UserRole } from "../enum/user-role.enum";
import { UserStatus } from "../enum/user-status.enum";

export interface UpdateUserRequest {
    userId: number;
    userName: string;
    email: string;
    phone: string;
    userRole: UserRole;
    userStatus: UserStatus;
}