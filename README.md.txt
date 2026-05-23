# Employee Leave Management API

## How To Run This Project

### Step 1 - Setup Database
- Open SSMS
- Open database_script.sql file
- Click Execute (F5)
- This will create the database and all tables

### Step 2 - Update Connection String
- Open appsettings.json
- Change Server name to your SQL Server name
- Example: Server=localhost or Server=.\SQLEXPRESS

### Step 3 - Run The Project
- Open Employee_Leave_Management.sln in Visual Studio
- Press F5
- Browser opens with Swagger page

## API Endpoints

### Employee
- POST   /api/employees         (Add employee)
- GET    /api/employees         (Get all)
- GET    /api/employees/{id}    (Get one)
- PUT    /api/employees/{id}    (Update)
- DELETE /api/employees/{id}    (Delete)
- GET    /api/employees/{id}/leaves (Leave history)

### Leave
- POST   /api/leaves              (Apply leave)
- GET    /api/leaves              (Get all)
- GET    /api/leaves/{id}         (Get one)
- PUT    /api/leaves/{id}/approve (Approve)
- PUT    /api/leaves/{id}/reject  (Reject)

## Technologies Used
- ASP.NET Core Web API
- ADO.NET with SqlConnection
- SQL Server
- Swagger

## What I Used
- EmployeeRepository = Inline SQL Queries
- LeaveRepository    = Stored Procedures