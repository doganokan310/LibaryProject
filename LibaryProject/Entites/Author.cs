namespace LibaryProject.Entites
{
    public class Author
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        //Relational Properties
        public virtual ICollection<Book> Books { get; set; }
    }
}
