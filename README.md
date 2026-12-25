# Hostel Management System

A desktop application to manage hostel students, rooms, room allocations, monthly fees and the mess menu. It replaces paper registers with one fast and organized system.

Built with **C# (Windows Forms)** and **Microsoft SQL Server**.

## Project Details

| | |
|---|---|
| **Group Members** | Rao Ammar & Wajahat Rasool |
| **Class** | BS (AI) 3C |
| **Teacher** | Sir Abdullah |
| **University** | FUUAST, Islamabad |

## Features

- **Secure login:** only the admin can enter the system.
- **Dashboard:** live summary of students, rooms, beds occupied, beds free and unpaid fees, with an occupancy ring.
- **Students:** add, edit, delete and search students (name, roll no, phone, department).
- **Rooms:** manage floors (A to E) and seaters (2 or 3). Monthly rent is set automatically, and free/occupied beds are shown for every room.
- **Allocations:** give rooms to students and check them out. One active room per student, and full rooms are blocked.
- **Fees:** generate monthly fees, mark them Paid or Unpaid, filter by month/status/student, and see the total unpaid amount.
- **Mess Schedule:** weekly menu (Monday to Sunday) with Breakfast 7-9 AM, Lunch 1-3 PM and Dinner 7-9 PM. Admin can edit any meal.
- Modern, animated interface with a consistent color theme.

## Screenshots

| Login | Dashboard |
|---|---|
| ![Login](screenshots/login.png) | ![Dashboard](screenshots/dashboard.png) |

| Students | Rooms |
|---|---|
| ![Students](screenshots/students.png) | ![Rooms](screenshots/rooms.png) |

| Allocations | Fees |
|---|---|
| ![Allocations](screenshots/alloc.png) | ![Fees](screenshots/fees.png) |

| Mess Schedule |
|---|
| ![Mess Schedule](screenshots/mess.png) |

## Technology

- Language: C# (Windows Forms, .NET Framework)
- Database: Microsoft SQL Server
- Data access: ADO.NET (`System.Data.SqlClient`) with parameterized queries
- IDE: Visual Studio 2022

## Database Tables

`Admins`, `Students`, `Rooms`, `Allocations`, `Fees`, `MessSchedule`

The `MessSchedule` table is created automatically (with a sample weekly menu) the first time the Mess Schedule screen is opened.

## How to Run

1. Install **Visual Studio 2022** (with the ".NET desktop development" workload) and **SQL Server**.
2. Clone this repository:
   ```
   git clone https://github.com/raoammar773-droid/HostelManagementSystem.git
   ```
3. Create the database and tables in SQL Server (see the database script, if provided).
4. Open `HostelManagementSystem.sln` in Visual Studio.
5. In `Db.cs`, change the connection string so it points to your SQL Server.
6. Press **F5** to run.

### Sample Login

- Username: `demo`
- Password: `demo123`

## Project Structure

```
HostelManagementSystem/
  LoginForm.cs        Login screen
  DashboardForm.cs    Dashboard and sidebar menu
  StudentForm.cs      Students module
  RoomsForm.cs        Rooms module
  AllocationsForm.cs  Room allocations
  FeesForm.cs         Fees module
  messform.cs         Mess schedule
  ModernUI.cs         Shared UI controls (buttons, cards, grid style)
  Formscaler.cs       Makes older forms fit the screen
  Db.cs               Database helper
  Program.cs          Entry point
```

## Future Improvements

- Student login and portal
- Printable reports (PDF)
- SMS or WhatsApp fee reminders
