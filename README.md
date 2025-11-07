# Service Orders Management System

A complete full-stack product management system built with Angular 20 and .NET 9 using Clean Architecture principles.

## 🚀 Features

### **Backend (.NET 8)**
- **RESTful API**: Implements CRUD operations (`GET`, `POST`, `PUT`, `DELETE`)
- **Clean Architecture**: Layered project structure (`Domain`, `Application`, `Infrastructure`, `API`) for better separation of concerns
- **Dapper**: Lightweight and high-performance ORM used for database operations compatible with PostgreSQL and Oracle
- **JWT Authentication**: Implements secure user authentication using JSON Web Tokens (JWT)

## 🛠 Requirements

### **Backend**
- .NET 8 SDK
- PostgreSQL/Oracle
- Visual Studio Code or Visual Studio 2022

### **Frontend**
- Node.js (v20.19.0 or higher)
- npm or yarn
- Angular CLI (v20)

### **General**
- Git

## ⚙️ Setup & Run

### **1. Clone the Repository**
```sh
git https://github.com/ValeriaGJ6/service-orders-system.git
cd service-orders-system
```

### **2. Backend Setup**

#### **Configure the Database**
- Open `service_orders_db.sql` and execute it to create the database and tables
- Create a new file named `appsettings.Development.json` in the `api/ServiceOrders.API` folder
- Add the following content, replacing the connection string with your local SQL Server:
  ```json
  {
    "ConnectionStrings": {
        //"PostgreSqlConnection": "Host=localhost;Database=service_orders_db;Username=tu_usuario;Password=tu_contraseña",
        //"OracleConnection": "User Id=SERVICE_ORDERS_USER;Password=1234;Data Source=localhost:1521/ORCLCDB.localdomain"
        "DefaultConnection": "yourConnection"
    },
    "DatabaseProvider": "PostgreSQL",
    "Jwt": {
        "Key": "yourSecretKey",
        "ExpiresInMinutes": 60
    }
  }
  ```

#### **Run the Backend**
```sh
cd api
dotnet restore
cd ServiceOrders.API
dotnet run --urls "http://localhost:5231"
```
- The API will be available at `http://localhost:5231`

## 🏗 Project Structure

```
service-orders-system/
├── api/                          # .NET 8 Backend
│   ├── ServiceOrders.API/    # Web API layer
│   ├── ServiceOrders.Application/ # Business logic
│   ├── ServiceOrders.Domain/ # Entities and interfaces
│   └── ServiceOrders.Infrastructure/ # Data access
├── frontend/                     # Angular 20 Frontend
│   ├── src/app/
└── database/                    # SQL scripts
    └── service_orders_db.sql      # Database setup
```

## 🎯 Technical Highlights

### **Backend Architecture**
- **Clean Architecture**: Domain-driven design principles
- **Repository Pattern**: Data access abstraction
- **Dependency Injection**: Loose coupling and testability

---

Feel free to contribute or open issues for improvements!