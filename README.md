# ShopManagement
The Shop Management System is a web-based application developed using ASP.NET Core MVC that helps manage daily shop operations efficiently.
It provides features for managing products, categories, customers, sales, purchases, and inventory in a structured and user-friendly way.

This system is designed to simplify shop management by automating record keeping and generating reports.

Technologies Used

Backend: ASP.NET Core MVC

Language: C#

Frontend: HTML, CSS, Bootstrap

Database: Microsoft SQL Server

ORM: Entity Framework Core


Product Management

Add, update, delete products

Manage product categories

Track stock quantity

Product search functionality

👥 Customer Management

Add and manage customer details

View customer purchase history

🛍️ Sales Management

Create new sales invoices

Calculate total price automatically

Print invoice

Track daily/monthly sales

🚚 Purchase Management

Record supplier purchases

Update stock automatically after purchase

📊 Reports & Dashboard

Sales reports

Purchase reports

Inventory stock report

Dashboard with summary statistics



Update Database Connection String

Open appsettings.json and configure your SQL Server connection string:

"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=ShopManagementDb;Trusted_Connection=True;"
}

Apply Migrations
Add-Migration InitialCreate
Update-Database

Run the Project
