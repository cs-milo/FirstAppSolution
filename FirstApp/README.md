# FirstApp (ASP.NET Core MVC)

This is a basic ASP.NET Core MVC app.  
It shows a list of products and lets you add a new one with a form.

## Requirements
- Visual Studio 2022  
- .NET 9 SDK  

## How to Run
1. Download or clone this repo.  
2. Open `FirstApp.csproj` in Visual Studio.  
3. Press **F5** to build and run.  
4. Click **Products** in the menu to see the product list.  
5. Use **Add New Product** to add an item.  

## DI / Separation of Concerns
- Simple `ICalculator` service does the math so controllers stay clean.  
- Registered as **Transient** in `Program.cs`.  
- Injected into `ProductController` via constructor and used in `Index()`.  
- Unit test lives in `FirstApp.Tests/` (xUnit) to show testability.

## Screenshot
Add a screenshot of the app running here:  

![App running](screenshots/app-running.png)
