# 🏋️ IRONFIT — Gym Management System

A fully functional **ASP.NET MVC 5** web application for managing gym operations including members, trainers, membership plans, subscriptions, and income analytics.

\---

## ✨ Features

### 👤 Authentication \& Roles

* Register / Login with ASP.NET Identity
* **Admin Role** — full access to dashboard and all management modules
* **User Role** — browse plans, subscribe, simulate payment, view subscriptions

### 📊 Admin Dashboard

* Total members, trainers, active subscriptions, plans
* Income analytics — total, monthly, weekly
* Charts: monthly income bar chart, income by plan doughnut, subscription status
* Recent members \& recent subscriptions tables

### 👥 Members Management

* Full CRUD (Create, Read, Update, Delete)
* Assign trainers to members
* View member subscription history

### 🏋️ Trainers Management

* Full CRUD
* View assigned members per trainer
* Specialty tracking (Bodybuilding, Cardio, CrossFit, Yoga, etc.)

### 🏷️ Membership Plans

* Full CRUD
* Flexible pricing and duration
* Seeded with Basic (20 JD), Standard (35 JD), Premium (60 JD)

### 💳 Subscriptions

* Users browse and subscribe to plans
* Simulated payment (Credit Card, Debit Card, PayPal, Cash)
* Auto end-date calculation based on plan duration
* Transaction ID generation
* Admin view shows all subscriptions with income totals

\---

## 🛠️ Tech Stack

|Layer|Technology|
|-|-|
|Framework|ASP.NET MVC 5 (.NET Framework 4.8)|
|Language|C#|
|ORM|Entity Framework 6|
|Database|SQL Server (LocalDB)|
|Authentication|ASP.NET Identity|
|UI|Bootstrap 5.3 + Font Awesome 6.4|
|Charts|Chart.js|
|Fonts|Bebas Neue + Barlow (Google Fonts)|
|IDE|Visual Studio 2022|

\---

## 🚀 Getting Started

### Prerequisites

* Visual Studio 2022
* .NET Framework 4.8
* SQL Server LocalDB

### Installation

1. **Clone the repository**

```bash
git clone https://github.com/Saif-AlBasiti/Ironfit-gym-management.git
cd ironfit-gym-management
```

2. **Open in Visual Studio**

```
File → Open → Project/Solution → GymManagementSystem.sln
```

3. **Restore NuGet Packages**

```
Right-click Solution → Restore NuGet Packages
```

4. **Update Database**

```
Tools → NuGet Package Manager → Package Manager Console
PM> Update-Database
```

5. **Run the application**

```
Press F5 or Ctrl+F5
```

\---

## 🔑 Default Admin Account

|Field|Value|
|-|-|
|Email|admin@ironfit.com|
|Password|Admin@123|

> ⚠️ Change the admin password after first login in a production environment.

\---

## 📁 Project Structure

```
GymManagementSystem/
├── Controllers/
│   ├── HomeController.cs        # Landing page + Admin dashboard
│   ├── AccountController.cs     # Login + Register
│   ├── PlansController.cs       # User plan browsing + payment
│   ├── MembersController.cs     # Admin CRUD
│   ├── TrainersController.cs    # Admin CRUD
│   ├── MembershipPlansController.cs
│   └── SubscriptionsController.cs
├── Models/
│   ├── Member.cs
│   ├── Trainer.cs
│   ├── MembershipPlan.cs
│   ├── Subscription.cs
│   ├── DashboardViewModel.cs
│   ├── PaymentViewModel.cs
│   ├── AccountViewModels.cs
│   └── IdentityModels.cs
├── Views/
│   ├── Home/          # Landing + Dashboard
│   ├── Account/       # Login + Register
│   ├── Plans/         # Browse + Subscribe + Success + MySubscriptions
│   ├── Members/       # CRUD views
│   ├── Trainers/      # CRUD views
│   ├── MembershipPlans/ # CRUD views
│   ├── Subscriptions/ # Admin view
│   └── Shared/        # \\\_Layout.cshtml
├── Migrations/
├── App\\\_Start/
└── Web.config
```

\---

## 🗄️ Database Schema

```
AspNetUsers          ← Login accounts (Identity)
AspNetRoles          ← Admin / User
AspNetUserRoles      ← Role assignments
Members              ← Gym members
Trainers             ← Gym trainers
MembershipPlans      ← Subscription plans
Subscriptions        ← Member subscriptions + payments
```

\---

## 🎯 User Flow

```
Guest → Landing Page → Register/Login
↓
Admin → Dashboard (charts + income) → Manage Members/Trainers/Plans/Subscriptions
↓
User → Browse Plans → Select Plan → Payment (simulated) → Success Page → My Subscriptions
```

\---

## 📄 License

This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.

\---

## 👨‍💻 Author

Built as a university project for the **Web Application Development** course at **Al-Ahliyya Amman University**.

\---

> 💪 \\\*"Train hard, manage smart."\\\*

