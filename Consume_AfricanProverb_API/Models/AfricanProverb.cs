namespace AfricanProverAPI.Models
{
    public class AfricanProverb
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Meaning { get; set; }
        public string? Language { get; set; }

        public string? Country { get; set; }

        public string? Category { get; set; }

        public string Author { get; set; } = "Unknown";

        public DateTime DateAdded { get; set; } = DateTime.UtcNow;

        public int Likes { get; set; } = 0;
        public bool IsActive { get; set; } = true;

    }
}
