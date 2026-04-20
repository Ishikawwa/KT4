using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Repositories;

namespace Persistence
{
    public class ApplicationContext : DbContext
    {
        public DbSet<BookEntity> Books { get; set; }
        public DbSet<GenreEntity> Genres { get; set; }
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<AuthorEntity> Authors { get; set; }
        public DbSet<ReviewEntity> Reviews { get; set; }
        public DbSet<CommentEntity> Comments { get; set; }
        public DbSet<BookshelfEntity> Bookshelves { get; set; }
        public DbSet<BookshelfItemEntity> BookshelfItems { get; set; }
        public DbSet<SubscriptionEntity> Subscriptions { get; set; }
        public DbSet<ReadingProgressEntity> ReadingProgresses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=admin");
        }
    }
}


//public class TEst(LibraryRepository repository)
//{
//    public void AddLibrary(string name, string Address)
//    {
//        LibraryEntity library = new LibraryEntity()
//        {
//            Id = Guid.NewGuid(),
//            Name = name,
//            Address = Address,
//        };

//        repository.AddLibrary(library);
//    }
//}