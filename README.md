# AspNetCoreWebApiCleanArch
Asp .Net Core Web Api Clean Architecture# ASP.NET Core Web API with Clean Architecture

This project demonstrates how to build a modern **ASP.NET Core Web API** application following the principles of **Clean Architecture**.  
It uses **MySQL** as the database provider and is designed to be a practical reference for developers who want to structure their applications in a maintainable and scalable way.

---

## 🚀 Features
- ASP.NET Core Web API
- Clean Architecture implementation (separation of concerns, layered design)
- MySQL database integration
- Repository & Unit of Work patterns
- Dependency Injection
- Example CRUD operations
- Ready-to-extend template for real-world projects

---

## 📂 Project Structure
The solution is organized into layers:

- **Domain** → Core business logic and entities  
- **Application** → Use cases, interfaces, and service contracts  
- **Infrastructure** → Database context, repositories, and external services  
- **WebAPI** → Entry point, controllers, and request handling  

This separation ensures testability, maintainability, and flexibility.

---

## ⚙️ Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [MySQL Server](https://dev.mysql.com/downloads/mysql/)
- [Visual Studio](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### Installation
1. Clone the repository:
   ```bash
   git clone https://github.com/lpgtesoftsopensource/AspNetCoreWebApiCleanArch.git


🛠️ Debugging in VS Code  

Depending on the extension you use in Visual Studio Code, debugging setup differs:

- **Using the C# extension**  
You need to manually add a launch.json file under the .vscode folder to configure debugging.

- **Using the C# Dev Kit extension**  
No launch.json file is required. Debugging works automatically without additional configuration, making setup simpler and faster.

Contributions are welcome!  
Feel free to:

Open issues for bugs or feature requests

Submit pull requests with improvements

Share ideas to make this project better

📧 Contact  
For questions, suggestions, or collaboration opportunities, reach out to:

Anouar Naili  
📩 naili.anouar.pr@gmain.com


