using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class BookshelfEntity
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public string Name { get; set; } 

        public UserEntity User { get; set; } 
        public ICollection<BookshelfItemEntity> Items { get; set; } = new List<BookshelfItemEntity>();
    }

}
