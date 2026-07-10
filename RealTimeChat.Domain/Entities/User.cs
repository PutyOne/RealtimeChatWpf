namespace RealTimeChat.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Username { get; private set; }

        public User(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Meno používateľa nemôže byť prázdne.", nameof(username));

            Id = Guid.NewGuid();
            Username = username;
        }

        // for EF, ORM need empty param ctor
        protected User()
        {
            Username = null!;
        }
    }
}
