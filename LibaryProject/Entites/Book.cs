using System;

namespace LibaryProject.Entites
{
    public class Book
    {
        public string Name { get; set; }
        public int? ShelfId { get; set; }
        public int? CategoryId { get; set; }
        public int? AuthorId { get; set; }
        //Relational Properties
        public virtual Shelf Shelf { get; set; }
        public virtual Category Category { get; set; }
        public virtual Author Author { get; set; }
        public virtual ICollection<BookTag> BookTags { get; set; }

    }
}
