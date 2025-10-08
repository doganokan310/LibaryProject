namespace LibaryProject.Entites
{
    public class Tag
    {
        public string TagName { get; set; }
        //Relational Properties
        public virtual ICollection<BookTag> BookTags { get; set; }
    }
}
