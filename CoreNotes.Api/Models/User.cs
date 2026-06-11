namespace CoreNotes.Api.Models
{
    public class User
    {
        private int _id;
        private string? _name;
        private string? _surname;
        private string? _email;
        private string? _password;

        public int Id { get => _id; set => _id = value; }
        public string? Name { get => _name; set => _name = value; }
        public string? Surname { get => _surname; set => _surname = value; }
        public string? Email { get => _email; set => _email = value; }
        public string? Password { get => _password; set => _password = value; }

        public override string ToString()
        {
            return $"{ Name } { Surname }";
        }
    }
}
