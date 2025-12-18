# Back-End Development with .NET – Final Project

This project was developed as the **final assignment** of the *Back-End Development with .NET* course by Microsoft on Coursera.  
It demonstrates the creation of a RESTful API using **ASP.NET Core Minimal APIs**, implementing middleware for error handling, authentication, and logging.

---

## 🚀 Features

- **User Management API**
  - Create, read, update, and delete users.
  - Input validation using `System.ComponentModel.DataAnnotations`.

- **Custom Middlewares**
  1. **Error Handling Middleware**  
     - Captures unhandled exceptions.  
     - Returns consistent JSON error responses (`{ "error": "Internal server error." }`).

  2. **Authentication Middleware**  
     - Validates tokens from incoming requests.  
     - Allows access only to users with valid tokens.  
     - Returns `401 Unauthorized` for invalid or missing tokens.

  3. **Logging Middleware**  
     - Logs HTTP method, request path, and response status code.  
     - Example log:  
       ```
       Method: GET, Path: /api/users, Status: 200
       ```

---

## 📂 Project Structure

/src<br>
├── Program.cs # Application entry point with middleware pipeline and routes <br>
├── User.cs # User model with validation attributes <br>
└── README.md # Project documentation<br>

---

## 🔧 Technologies Used

- [.NET 8](https://dotnet.microsoft.com/)  
- **ASP.NET Core Minimal APIs**  
- **Middlewares** for error handling, authentication, and logging  
- **DataAnnotations** for model validation  
- **ILogger** for structured logging  

---

## 📡 API Endpoints

### Users
- `GET /api/users` → Get all users  
- `GET /api/users/{id}` → Get user by ID  
- `POST /api/users` → Create new user  
- `PUT /api/users/{id}` → Update existing user  
- `DELETE /api/users/{id}` → Delete user  

---

## 🔑 Authentication

All requests require a valid token in the `Authorization` header:
```
Authorization: Bearer my-secret-token
```
If the token is missing or invalid, the API returns:

```json
{
  "error": "Invalid or expired token."
}

```
---
## 🧪 Testing

You can test the API using an .http file or tools like Postman or cURL. <br> Example request:
```
GET http://localhost:5117/api/users
Accept: application/json
Authorization: Bearer my-secret-token
```
---
## 📖 Learning Outcomes

This project consolidates the main skills acquired during the course:

- Building APIs with ASP.NET Core Minimal APIs.
- Implementing custom middleware for cross-cutting concerns.
- Applying validation and error handling best practices.
- Securing endpoints with token-based authentication.
- Logging requests and responses for observability.
---
## 👨‍🎓 Author

Daniel Cupertino <br>Final project for the course Back-End Development with .NET by Microsoft on Coursera. <br> Vitória, Espírito Santo – Brazil