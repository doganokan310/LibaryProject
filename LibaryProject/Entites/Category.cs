namespace LibaryProject.Entites
{
    public class Category
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
        //Relational Properties
        public virtual ICollection<Book> Books { get; set; }

    }
}
