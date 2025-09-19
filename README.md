# MT5 Account Overview Dashboard

Technical task for **Kama Capital**.

A simple ASP.NET MVC web application showing MT5 client account data (mocked API).

## ??? Tech Stack
- .NET 8 (ASP.NET MVC, Razor Pages)
- Bootstrap 5 (UI)
- Mock JSON as MT5 API responses
- xUnit for unit testing

## ?? How to Run

1. **Extract** the zip file.
2. Open `Mt5Dashboard.sln` in **Visual Studio 2022** (or newer).
3. Make sure `.NET 8 SDK` is installed.
4. Press **F5** to build & run.
5. The dashboard opens at `https://localhost:xxxx/`.

No database or external services are needed — all MT5 data is mocked.

## ?? Project Structure
- `Controllers/` — Dashboard logic  
- `Services/` — MT5 service reading mock JSON  
- `Models/` — Account and trade models  
- `Views/` — Razor views & layout  
- `Tests/` — Unit tests  

## ?? Assumptions
- Data provided by static JSON files in `wwwroot/mock/`
- This is a sample implementation for demonstration only.

## ?? Unit Tests
Run tests from Visual Studio Test Explorer ? “Run All Tests”.
