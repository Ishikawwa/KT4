using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class BookshelfItemEntity
    {
        public Guid Id { get; set; }

        public Guid BookshelfId { get; set; }
        public Guid BookId { get; set; }

        public BookshelfEntity Bookshelf { get; set; }
        public BookEntity Book { get; set; } 
    }

}
