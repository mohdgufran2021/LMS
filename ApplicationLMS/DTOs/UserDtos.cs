namespace ApplicationLMS.DTOs
{
    public class CreateUserRequest
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? Timezone { get; set; }
        public string? Locale { get; set; }
        public int UserTypeId { get; set; }
        public string? Description { get; set; }
    }
}
