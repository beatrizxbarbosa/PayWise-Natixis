namespace PayWise.Server.Dtos.User
{
    public class UpdateUserDto
    {
        public string Email { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }
}