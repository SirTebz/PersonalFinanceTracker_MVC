# 💰 Personal Finance Tracker (ASP.NET Core MVC)

A secure, user-friendly **personal finance tracking web application** built with **ASP.NET Core MVC** that allows users to track income, expenses, and savings goals with visual dashboards and monthly summaries.

This project focuses on **real-world financial use cases**, clean MVC architecture, and secure data handling — making it ideal for portfolio and job applications.

---

## 📌 Features

### 🔐 Authentication & Security

* User registration and login using **ASP.NET Core Identity**
* Secure, user-specific data access
* Authorization applied to all financial features

### 💵 Income & Expense Tracking

* Create, edit, and delete income records
* Create, edit, and delete expense records
* Categorize income and expenses
* Date-based filtering (monthly view)

### 📊 Dashboard & Insights

* Summary cards:

  * Total Income
  * Total Expenses
  * Savings Balance
* Monthly financial overview
* Interactive charts using **Chart.js**

### 📄 Reports (Optional / Extendable)

* Export monthly summaries as PDF
* Clear breakdown of income, expenses, and savings

---

## 🧱 Architecture Overview

This application follows the **ASP.NET Core MVC pattern** with a clear separation of concerns:

```
ASP.NET Core MVC
│
├── Controllers
├── Views (Razor)
├── Models
├── ViewModels
├── Data (EF Core)
│
└── SQL Server Database
```

---

## 🛠️ Technology Stack

### Backend

* ASP.NET Core MVC (.NET 8+)
* Entity Framework Core
* ASP.NET Core Identity
* SQL Server

### Frontend

* Razor Views
* Bootstrap 5
* Chart.js
* Minimal JavaScript

### Reporting (Optional)

* QuestPDF or Rotativa

---

## 📁 Project Structure

```
PersonalFinanceTracker
│
├── Controllers
│   ├── DashboardController.cs
│   ├── IncomeController.cs
│   ├── ExpenseController.cs
│   ├── CategoryController.cs
│
├── Models
│   ├── Income.cs
│   ├── Expense.cs
│   ├── Category.cs
│
├── ViewModels
│   ├── DashboardViewModel.cs
│   ├── IncomeViewModel.cs
│   ├── ExpenseViewModel.cs
│
├── Views
│   ├── Dashboard
│   ├── Income
│   ├── Expense
│   ├── Category
│
├── Data
│   └── ApplicationDbContext.cs
│
├── wwwroot
│   ├── css
│   ├── js
│
└── Program.cs
```

---

## 🗄️ Database Design (Simplified)

### Core Entities

* **ApplicationUser** (Identity)
* **Category**
* **Income**
* **Expense**

All financial records are linked to a specific authenticated user to ensure privacy and data isolation.

---

## 🚀 Getting Started

### Prerequisites

* .NET SDK 8.0+
* SQL Server / SQL Server Express
* Visual Studio or VS Code

### Setup Steps

1. Clone the repository:

   ```bash
   git clone https://github.com/SirTebz/PersonalFinanceTracker_MVC.git
   ```

2. Update the connection string in `appsettings.json`

3. Apply database migrations:

   ```bash
   dotnet ef database update
   ```

4. Run the application:

   ```bash
   dotnet run
   ```

5. Open your browser at:

   ```
   https://localhost:5001
   ```

---

## ☁️ Deployment (Free Options)

### Azure App Service (Free Tier)

**Pros**

* Works perfectly with ASP.NET Core MVC
* Recruiter-recognized platform
* Easy CI/CD with GitHub

**Cons**

* App sleeps after inactivity
* Limited compute resources

### Azure SQL Database (Basic / Free Credits)

* Reliable SQL Server support
* EF Core friendly

---

## 🎯 Learning Outcomes

This project demonstrates:

* Proper use of **ASP.NET Core MVC**
* Secure authentication and authorization
* Entity relationships with EF Core
* ViewModels and model binding
* Financial calculations and aggregations
* Data visualization in server-rendered apps

---

## 🔮 Future Enhancements

* Budget limits and alerts
* Expense analytics by category
* Recurring income/expenses
* CSV import/export
* Multi-currency support

---

## 👤 Author

**Teboho Mokgosi**
Bachelor’s Degree in Information Technology (Computer Science)
Aspiring Software Developer
