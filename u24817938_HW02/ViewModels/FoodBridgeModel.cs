using u24817938_HW02.Models;
using System.Collections.Generic; //https://www.c-sharpcorner.com/blogs/how-to-use-multiple-models-in-one-view-in-asp-net-mvc

namespace u24817938_HW02.ViewModels
{
    public class FoodBridgeModel
    {
        /*The purpose of thie ViewModel is each view can only contain 1 instance of a model
        This is a problem because i am more than one model
        -Solution: I am creating this view model which will contain multiple instances of models 
        then i code the view, i can reference this single view model which will contain all the models
        */

        //Code from https://www.youtube.com/watch?v=NfUccG5faBQ&t=288s
        public IEnumerable<Category> Category { get; set; }
        public IEnumerable<ItemType> ItemType { get; set; }
        public IEnumerable<Suburb> Suburb { get; set; }
        public IEnumerable<Item> Item { get; set; }
        public IEnumerable<User> User { get; set; }
        public IEnumerable<Donation> Donation { get; set; }
        //now, go to the view and reference this
        public IEnumerable<Images> Images { get; set; }
        //I need to add a list that will add the 
    }
}
