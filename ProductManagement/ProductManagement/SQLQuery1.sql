/*CREATE TABLE Products (
ProductId INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100) NOT NULL,
    Description TEXT,
    Price DECIMAL(10, 2) NOT NULL,
    Category VARCHAR(50) NOT NULL,
    StockQuantity INT NOT NULL
);*/
	
/*INSERT INTO [ProductManagement].[dbo].[Products] (Name, Description, Price, Category, StockQuantity)
VALUES 
	('Pen', 'Blue ink pen', 200, 'Stationery', 150),
    ('Blouse', '',  5000, 'Clothing', 200),
    ('Telephone', 'Xiaomi Redmi Note 12', 90000, 'Electronica', 80),
    ('Parrot', 'Jako', 200000, 'Animals', 3);*/

--DBCC CHECKIDENT ('Products', RESEED, 4);	


SELECT TOP (20) [ProductId], 
		[Name], 
		[Description], 
		[Price], 
		[Category], 
		[StockQuantity]
  FROM [ProductManagement].[dbo].[Products]