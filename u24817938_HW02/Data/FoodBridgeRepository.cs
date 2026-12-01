using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using u24817938_HW02.Models;

namespace u24817938_HW02.Data
{
    public class FoodBridgeRepository
    {
        //I have decided to use the ADO.NET approach over the
        //Framework entity approach because that code made more sense to me
        //The code is referenced from: https://www.youtube.com/watch?v=6MLLzFZ6P2w

        //Define connection string to database
        private SqlConnection myconnection;
        //get the connection string from Visual Stuidios 2022/Tools/Connect to Database
        public static string connectionString = " Data Source=NDAUGL\\SQLEXPRESS;Initial Catalog=FoodBridge;Integrated Security=True;Trust Server Certificate=True";
        //Create constructed 
        public FoodBridgeRepository()
        {
            myconnection = new SqlConnection(connectionString);
            /*
            string sql = "Select CategoryID, CategoryName from Category";

            //Referenced from https://www.dotnetperls.com/sqldatareader
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int CategoryID = Convert.ToInt32(reader["CategoryID"]);
                        string CategoryName = reader["CategoryName"].ToString();

                        Console.WriteLine("ID={0}, Name={1}", CategoryID, CategoryName);
                    }
                    reader.Close();
                }
            }
            */
        }
        
        //Methods to fetch category data from database and store in list
        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();

            //Create a connection to the database
            SqlCommand cmd = new SqlCommand("GetAllCategories", myconnection);
            //might get sql injections attacks if i write my queries here so i define it in storaed procedure
            //cmd.CommandType = System.Data.CommandType.StoredProcedure; In this code from the video, it 
            //uses storeprocedure and i dont want to do that so i am using the slides in S2L16&17 Session 16_17_Working_with Databases in_C#.pdf

            try
            {
                //The code is referenced from: https://www.youtube.com/watch?v=6MLLzFZ6P2w
                SqlDataAdapter adapter = new SqlDataAdapter(cmd); //pass command object

                //Create dataTable object
                DataTable dt = new DataTable();
                adapter.Fill(dt);//fills the datatable with the database data 

                //Once the datatabl is filled, loop in data to fill in list
                foreach (DataRow dr in dt.Rows)
                {
                    categories.Add(
                        new Category
                        {
                            CategoryID = Convert.ToInt32(dr["CategoryID"]),
                            CategoryName = (dr["CategoryName"]).ToString()
                        });
                }
                return categories;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                myconnection.Close();
            }
            
        }
        
        //So now that i know that the code to get the category data from the database works, i am going 
        //to apply the same code to get the ItemType
        //Create a list and i am going to all it:
        public List<ItemType> GetAllItemTypes() //this will get the categoryID value
        {


            List<ItemType> itemtypes = new List<ItemType>();//this list will store the databse values

            //The code is referenced from: https://www.youtube.com/watch?v=6MLLzFZ6P2w

            //Create a connection to the database
            SqlCommand cmd = new SqlCommand("GetAllItemTypes", myconnection);

        https://learn.microsoft.com/en-gb/answers/questions/791827/procedure-for-a-stored-procedure-function-c-deskto
            //This is a stored procedure
            cmd.CommandType = CommandType.StoredProcedure;

            

            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(cmd); //pass command object

                //Create dataTable object
                DataTable dt = new DataTable();
                adapter.Fill(dt);//fills the datatable with the database data 

                //Once the datatabl is filled, loop in data to fill in list
                foreach (DataRow dr in dt.Rows)
                {
                    itemtypes.Add(
                        new ItemType
                        {
                            ItemTypeID = Convert.ToInt32(dr["ItemTypeID"]),
                            ItemTypeName = (dr["ItemTypeName"]).ToString(),
                            CategoryID = Convert.ToInt32(dr["CategoryID"])
                        });
                }
                return itemtypes;
                //Now we go to the controller to connect the values from here to there
            }
            catch (Exception ex)
            {
                throw;
            }
            finally 
            { 
                myconnection.Close(); 
            }
        }
        
        //Create one for Suburb
        public List<Suburb> GetAllSuburbs()
        {
            List<Suburb> Suburbs = new List<Suburb>();//this list will store the databse values

            //The code is referenced from: https://www.youtube.com/watch?v=6MLLzFZ6P2w

            //Create a connection to the database
            SqlCommand cmd = new SqlCommand("GetAllSuburbs", myconnection);

            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(cmd); //pass command object

                //Create dataTable object
                DataTable dt = new DataTable();
                adapter.Fill(dt);//fills the datatable with the database data 

                //Once the datatabl is filled, loop in data to fill in list
                foreach (DataRow dr in dt.Rows)
                {
                    Suburbs.Add(
                        new Suburb
                        {
                            SuburbID = Convert.ToInt32(dr["SuburbID"]),
                            SuburbName = (dr["SuburbName"]).ToString()
                        });
                }
                return Suburbs;
                //Now we go to the controller to connect the values from here to there
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                myconnection.Close();
            }
        }

        

        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();//this list will store the databse values

            //The code is referenced from: https://www.youtube.com/watch?v=6MLLzFZ6P2w

            //Create a connection to the database
            SqlCommand cmd = new SqlCommand("GetAllUsers", myconnection);

            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(cmd); //pass command object

                //Create dataTable object
                DataTable dt = new DataTable();
                adapter.Fill(dt);//fills the datatable with the database data 

                //Once the datatabl is filled, loop in data to fill in list
                foreach (DataRow dr in dt.Rows)
                {
                    users.Add(
                        new User
                        {
                            UserID = Convert.ToInt32(dr["UserID"]),
                            UserFirstName = (dr["UserFirstName"]).ToString(),
                            UserLastName = (dr["UserLastName"]).ToString(),
                            UserPhoneNumber = Convert.ToInt32(dr["UserPhoneNumber"])
                        });
                }
                return users;
                //Now we go to the controller to connect the values from here to there
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                myconnection.Close();
            }

            //This will create the items and store them in the database

        }

        public void InsertItem (Item item)
        {
            //https://www.c-sharpcorner.com/blogs/crud-operations-in-asp-net-mvc-using-adonet?srsltid=AU7gw4XIAJLYin4XooSewHd1tiH_Xt0jDpepoHKmTLENQUPQnr5XLLIa
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                //uploading image to database https://www.youtube.com/watch?v=gKF7j4560I4
                string query = "INSERT INTO Item(ItemUser,ItemCategory,ItemSuburb,ItemStorage,ItemName,ItemBestBeforeData,ItemQuantity," +
                               "ItemNote,ItemImage,ItemStatus)" +
                               "VALUES(@ItemUser,@ItemCategory,@ItemSuburb,@ItemStorage,@ItemName,@ItemBestBeforeData,@ItemQuantity," +
                               "@ItemNote,@ItemImage,@ItemStatus)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ItemUser", item.ItemUser);
                cmd.Parameters.AddWithValue("@ItemCategory", item.ItemCategory);
                cmd.Parameters.AddWithValue("@ItemSuburb", item.ItemSuburb);
                cmd.Parameters.AddWithValue("@ItemStorage", item.ItemStorage);
                cmd.Parameters.AddWithValue("@ItemName", item.ItemName);
                cmd.Parameters.AddWithValue("@ItemBestBeforeData", item.ItemBestBeforeData);
                cmd.Parameters.AddWithValue("@ItemQuantity", item.ItemQuantity);
                //https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/null-coalescing-operator
                //since there is not item open input, it will be null
                //so to not let the null give an error, we add that 
                cmd.Parameters.AddWithValue("@ItemNote", item.ItemNote ?? "");
                cmd.Parameters.AddWithValue("@ItemImage", item.ItemImage);
                cmd.Parameters.AddWithValue("@ItemStatus", item.ItemStatus ?? "Available");

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Item> GetAllItems()
        {
            List<Item> items = new List<Item>();//this list will store the databse values

            //The code is referenced from: https://www.youtube.com/watch?v=6MLLzFZ6P2w

            //Create a connection to the database
            SqlCommand cmd = new SqlCommand("GetAllItems", myconnection);

            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(cmd); //pass command object

                //Create dataTable object
                DataTable dt = new DataTable();
                adapter.Fill(dt);//fills the datatable with the database data 

                //Once the datatabl is filled, loop in data to fill in list
                foreach (DataRow dr in dt.Rows)
                {
                    items.Add(
                        new Item
                        {
                            ItemID = Convert.ToInt32(dr["ItemID"]),
                            ItemUser = (dr["ItemUser"]).ToString(),
                            ItemCategory = (dr["ItemCategory"]).ToString(),
                            ItemSuburb = (dr["ItemSuburb"]).ToString(),
                            ItemStorage = (dr["ItemStorage"]).ToString(),
                            ItemName = (dr["ItemName"]).ToString(),
                            ItemBestBeforeData = Convert.ToDateTime(dr["ItemBestBeforeData"]),
                            ItemQuantity = Convert.ToInt32(dr["ItemQuantity"]),
                            ItemNote = (dr["ItemNote"]).ToString(),
                            //saves byte as byte[] https://www.c-sharpcorner.com/article/adding-and-retrieving-images-from-a-sql-server-table?srsltid=AU7gw4Wj6lpWXou9FyzCnH0Xux2sIHNBrfQy6UIOEzddCrhI-brB2VE5
                            //if not item has been uploaded, enter a null value in the database 
                            ItemImage = dr["ItemImage"] == DBNull.Value ? null : (byte[])dr["ItemImage"],
                            ItemStatus = (dr["ItemStatus"]).ToString(),
                            ItemClaimedBy = (dr["ItemClaimedBy"]).ToString()
                        });
                }
                return items;
                //Now we go to the controller to connect the values from here to there
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                myconnection.Close();
            }

            //This will create the items and store them in the database

        }

        public List<Donation> GetDonation()
        {
            List<Donation> donations = new List<Donation>();//this list will store the databse values

            //The code is referenced from: https://www.youtube.com/watch?v=6MLLzFZ6P2w

            //Create a connection to the database
            SqlCommand cmd = new SqlCommand("GetDonation", myconnection);

            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(cmd); //pass command object

                //Create dataTable object
                DataTable dt = new DataTable();
                adapter.Fill(dt);//fills the datatable with the database data 

                //Once the datatabl is filled, loop in data to fill in list
                foreach (DataRow dr in dt.Rows)
                {
                    donations.Add(
                        new Donation
                        {
                            DonationID = Convert.ToInt32(dr["DonationID"]),
                            DonatedAmount = Convert.ToInt32(dr["DonatedAmount"]),
                            DonationUser = (dr["DonationUser"]).ToString(),
                            CumulativeDonation = Convert.ToInt32(dr["CumulativeDonation"])
                        });
                }
                return donations;
                //Now we go to the controller to connect the values from here to there
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                myconnection.Close();
            }

            //This will create the items and store them in the database

        }

        public void InsertDonation(Donation donation)
        {
            //https://www.c-sharpcorner.com/blogs/crud-operations-in-asp-net-mvc-using-adonet?srsltid=AU7gw4XIAJLYin4XooSewHd1tiH_Xt0jDpepoHKmTLENQUPQnr5XLLIa
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                //uploading image to database https://www.youtube.com/watch?v=gKF7j4560I4
                string query = "INSERT INTO Donation(DonatedAmount,DonationUser,CumulativeDonation)" +
                               "VALUES(@DonatedAmount,@DonationUser,@CumulativeDonation)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@DonatedAmount", donation.DonatedAmount);
                cmd.Parameters.AddWithValue("@DonationUser", donation.DonationUser);
                cmd.Parameters.AddWithValue("@CumulativeDonation", donation.CumulativeDonation);


                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Images> GetImages()
        {
            List<Images> images = new List<Images>();//this list will store the databse values

            //The code is referenced from: https://www.youtube.com/watch?v=6MLLzFZ6P2w

            //Create a connection to the database
            SqlCommand cmd = new SqlCommand("GetImages", myconnection);

            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(cmd); //pass command object

                //Create dataTable object
                DataTable dt = new DataTable();
                adapter.Fill(dt);//fills the datatable with the database data 

                //Once the datatabl is filled, loop in data to fill in list
                foreach (DataRow dr in dt.Rows)
                {
                    images.Add(
                        new Images
                        {
                            ImageID = Convert.ToInt32(dr["ImageID"]),
                            ImageName = (dr["ImageName"]).ToString(),
                            //saves byte as byte[] https://www.c-sharpcorner.com/article/adding-and-retrieving-images-from-a-sql-server-table?srsltid=AU7gw4Wj6lpWXou9FyzCnH0Xux2sIHNBrfQy6UIOEzddCrhI-brB2VE5
                            //if not item has been uploaded, enter a null value in the database 
                            ImageImage = dr["ImageImage"] == DBNull.Value ? null : (byte[])dr["ImageImage"]
                        });
                }
                return images;
                //Now we go to the controller to connect the values from here to there
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                myconnection.Close();
            }

            //This will create the items and store them in the database

        }

        public void ClaimItem (int itemID, string claimedBy)
        {
            //https://www.c-sharpcorner.com/blogs/crud-operations-in-asp-net-mvc-using-adonet
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                //Only update if the item is still Available, so two people cannot claim the same item
                string query = "UPDATE Item SET ItemStatus = @ItemStatus, ItemClaimedBy = @ItemClaimedBy " +
                               "WHERE ItemID = @ItemID AND ItemStatus = 'Available'";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ItemStatus", "Claimed");
                cmd.Parameters.AddWithValue("@ItemClaimedBy", claimedBy);
                cmd.Parameters.AddWithValue("@ItemID", itemID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
