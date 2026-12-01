//Layer 1: Creating the basic MVC layout
//L1.1: Created an Category model
namespace u24817938_HW02.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        //Category is parent entity to item type, so therefore category will be a FK in itemtype
        //Connect category to itemtype
        public virtual ICollection<ItemType> ItemTypes { get; set; }
            = new List<ItemType>();

    }
}
