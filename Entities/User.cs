namespace JwtAuthDotnet10.Entities
{
    public class User
    {
        public int Id { set; get; }
        public string Username { get; set; } = string.Empty;
        public string PwdHash { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string? RefreshToken { get; set; }

        public DateTime? RefreshExpiryTime { get; set; }
    }
}
