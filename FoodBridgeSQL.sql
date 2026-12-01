--Referenced from 'INF214 Pracial Homework 1 Solution'
--References from 'INF272 practical 7, provided Prac_7_data.sql'
--Deletes database if exists so that database prevents a error that the 'FoodBridge' database already exists
--Layer 2: Create database
Use master
Go

If exists (Select * from sys.databases where name = 'FoodBridge')
Drop database FoodBridge
Go

--If the database does not exist, create it:
Create database FoodBridge
Go

--Use the database to prevent error that tables could not be found using master database
Use FoodBridge
Go

drop table Item
--Table Creation: Category, Item Type, Suburb, and Storage
Create table Item
(
	ItemID int identity (1,1) Primary Key Not Null,
	ItemUser varchar(50) not null,
	ItemCategory varchar(50) not null,
	ItemSuburb varchar(50) not null,
	ItemStorage varchar(50) not null,
	ItemName varchar (50) not null,
	ItemBestBeforeData Date not null,
	ItemQuantity int not null,
	ItemNote varchar (255) not null,
	ItemImage image,
	ItemStatus varchar(50),
	ItemClaimedBy varchar(50) null
)
--Category is a parent entity 
Create table Category 
(
	CategoryID int identity (1,1) Primary Key Not Null,
	CategoryName varchar (50) not null
)

--Item Type a the child entity of Category, add primary key of category
Create table ItemType 
(
	ItemTypeID int identity (1,1) Primary Key,
	ItemTypeName varchar (50) not null,
	CategoryID int References Category(CategoryID)
)

--Seperate tables 
Create table Suburb
(
	SuburbID int identity (1,1) Primary Key Not Null,
	SuburbName varchar (50) not null
)

Create table Storage
(
	StorageID int identity (1,1) Primary Key Not Null,
	StorageName varchar (50) not null
)
drop table [User]

Create table [User]
(
	UserID int identity (1,1) Primary Key Not Null,
	UserFirstName varchar (50) not null,
	UserLastName varchar (50) not null,
	UserPhoneNumber int Not Null,
)

drop table Donation
Create table Donation 
(
	DonationID int identity (1,1) Primary Key Not Null,
	DonationUser varchar (50) not null,
	DonatedAmount int,
	CumulativeDonation int
)

Create table Images 
(
	ImageID int identity (1,1) Primary Key Not Null,
	ImageName varchar (50) not null,
	ImageImage image
)

--Insert values inside of the tables
Insert Into Category (CategoryName) Values 
	('Bakery'),
	('Produce'),
	('Cooked Meals'),
	('Dairy'),
	('Pantry');

-- "Each Item Type must be stored as its own record linked to its Category"
--I forgot to link the ItemType ID to the CategoryID, which i only noticed in the mvc, so ill do that now
--At the CategoryID column and then give the primary keys in the itemtype names to match it to the category
Insert Into ItemType (ItemTypeName,CategoryID) Values
	('Bread',1),('Pastries',1),('Cakes',1),
	('Fruit',2),('Vegetables',2),('Herbs',2),
	('Curry',3),('Stew',3),('Rice & Pap',3),('Sandwiches',3),
	('Milk',4),('Yoghurt',4),('Cheese',4),
	('Tinned Goods',5),('Grains & Cereal',5),('Beverages',5);

Insert Into Suburb (SuburbName) Values
	('Hatfield'),
	('Sunnyside'),
	('Arcadia'),
	('Brooklyn'),
	('Menlyn');

Insert Into Storage (StorageName) Values
	('Ambient'),
	('Chilled'),
	('Frozen');

Insert Into [User] (UserFirstName, UserLastName, UserPhoneNumber) Values
	('John','Smith',0123456789),
	('James','Vernadaz',0234567891),
	('Mpho','Nkosi',0345678912),
	('Masego','Mokowena',0456789123),
	('Gerhard','Smith',0567891234);

--Insert a home page image, donation image and background image
-- https://stackoverflow.com/questions/15659835/how-to-store-image-in-sql-server-database-tables-column
--image 1
Insert INTO Images (ImageName, ImageImage)
Select 'Background',BulkColumn 
From Openrowset (Bulk 'D:\Users\Ndaut\OneDrive\Documents\Tuks\2026\INF 272\Assignment\Assignment 2\u24817938_HW02\u24817938_HW02\Images\background.jpg', Single_Blob) as img

--image 
Insert INTO Images (ImageName, ImageImage)
Select 'ThankYou',BulkColumn 
From Openrowset (Bulk 'D:\Users\Ndaut\OneDrive\Documents\Tuks\2026\INF 272\Assignment\Assignment 2\u24817938_HW02\u24817938_HW02\Images\background.jpg', Single_Blob) as img


--in C# MVC i created a stored procedure called 'GetAllCategories' and i need to add that here
--based on https://www.youtube.com/watch?v=6MLLzFZ6P2w 12:05 / 1:26:18
create procedure GetAllCategories
as
begin
select*from Category
end

--Check procedure 
exec GetAllCategories

Select CategoryID, CategoryName
from Category

drop procedure GetAllItemTypes

--Create ItemType procedure 
-- https://learn.microsoft.com/en-gb/answers/questions/791827/procedure-for-a-stored-procedure-function-c-deskto
--the category int is going to change, so i made it a @CategoryID
create procedure GetAllItemTypes 
as
begin
select*from ItemType 
end


select * 
from ItemType
where CategoryID = 1


--Check procedure 
exec GetAllItemTypes 

--Check
Select ItemTypeName
from ItemType

--Create Suburb procedure 
create procedure GetAllSuburbs
as
begin
select*from Suburb
end

--Check procedure 
exec GetAllSuburbs

--Check
Select SuburbID, SuburbName
from Suburb

drop procedure GetAllItems
--Create item procedure
create procedure GetAllItems
as 
begin
select ItemID,UserFirstName AS ItemUser, CategoryName AS ItemCategory, SuburbName AS ItemSuburb,
	ItemStorage, ItemName, ItemBestBeforeData, ItemQuantity, ItemNote, ItemImage, ItemStatus,
	ItemClaimedBy

from Item i
--User inner join to get itemuser name instead of number
Join [User] u on i.ItemUser = u.UserID
Join Category c on i.ItemCategory = c.CategoryID
Join Suburb s on i.ItemSuburb = s.SuburbID

end

--Check procedure
exec GetAllItems

--Create user procedure
create procedure GetAllUsers
as 
begin
select * from [User]
end

--Check procedure 
exec GetAllUsers

drop procedure GetDonation
--Create user donation procedure 
create procedure GetDonation
as 
begin
select * from Donation
end

--Check procedure 
exec GetDonation

--Create user donation procedure 
create procedure GetImages
as 
begin
select * from Images
end

--Check procedure 
exec GetImages



-----------------------------------------------------------
--Fund a meal screen
Create table [User]
(
	UserID int identity (1,1) Primary Key Not Null,
	UserFirstName varchar (50) not null,
	UserLastName varchar (50) not null,
	UserPhoneNumber int Not Null,
)

Create table Donation 
(
	DonationID int identity (1,1) Primary Key Not Null,
	DonationUser varchar (50) not null,
	DonatedAmount int,
	CumulativeDonation int
)

Create table Images 
(
	ImageID int identity (1,1) Primary Key Not Null,
	ImageName varchar (50) not null,
	ImageImage image
)

Insert Into [User] (UserFirstName, UserLastName, UserPhoneNumber) Values
	('John','Smith',0123456789),
	('James','Vernadaz',0234567891),
	('Mpho','Nkosi',0345678912),
	('Masego','Mokowena',0456789123),
	('Gerhard','Smith',0567891234);

--Insert a home page image, donation image and background image
-- https://stackoverflow.com/questions/15659835/how-to-store-image-in-sql-server-database-tables-column
--image 1
Insert INTO Images (ImageName, ImageImage)
Select 'Background',BulkColumn 
From Openrowset (Bulk 'D:\Users\Ndaut\OneDrive\Documents\Tuks\2026\INF 272\Assignment\Assignment 2\u24817938_HW02\u24817938_HW02\Images\background.jpg', Single_Blob) as img

--image 
Insert INTO Images (ImageName, ImageImage)
Select 'ThankYou',BulkColumn 
From Openrowset (Bulk 'D:\Users\Ndaut\OneDrive\Documents\Tuks\2026\INF 272\Assignment\Assignment 2\u24817938_HW02\u24817938_HW02\Images\ThankYou .jpg', Single_Blob) as img

--Create user procedure
create procedure GetAllUsers
as 
begin
select * from [User]
end

--Check procedure 
exec GetAllUsers

drop procedure GetDonation
--Create user donation procedure 
create procedure GetDonation
as 
begin
select * from Donation
end

--Check procedure 
exec GetDonation

--Create user donation procedure 
create procedure GetImages
as 
begin
select * from Images
end

--Check procedure 
exec GetImages