/*CREATE TABLE Products (
ProductId INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100) NOT NULL,
    Description TEXT,
    Price DECIMAL(10, 2) NOT NULL,
    Category VARCHAR(50) NOT NULL,
    StockQuantity INT NOT NULL
);*/

/* Products (Name, Description, Price, Category, StockQuantity)
VALUES 
    ('Wireless Mouse', 'A high-precision wireless mouse.', 29.99, 'Electronics', 150),
    ('T-shirt', 'A comfortable cotton t-shirt.', 19.99, 'Clothing', 200),
    ('Bluetooth Speaker', 'Portable Bluetooth speaker with great sound.', 49.99, 'Electronics', 80),
    ('Coffee Mug', 'A ceramic mug for your morning coffee.', 9.99, 'Home Goods', 500);*/

/*SELECT TOP (1000) [ProductId]
      ,[Name]
      ,[Description]
      ,[Price]
      ,[Category]
      ,[StockQuantity]
  FROM [ProductManagement].[dbo].[Products]*/