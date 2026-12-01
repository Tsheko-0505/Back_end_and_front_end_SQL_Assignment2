//Layer 1: Creating the basic MVC layout
//L1.1: Created an ItemType model

//import this to use the [key] function
using System.ComponentModel.DataAnnotations;

namespace u24817938_HW02.Models
{
    public class ItemType
    {
        [Key]
        public int ItemTypeID { get; set; }
        public string ItemTypeName { get; set; }

        //Category is the Foreign Key
        public int CategoryID { get; set; }

        //Navigate using the category property
        public virtual Category Category { get; set; }
    }
}
