using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ReadingProgressEntity
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public Guid BookId { get; set; }

        public int CurrentPage { get; set; }
        public int ProgressPercent { get; set; }

        public DateTime LastUpdated { get; set; }

        public UserEntity User { get; set; } 
        public BookEntity Book { get; set; }
    }

}
