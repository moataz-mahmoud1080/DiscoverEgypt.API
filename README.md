# 🇪🇬 Discover Egypt

### Explore the History, Culture, and Landmarks of Egypt

Discover Egypt is a web application designed to help users explore Egypt's historical landmarks and tourist attractions through a simple and interactive interface.

The project combines a frontend built with HTML, CSS, and JavaScript with a RESTful API developed using ASP.NET Core Web API.

---

## 🚀 Features

- **Explore Historical Places:** Browse different historical landmarks and tourist attractions across Egypt.
- **Dynamic Places:** Retrieve and display places dynamically from the backend database.
- **Search Functionality:** Search for specific historical places.
- **Category Filtering:** Filter places based on their categories.
- **Place Details:** View detailed information about each historical landmark.
- **Responsive Design:** User-friendly interface across different screen sizes.
- **RESTful API:** Backend API for managing and retrieving historical places.
- **Database Integration:** Store and manage places using SQL Server and Entity Framework Core.

---

## 🛠️ Technologies Used

### Frontend
- HTML5
- CSS3
- JavaScript (Vanilla JS)
- Responsive Web Design

### Backend
- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- RESTful API
- Repository Pattern
- Service Layer

### Tools
- Visual Studio
- SQL Server Management Studio (SSMS)
- Git & GitHub
- Swagger / OpenAPI

---

## 📁 Project Structure

```text
Discover Egypt/
│
├── Backend/
│   ├── DiscoverEgypt.API/
│   │   ├── Controllers/
│   │   ├── Data/
│   │   ├── DataSeed/
│   │   ├── DTOs/
│   │   ├── Migrations/
│   │   ├── Models/
│   │   ├── Repositories/
│   │   ├── Services/
│   │   └── Program.cs
│   │
│   └── DiscoverEgypt.API.sln
│
├── Frontend/
│   ├── css/
│   ├── js/
│   │   └── services/
│   ├── images/
│   ├── index.html
│   ├── places.html
│   └── details.html
│
└── README.md
```

---

## ⚙️ Installation & Setup

### 1. Clone the Repository

```bash
git clone https://github.com/moataz-mahmoud1080/DiscoverEgypt.API.git
```

### 2. Backend Setup

- Open the solution file:

```text
Backend/DiscoverEgypt.API.sln
```

- Open the project using Visual Studio.
- Configure your SQL Server connection string in the application settings.
- Make sure SQL Server is running.
- Apply the Entity Framework Core migrations:

```bash
dotnet ef database update
```

- Run the backend project.

The API will be available at:

```text
https://localhost:7123
```

Swagger documentation:

```text
https://localhost:7123/swagger
```

### 3. Frontend Setup

- Open the `Frontend` folder.
- Run `index.html` using Visual Studio Code Live Server or another local development server.
- Make sure the backend API is running before using the frontend.

---

## 🔌 API Endpoints

The backend provides endpoints for retrieving and searching historical places.

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Places` | Retrieve all places |
| GET | `/api/Places/{id}` | Retrieve a specific place |
| GET | Places Category Endpoint | Filter places by category |
| GET | Places Search Endpoint | Search for places |

---

## 🗄️ Database

The project uses Microsoft SQL Server as its database.

Entity Framework Core is used for:
- Database operations.
- Entity management.
- Database migrations.
- Data seeding.

Historical places data is initially provided through a JSON seed file.

---

## 🎯 Project Goal

The main goal of Discover Egypt is to provide an accessible way to explore Egypt's rich historical heritage while demonstrating practical skills in frontend development, backend API development, database integration, and software architecture.

---

## 👨‍💻 Author

**Moataz Mahmoud Osman**

Computer Science Student | ASP.NET Core Backend Developer

GitHub: [moataz-mahmoud1080](https://github.com/moataz-mahmoud1080)

---

⭐ If you find this project interesting, consider giving it a star!
