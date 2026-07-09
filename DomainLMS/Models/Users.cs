namespace DomainLMS.Models
{
    public class Users
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string? Timezone { get; set; }
        public string? Locale { get; set; }
        public bool EmailNotifications { get; set; }
        public int UserTypeId { get; set; }
        public bool Status { get; set; }
        public string PasswordHash { get; set; }
        public string? Description { get; set; }
        public decimal? Credits { get; set; }
        public DateTime? DeactivationDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}