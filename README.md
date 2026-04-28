# eShopReviews

# Layered architecture project demonstrating:

ASP.NET Core 8 MVC

Repository & Service layers

Dapper 

SQL Server database

Bootstrap UI with star rating

Full CRUD for product reviews


# ⭐ Features
Add, edit, delete reviews

1–5 star rating UI

Comment box

Review details page

Dapper-based repository

SQL Server backend

Clean Bootstrap UI

# 🗄️ Database Table

CREATE TABLE Reviews

(

    Id INT IDENTITY(1,1) PRIMARY KEY,
    
    ProductId INT NOT NULL,
    
    Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    
    Comment NVARCHAR(1000) NOT NULL,
    
    UserName NVARCHAR(100) NOT NULL,
    
    CreatedAt DATETIME2 NOT NULL,
    
    UpdatedAt DATETIME2 NULL
    
);
