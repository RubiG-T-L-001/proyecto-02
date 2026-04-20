namespace EquinoxBE.Dto
{
    public class UserResponse
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string? Email { get; set; }
        public string? Rol {  get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
