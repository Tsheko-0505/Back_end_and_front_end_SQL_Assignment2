//Layer 1: Creating ItemController
//Referenced from https://www.youtube.com/watch?v=6MLLzFZ6P2w
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Reflection;
using u24817938_HW02.Data;
using u24817938_HW02.Models;
using u24817938_HW02.ViewModels; //L1.2: Connect Model to controllre




namespace u24817938_HW02.Controllers
{
    public class FoodBridgeController : Controller
    {
        //This code is based on practical 6 memo for INF 272
        public List<Item> GetItems()
        {
            //Create a list to store the list values
            List<Item> items = new List<Item>();

            //I am going to create random data from the top of my head
            //I had to create a new Datetime and give a format
            //https://learn.microsoft.com/en-us/dotnet/standard/base-types/custom-date-and-time-format-strings
            

            return items;
        }

        //Let's create a user so that we can test it out post surplus 
        //This code is based on practical 6 memo for INF 272
        public List<User> GetUsers()
        {
            //Create a list to store the list values
            List<User> users = new List<User>();

            

            return users;
        }


        //Connect the Lisiting view to the controller 
        public IActionResult Listing()
        {
            //I have written the code to connect the database to the list in Data/FoodBridgeRepository
            //Now I want to send the data from that model to the controller to the view
            //This is all the lists based on all the models
            List<Category> categoryList = new List<Category>();
            List<Suburb> suburbList = new List<Suburb>();
            List<ItemType> itemTypeList = new List<ItemType>();
            List<Item> itemList = new List<Item>();


            FoodBridgeRepository FoodBridgeRepository = new FoodBridgeRepository();
            //This section will call the method from the respository and store the data in the list
            categoryList = FoodBridgeRepository.GetAllCategories();//this will get the category list and store them in cats
            suburbList = FoodBridgeRepository.GetAllSuburbs();
            itemTypeList = FoodBridgeRepository.GetAllItemTypes();
            itemList = FoodBridgeRepository.GetAllItems();


            /*
            //Connect the Itemtype from Data/FoodBridgeRepository here
            List<ItemType> itemTypeList = new List<ItemType>();

            itemTypeList = FoodBridgeRepository.GetAllItemTypes();//this will get the category list and store them in cats
            return View(itemTypeList);//this is sent to the view

            //https://www.youtube.com/watch?v=yhbpOf5xMwQ

            */

            //This is the code for view model https://www.c-sharpcorner.com/blogs/how-to-use-multiple-models-in-one-view-in-asp-net-mvc
            FoodBridgeModel viewmodel = new FoodBridgeModel();

            //Store the list in the view model object
            viewmodel.Category = categoryList;
            viewmodel.Suburb = suburbList;
            viewmodel.ItemType = itemTypeList;
            viewmodel.Item = itemList;


            //get the id of the item that the user claimed, and then get the item details based on the id
            Images image = FoodBridgeRepository.GetImages().FirstOrDefault(i => i.ImageID == 1);

            //convert the sql byte image back into a normal image
            //https://www.c-sharpcorner.com/forums/retireve-multiple-images-from-database-and-show-in-view
            if (image.ImageImage != null)
            {
                ViewBag.BackgroundImageSrc = "data:image/jpg;base64," + Convert.ToBase64String(image.ImageImage);
            }

            //return the view model which is an object that contains all the models
            return View(viewmodel);
        }

        
        public IActionResult Home()
        {
            List<Item> itemList = new List<Item>();

            FoodBridgeRepository FoodBridgeRepository = new FoodBridgeRepository();

            itemList = FoodBridgeRepository.GetAllItems();

            FoodBridgeModel viewmodel = new FoodBridgeModel();

            viewmodel.Item = itemList;

            //get the id of the item that the user claimed, and then get the item details based on the id
            Images image = FoodBridgeRepository.GetImages().FirstOrDefault(i => i.ImageID == 1);


            //convert the sql byte image back into a normal image
            //https://www.c-sharpcorner.com/forums/retireve-multiple-images-from-database-and-show-in-view
            if (image.ImageImage != null)
            {
                ViewBag.BackgroundImageSrc = "data:image/jpg;base64," + Convert.ToBase64String(image.ImageImage);
            }

            return View(viewmodel);
        }

        //Connect the Post Surplus view to the controller 
        [HttpGet] //get values from view
        public IActionResult PostSurplus(int categoryID = 1)
        {
            //I have written the code to connect the database to the list in Data/FoodBridgeRepository
            //Now I want to send the data from that model to the controller to the view
            //This is all the lists based on all the models
            List<User> userList = new List<User>();
            List<Category> categoryList = new List<Category>();
            List<Suburb> suburbList = new List<Suburb>();
            List<ItemType> itemTypeList = new List<ItemType>();
            
           

            FoodBridgeRepository FoodBridgeRepository = new FoodBridgeRepository();
            //This section will call the method from the respository and store the data in the list
            userList = FoodBridgeRepository.GetAllUsers();//this will get the category list and store them in cats
            categoryList = FoodBridgeRepository.GetAllCategories();
            suburbList = FoodBridgeRepository.GetAllSuburbs();
            itemTypeList = FoodBridgeRepository.GetAllItemTypes();
            

            //This is the code for view model https://www.c-sharpcorner.com/blogs/how-to-use-multiple-models-in-one-view-in-asp-net-mvc
            FoodBridgeModel viewmodel = new FoodBridgeModel();

            //Store the list in the view model object
            viewmodel.User = userList;
            viewmodel.Category = categoryList;
            viewmodel.Suburb = suburbList;
            viewmodel.ItemType = itemTypeList;

            //get the id of the item that the user claimed, and then get the item details based on the id
            Images image = FoodBridgeRepository.GetImages().FirstOrDefault(i => i.ImageID == 1);

            //convert the sql byte image back into a normal image
            //https://www.c-sharpcorner.com/forums/retireve-multiple-images-from-database-and-show-in-view
            if (image.ImageImage != null)
            {
                ViewBag.BackgroundImageSrc = "data:image/jpg;base64," + Convert.ToBase64String(image.ImageImage);
            }


            return View(viewmodel);
        }
        
        //code from https://www.c-sharpcorner.com/blogs/crud-operations-in-asp-net-mvc-using-adonet?srsltid=AU7gw4XIAJLYin4XooSewHd1tiH_Xt0jDpepoHKmTLENQUPQnr5XLLIa
        [HttpPost]
        public IActionResult PostSurplus(Item item, IFormFile itemimage)
        {
            //Check if the image exists: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads?view=aspnetcore-10.0
            //https://www.youtube.com/watch?v=vrbJvmonhA0

            //check if the image file is not empty
            if (itemimage != null && itemimage.Length >0)
            {
                //convert the image into a byte array
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    itemimage.CopyTo(memoryStream);
                    item.ItemImage = memoryStream.ToArray();
                }
            }

            //https://www.youtube.com/watch?v=vrbJvmonhA0

            FoodBridgeRepository FoodBridgeRepository = new FoodBridgeRepository();

            FoodBridgeRepository.InsertItem(item);

            return RedirectToAction("Listing");
        }



        [HttpGet]
        //Connect the Fund a Meal view to the controller 
        public IActionResult FundAMeal()
        {
            //This is all the lists based on all the models
            List<User> userList = new List<User>();
            List<Donation> donationList = new List<Donation>();

            FoodBridgeRepository FoodBridgeRepository = new FoodBridgeRepository();
            //This section will call the method from the respository and store the data in the list
            userList = FoodBridgeRepository.GetAllUsers();
            donationList = FoodBridgeRepository.GetDonation();

            //https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.firstordefault?view=net-10.0
            //get the id of the item that the user claimed, and then get the item details based on the id
            Images image = FoodBridgeRepository.GetImages().FirstOrDefault(i => i.ImageID == 2);

            //convert the sql byte image back into a normal image
            //https://www.c-sharpcorner.com/forums/retireve-multiple-images-from-database-and-show-in-view
            if (image.ImageImage != null)
            {
                ViewBag.ThankYouImageSrc = "data:image/jpg;base64," + Convert.ToBase64String(image.ImageImage);
            }

            //get the id of the item that the user claimed, and then get the item details based on the id
            Images image2 = FoodBridgeRepository.GetImages().FirstOrDefault(i => i.ImageID == 1);

            //convert the sql byte image back into a normal image
            //https://www.c-sharpcorner.com/forums/retireve-multiple-images-from-database-and-show-in-view
            if (image2.ImageImage != null)
            {
                ViewBag.BackgroundImageSrc = "data:image/jpg;base64," + Convert.ToBase64String(image2.ImageImage);
            }

            //This is the code for view model https://www.c-sharpcorner.com/blogs/how-to-use-multiple-models-in-one-view-in-asp-net-mvc
            FoodBridgeModel viewmodel = new FoodBridgeModel();

            //Store the list in the view model object
            viewmodel.User = userList;
            viewmodel.Donation = donationList;

            return View(viewmodel);
        }

        [HttpPost]
        public IActionResult FundAMeal(Donation donation)
        {
            //Got code from httpPost PostSurplus
            FoodBridgeRepository FoodBridgeRepository = new FoodBridgeRepository();

            //Calculate the sum of the donations so far
            // Use LINQ https://www.csharp-examples.net/linq-sum/
            int total = FoodBridgeRepository.GetDonation().Sum(d => d.DonatedAmount);

            //save it as the current cumulative donation
            donation.CumulativeDonation = total + donation.DonatedAmount;

            FoodBridgeRepository.InsertDonation(donation);



            return RedirectToAction("FundAMeal");
        }



        [HttpGet]
        public IActionResult Claim(int itemid)
        {
            List<User> userList = new List<User>();
            //connect to repository
            FoodBridgeRepository FoodBridgeRepository = new FoodBridgeRepository();

            userList = FoodBridgeRepository.GetAllUsers();

            //https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.firstordefault?view=net-10.0
            //get the id of the item that the user claimed, and then get the item details based on the id
            Item item = FoodBridgeRepository.GetAllItems().FirstOrDefault(i => i.ItemID == itemid);

            //convert the sql byte image back into a normal image
            //https://www.c-sharpcorner.com/forums/retireve-multiple-images-from-database-and-show-in-view
            if(item.ItemImage != null)
            {
                ViewBag.ImageSrc = "data:image/png;base64,"+Convert.ToBase64String(item.ItemImage);
            }

            //get the id of the item that the user claimed, and then get the item details based on the id
            Images image = FoodBridgeRepository.GetImages().FirstOrDefault(i => i.ImageID == 1);

            //convert the sql byte image back into a normal image
            //https://www.c-sharpcorner.com/forums/retireve-multiple-images-from-database-and-show-in-view
            if (image.ImageImage != null)
            {
                ViewBag.BackgroundImageSrc = "data:image/jpg;base64," + Convert.ToBase64String(image.ImageImage);
            }

            //This is the code for view model https://www.c-sharpcorner.com/blogs/how-to-use-multiple-models-in-one-view-in-asp-net-mvc
            FoodBridgeModel viewmodel = new FoodBridgeModel();

            //put the selected item in the view model
            viewmodel.Item = new List<Item> { item };
            viewmodel.User = userList;

            return View(viewmodel);
        }

        [HttpPost]
        public IActionResult Claim(int itemID, int userID)
        {
            FoodBridgeRepository repo = new FoodBridgeRepository();

            //Look up the name of the user who is claiming, to save in ItemClaimedBy
            var user = repo.GetAllUsers().FirstOrDefault(u => u.UserID == userID);
            string claimedBy = user.UserFirstName + " " + user.UserLastName;

            repo.ClaimItem(itemID, claimedBy);

            //Send the user back to the listings
            return RedirectToAction("Listing");
        }
    }
}
