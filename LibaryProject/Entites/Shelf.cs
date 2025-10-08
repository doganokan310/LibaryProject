namespace LibaryProject.Entites
{
    public class Shelf
    {
        public string ShelfNo { get; set; }
        public int? RoomId { get; set; }
        //Relational Properties
        public virtual Room Room { get; set; }
        public virtual ICollection<Book> Books { get; set; }
    }
}
