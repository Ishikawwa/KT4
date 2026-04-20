namespace Domain.Entities
{
    public class GenreEntity
    {
        public Guid Id { get; set; }

        public string Name { get; set; } 

        public ICollection<BookEntity> Books { get; set; } = new List<BookEntity>();
    }
}
