# SafeVault Security Project

## Overview
SafeVault is a secure web application API built to demonstrate the implementation of robust security practices, including input validation, Role-Based Access Control (RBAC), and mitigation of common web vulnerabilities like SQL Injection (SQLi) and Cross-Site Scripting (XSS).

## Security Implementation Summary

### 1. Vulnerabilities Identified & Fixes Applied
During the debugging phase, several critical vulnerabilities were identified in the legacy codebase:
* **SQL Injection (SQLi):** The original code concatenated user inputs directly into SQL queries. 
  * *Fix:* Replaced all inline SQL string concatenations with parameterized queries using Entity Framework Core's `ExecuteSqlRawAsync` and strictly typed parameters.
* **Cross-Site Scripting (XSS):** User-supplied data was being returned and processed without sanitization.
  * *Fix:* Implemented input validation using Data Annotations (regex checks) and integrated `HtmlEncoder` to sanitize outputs, preventing malicious scripts from executing.
* **Broken Access Control:** Endpoints were previously exposed without role checks.
  * *Fix:* Implemented JWT-based Authentication and Role-Based Access Control (RBAC). Specific endpoints now require the `Admin` role, while others are restricted to authenticated `User` roles.

### 2. How Microsoft Copilot Assisted
Microsoft Copilot was heavily utilized throughout the development process:
* **Code Generation:** Copilot generated the boilerplate code for the JWT Authentication setup in `Program.cs` and the JWT token generation logic in the `AuthController`.
* **Regex & Validation:** Copilot suggested the optimal Regular Expressions for input validation to ensure only alphanumeric characters are accepted, mitigating initial injection vectors.
* **Debugging:** When resolving the SQLi vulnerabilities, Copilot identified the unsafe string interpolations and provided the refactored code using secure parameterized queries.
* **Testing:** Copilot assisted in scaffolding the xUnit tests to verify that unauthorized users receive `401 Unauthorized` and `403 Forbidden` status codes.

## How to Run Tests
Navigate to the `SafeVault.Tests` directory and run:
`dotnet test`