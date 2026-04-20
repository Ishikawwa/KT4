namespace Domain.Entities
{
    public class AuthorEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int BirthdayYear { get; set; }

        public ICollection<BookEntity> Books { get; set; } = new List<BookEntity>();
    }
}
