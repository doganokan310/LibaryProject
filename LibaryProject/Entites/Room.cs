using System;

namespace LibaryProject.Entites
{
    public class Room
    {
        public string RoomTitle { get; set; }
        //Relational Properties
        public virtual ICollection<Shelf> Shelves { get; set; }
    }
}
