ecoMarket Backend API - .NET 9.0
📋 Description
API backend pour la plateforme d'achat de produits écologiques ecoMarket, développée avec .NET 9.0.

🛠️ Technologies
.NET 9.0 - Framework principal

Entity Framework Core 9.0 - ORM

MySQL - Base de données

JWT Bearer - Authentification

Swagger/OpenAPI - Documentation API

AutoMapper - Mapping d'objets

📁 Structure du Projet
BACKEND_ECO/
├── API/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── OrdersController.cs
│   │   └── ProductsController.cs
│   └── Program.cs
├── Application/
│   ├── DTOs/
│   │   ├── AuthDtos.cs
│   │   ├── CategoryDto.cs
│   │   ├── OrderDtos.cs
│   │   └── ProductDtos.cs
│   ├── Interfaces/
│   │   ├── IAuthService.cs
│   │   ├── IOrderService.cs
│   │   └── IProductService.cs
│   └── Services/
│       ├── AuthService.cs
│       ├── OrderService.cs
│       └── ProductService.cs
├── Domain/
│   └── Entities/
│       ├── Category.cs
│       ├── Order.cs
│       ├── OrderItem.cs
│       ├── Product.cs
│       ├── ProductReview.cs
│       └── User.cs
├── Infrastructure/
│   └── Data/

🗄️ Script SQL pour MySQL (XAMPP)

-- Créer la base de données
CREATE DATABASE IF NOT EXISTS ecoMarketDB;
USE ecoMarketDB;

-- Table Categories
CREATE TABLE Categories (
    Id CHAR(36) PRIMARY KEY DEFAULT (UUID()),
    Name VARCHAR(100) NOT NULL,
    Description VARCHAR(500),
    ImageUrl TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    INDEX IX_Categories_Name (Name)
);

-- Table Users
CREATE TABLE Users (
    Id CHAR(36) PRIMARY KEY DEFAULT (UUID()),
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    Email VARCHAR(255) NOT NULL UNIQUE,
    PasswordHash BINARY(32) NOT NULL,
    PasswordSalt BINARY(32) NOT NULL,
    Phone VARCHAR(20),
    Address VARCHAR(500),
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP NULL,
    IsActive BOOLEAN DEFAULT TRUE,
    Role INT DEFAULT 0 COMMENT '0=Customer, 1=Admin',
    INDEX IX_Users_Email (Email),
    INDEX IX_Users_IsActive (IsActive)
);

-- Table Products
CREATE TABLE Products (
    Id CHAR(36) PRIMARY KEY DEFAULT (UUID()),
    Name VARCHAR(200) NOT NULL,
    Description TEXT NOT NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    StockQuantity INT NOT NULL CHECK (StockQuantity >= 0),
    ImageUrl TEXT,
    IsOrganic BOOLEAN DEFAULT FALSE,
    IsBiodegradable BOOLEAN DEFAULT FALSE,
    IsRecyclable BOOLEAN DEFAULT FALSE,
    EcoCertification VARCHAR(100),
    CarbonFootprint DECIMAL(10,4) DEFAULT 0,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP NULL,
    IsActive BOOLEAN DEFAULT TRUE,
    CategoryId CHAR(36) NOT NULL,
    FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE CASCADE,
    INDEX IX_Products_CategoryId (CategoryId),
    INDEX IX_Products_IsActive (IsActive),
    INDEX IX_Products_Price (Price)
);

-- Table Orders
CREATE TABLE Orders (
    Id CHAR(36) PRIMARY KEY DEFAULT (UUID()),
    UserId CHAR(36) NOT NULL,
    OrderDate TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    TotalAmount DECIMAL(10,2) NOT NULL CHECK (TotalAmount >= 0),
    Status INT DEFAULT 0 COMMENT '0=Pending, 1=Confirmed, 2=Shipped, 3=Delivered, 4=Cancelled',
    ShippingAddress VARCHAR(500),
    TrackingNumber VARCHAR(100),
    ShippedDate TIMESTAMP NULL,
    DeliveredDate TIMESTAMP NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    INDEX IX_Orders_UserId (UserId),
    INDEX IX_Orders_Status (Status),
    INDEX IX_Orders_OrderDate (OrderDate)
);

-- Table OrderItems
CREATE TABLE OrderItems (
    Id CHAR(36) PRIMARY KEY DEFAULT (UUID()),
    OrderId CHAR(36) NOT NULL,
    ProductId CHAR(36) NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(10,2) NOT NULL CHECK (UnitPrice >= 0),
    FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE,
    FOREIGN KEY (ProductId) REFERENCES Products(Id),
    UNIQUE KEY UC_OrderItem_OrderProduct (OrderId, ProductId),
    INDEX IX_OrderItems_OrderId (OrderId),
    INDEX IX_OrderItems_ProductId (ProductId)
);

-- Table ProductReviews
CREATE TABLE ProductReviews (
    Id CHAR(36) PRIMARY KEY DEFAULT (UUID()),
    ProductId CHAR(36) NOT NULL,
    UserId CHAR(36) NOT NULL,
    Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment TEXT,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    UNIQUE KEY UC_ProductReview_UserProduct (ProductId, UserId),
    INDEX IX_ProductReviews_ProductId (ProductId),
    INDEX IX_ProductReviews_UserId (UserId)
);
│       └── EcoMarketDbContext.cs
├── appsettings.json
└── BACKEND_ECO.csproj
