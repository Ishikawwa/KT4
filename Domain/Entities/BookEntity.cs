namespace Domain.Entities
{
    //public class BookEntity
    //{
    //    public Guid Id { get; set; }

    //    public string Title { get; set; }

    //    public int PublicationYear { get; set; }

    //    public Guid AuthorId { get; set; }

    //    public AuthorEntity Author { get; set; }

    //    public Guid GenreId { get; set; }

    //    public GenreEntity Genre { get; set; }
    //}

    public class BookEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid GenreId { get; set; }
        public Guid AuthorId { get; set; }
        public DateTime PublishedDate { get; set; }
        public bool IsPublic { get; set; }
        public GenreEntity Genre { get; set; } 
        public AuthorEntity Author { get; set; } 

        public ICollection<ReviewEntity> Reviews { get; set; } = new List<ReviewEntity>();
    }

}
