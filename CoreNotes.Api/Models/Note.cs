namespace CoreNotes.Api.Models
{
    public class Note
    {
        private int _id;
        private string? _title;
        private string? _description;
        private DateTime _createdAt;
        private DateTime _updatedAt;
        private int _userId;

        public int Id { get => _id; set => _id = value; }
        public string? Title { get => _title; set => _title = value; }
        public string? Description { get => _description; set => _description = value; }
        public DateTime CreatedAt { get => _createdAt; set => _createdAt = value; }
        public DateTime UpdatedAt { get => _updatedAt; set => _updatedAt = value; }
        public int UserId { get => _userId; set => _userId = value; }

        public override string ToString()
        {
            return $"{ Title }: { Description }";
        }
    }
}
