namespace MiniAppAPi.Entities
{
    public class Organizer
    {
        public int OrganizerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? LogoUrl { get; set; }

        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}
