using PayWise.Server.Models;

namespace PayWise.Server.Dtos.User
{
    public class UpdateUserDto
    {
        public string? Email { get; set; }
        public string? UserName { get; set; }

        public UserRole? UserRole { get; set; }
        public UserStatus? UserStatus { get; set; }
        public string? Phone { get; set; }

        public string? Nif { get; set; }
    }
}