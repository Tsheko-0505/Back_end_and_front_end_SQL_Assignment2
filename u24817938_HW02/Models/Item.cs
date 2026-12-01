//Layer 1: Creating the basic MVC layout
//L1.1: Created an Item model
namespace u24817938_HW02.Models
{
    public class Item
    {
        //L1.1.1 Create objects
        public int ItemID { get; set; }
        public string ItemUser { get; set; }
        public string ItemCategory { get; set; }
        public string ItemSuburb {  get; set; }
        public string ItemStorage { get; set; }
        public string ItemName { get; set; }
        public DateTime ItemBestBeforeData { get; set; }
        public int ItemQuantity {  get; set; }
        public string ItemNote { get; set; }
        //Data type for sql image https://learn.microsoft.com/en-us/dotnet/framework/data/adonet/sql-server-data-type-mappings
        public byte []? ItemImage { get; set; }
        //Item status shows whether item is claimed ot not. 1 is available, 0 is claimed
        public string ItemStatus {  get; set; }

        public string ItemClaimedBy { get; set; }

        //Referenced from INF272/Lecture Semester 2/Week 5: session18/INF272_LINQ_MVC.zip file
        //Navigation Property
        public ICollection<ItemType> ItemTypes { get; set; }
            = new List<ItemType>();
    }
    //Next is to create the ItemController and SQL database in SQL Server Management Studio 22
}
