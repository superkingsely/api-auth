# Secure API Development with ASP.NET Core — JWT Authentication & Swagger

**Building secure, maintainable, and well-documented RESTful APIs with ASP.NET Core.**

Authentication is one of the most important parts of backend engineering. An API may expose useful functionality, but without proper security, it cannot reliably protect resources or control who has access to them.

This project explores the practical implementation of **JWT Bearer Authentication in ASP.NET Core Web API**, alongside interactive API documentation using Swagger UI and OpenAPI.

The goal is to understand how authentication works behind the scenes, how protected endpoints are secured, and how developers can authenticate and test those endpoints directly from API documentation.

This is part of my continuous learning and practical development journey as a Backend Developer, with a focus on building APIs that are secure, maintainable, and developer-friendly.

---

## Project Overview

The project demonstrates how to introduce an authentication mechanism into an ASP.NET Core Web API and document that security configuration for developers who need to consume the API.

A key part of the implementation is configuring **JWT Bearer Authentication** and integrating it with Swagger UI.

Swagger's authorization feature displays the familiar **lock icon** on secured API operations and provides an Authorize interface where a developer can enter a JWT access token.

Once a valid token is supplied, Swagger can include it in the `Authorization` header when sending requests to protected endpoints.

This makes it possible to explore and test authenticated API operations without manually constructing authorization headers for every request.

## Key Features and Technical Highlights

### 1. JWT Bearer Authentication

Implementing token-based authentication using JSON Web Tokens (JWT).

JWT allows an authenticated client to present a signed token when accessing protected API resources.

The API validates the token before allowing access to endpoints that require authentication.

Key concepts explored include:

- JWT access tokens.
- Token generation and signing.
- Token validation.
- Issuer and audience validation.
- Token lifetime and expiration.
- Signing keys and security configuration.
- Bearer authentication scheme.
- Authorization headers.

### 2. Swagger UI Authentication — The Lock Icon

One of the important features of this project is connecting JWT authentication with Swagger documentation.

Swagger UI provides an **Authorize** option that allows developers to supply their bearer token.

The authentication scheme is described in the OpenAPI document, allowing Swagger UI to understand how secured endpoints should be called.

Typical request authorization format:

```http
Authorization: Bearer YOUR_ACCESS_TOKEN
```

After authorization, Swagger can attach the token to requests, making it easier to test endpoints that require authentication.

This demonstrates an important backend development skill: documenting API security in a way that makes integration easier for frontend developers and other API consumers.

### 3. OpenAPI Integration

OpenAPI provides a standardized description of an API, including its available operations and security requirements.

The project explores how authentication requirements can be represented in API documentation.

This is particularly useful because API consumers can understand:

- Which authentication scheme is supported.
- How to supply an access token.
- Which operations require authorization.
- How to test protected endpoints.

### 4. Separation of Application Responsibilities

The repository is organized into separate areas:

- `api/` — API application and HTTP-related responsibilities.
- `domain/` — Domain-related application concepts.
- `infrastructure/` — Infrastructure-related implementation.
- `Docs/` — Project documentation.

This separation helps demonstrate the importance of organizing backend applications into understandable, maintainable parts rather than placing every responsibility in one location.

### 5. Dependency Injection and Configuration

ASP.NET Core's built-in dependency injection system provides a way to register and manage application services.

The project also explores application configuration for security-related settings.

Sensitive values such as JWT signing keys should be supplied through secure configuration sources rather than committed directly to source control.

---

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Backend programming language |
| ASP.NET Core Web API | Building HTTP APIs |
| .NET | Application framework |
| JWT | Token-based authentication |
| Bearer Authentication | Authenticating API requests with access tokens |
| Swagger UI | Interactive API documentation and testing |
| OpenAPI | Standardized API specification |
| Dependency Injection | Managing application dependencies |
| Visual Studio Code | Development environment |
| HTTP files | Testing HTTP requests |

---

## Understanding the Authentication Flow

A typical JWT authentication workflow follows these steps:

1. **Authentication request:** A client submits its credentials to an authentication endpoint.
2. **Credential verification:** The API verifies the submitted credentials.
3. **Token generation:** If authentication succeeds, the API generates a signed JWT access token.
4. **Token delivery:** The token is returned to the client.
5. **Authenticated request:** The client sends the token with subsequent requests using the Bearer authorization scheme.
6. **Token validation:** ASP.NET Core validates the token, including its signature, issuer, audience, and expiration.
7. **Authorization:** If the request satisfies the endpoint's authorization requirements, the API allows access to the protected resource.

### Authentication Flow Diagram

```text
       CLIENT
          |
          | 1. Submit credentials
          v
    AUTHENTICATION API
          |
          | 2. Verify credentials
          v
     TOKEN GENERATION
          |
          | 3. Generate signed JWT
          v
       JWT TOKEN
          |
          | 4. Return token to client
          v
       CLIENT
          |
          | 5. Authorization: Bearer <token>
          v
    PROTECTED API ENDPOINT
          |
          | 6. Validate JWT
          v
    AUTHENTICATION MIDDLEWARE
          |
          | 7. Authorization checks
          v
     PROTECTED RESOURCE
```

## Authentication vs Authorization

These are two related but different concepts in API security.

**Authentication — Who are you?**

Authentication verifies the identity of the client or user making a request.

For example, a user submits valid credentials and receives an access token.

**Authorization — What are you allowed to access?**

Authorization determines whether an authenticated user has permission to access a particular resource or perform a particular operation.

For example, an authenticated user may access their profile, while an administrative endpoint may require additional permissions.

Understanding the distinction is essential when designing secure backend applications.

---

## Exploring Swagger UI

Swagger UI provides an interactive environment for exploring and testing API operations.

With JWT Bearer authentication configured in the OpenAPI specification, developers can:

- View available API endpoints.
- Inspect HTTP methods and request parameters.
- Understand expected request and response structures.
- Authorize Swagger using a JWT access token.
- Test protected endpoints without manually adding authorization headers to every request.
- Inspect API responses and HTTP status codes.

### How to Test an Authenticated Endpoint

1. Start the API application.
2. Open the Swagger UI documentation.
3. Call the authentication endpoint using valid credentials, where available.
4. Copy the generated access token.
5. Click the **Authorize** button.
6. Enter the token using the format expected by the configured Bearer scheme.
7. Confirm authorization.
8. Execute a protected endpoint and inspect the response.

Swagger will send the token through the HTTP `Authorization` header when configured for that operation.

---

## Getting Started

### Prerequisites

Ensure you have the following installed:

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Visual Studio Code](https://code.visualstudio.com/) or Visual Studio
- [Git](https://git-scm.com/)

### Clone the Repository

```bash
git clone https://github.com/superkingsely/api-auth.git
```

### Navigate to the Project

```bash
cd api-auth
```

### Restore Dependencies

```bash
dotnet restore
```

### Run the API

Navigate to the API project directory containing its `.csproj` file and execute:

```bash
dotnet run
```

Open the Swagger UI URL configured by the application.

For a typical Swagger UI setup, the route is:

```text
https://localhost:<port>/swagger
```

Replace `<port>` with the HTTPS port configured for your application.

---

## Important Security Considerations

Building an authenticated API also means understanding the responsibilities that come with handling sensitive information.

Some important security practices include:

- Never store user passwords as plain text. Store securely generated password hashes.
- Never expose JWT signing keys in source control.
- Validate token signatures, issuer, audience, and expiration.
- Use HTTPS to protect tokens while they are transmitted.
- Keep access-token lifetimes appropriately limited.
- Protect sensitive endpoints with authorization requirements.
- Avoid placing sensitive information in JWT claims.
- Treat access tokens as credentials and never share them publicly.

These practices are important when moving from a learning project to a production application.

---

## What This Project Demonstrates

This project has helped me strengthen my practical understanding of several important backend engineering concepts:

- Building RESTful APIs with ASP.NET Core.
- Understanding authentication and authorization.
- Implementing JWT Bearer Authentication.
- Generating and validating access tokens.
- Configuring authentication middleware.
- Understanding token validation parameters.
- Integrating JWT security schemes with OpenAPI.
- Configuring Swagger UI to authorize protected endpoints.
- Understanding the relationship between API documentation and API security.
- Organizing backend responsibilities into separate project areas.
- Using dependency injection and application configuration.

I believe a good backend developer should understand more than how to create an endpoint. They should understand how to protect it, document it, test it, and make it straightforward for other developers to consume.

That is the thinking behind this project.

---

## Future Improvements

This repository is an evolving practical development project. Areas for further exploration and improvement include:

- Refresh-token implementation and secure token renewal.
- Role-based and policy-based authorization.
- Token revocation and session management.
- Account registration and password management.
- Request validation and consistent API responses.
- Global exception handling and structured logging.
- Automated integration and authentication tests.
- API versioning and production deployment practices.

These are areas for continued development and are not necessarily features already implemented in this version.

---

## About Me

I'm **Onwumelu Chijioke Kingsley**, a Full-Stack Developer with experience building backend applications and web solutions using the .NET and JavaScript ecosystems.

My backend interests include:

- C# and ASP.NET Core Web API.
- Entity Framework Core.
- RESTful API development.
- JWT authentication and authorization.
- Database design and integration.
- Application architecture and maintainable code.
- API documentation and developer experience.
- Building reliable and scalable backend solutions.

I'm passionate about understanding how software works behind the scenes and applying that knowledge to build practical solutions.

I'm open to backend engineering opportunities, full-stack development roles, freelance projects, and technical collaborations.

## Let's Connect

Are you looking for a developer to help build, secure, document, or maintain your next backend application?

I'd be happy to connect and discuss how I can contribute to your project or engineering team.

- **Phone:** +234 802 969 6733
- **Email:** [superkingsely@gmail.com](mailto:superkingsely@gmail.com)
- **LinkedIn:** [Connect with me](https://www.linkedin.com/in/onwumelu-chijioke/)
- **GitHub:** [@superkingsely](https://github.com/superkingsely)

---

**Thank you for visiting this repository!**

Feel free to explore the code, test the API, and share your feedback.

*Building secure APIs. Improving developer experience. Growing through practical engineering.*