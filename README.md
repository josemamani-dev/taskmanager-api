# TaskManager API

API REST para gestión de tareas desarrollada con C# y SQL Server.

## Tecnologías utilizadas

- .NET 8 — Framework backend
- ASP.NET Core Web API
- Entity Framework Core — ORM
- SQL Server — Base de datos
- JWT — Autenticación
- BCrypt — Hasheo de contraseñas
- Swagger — Documentación de endpoints

## Funcionalidades

- Registro e inicio de sesión con JWT
- CRUD completo de tareas
- Filtros por estado y prioridad
- Cada usuario solo puede ver y modificar sus propias tareas

## Endpoints principales

- POST /api/Auth/register
- POST /api/Auth/login
- GET /api/Tasks
- POST /api/Tasks
- PUT /api/Tasks/{id}
- PATCH /api/Tasks/{id}/status
- DELETE /api/Tasks/{id}

## Cómo correrlo localmente

### Requisitos
- .NET 8 SDK
- SQL Server o SQL Server Express
- Visual Studio 2022

### Pasos

1. Clonar el repositorio
2. Copiar appsettings.Example.json como appsettings.json
3. Actualizar la connection string con tu servidor SQL
4. Crear la base de datos TaskManagerDB en SQL Server
5. Correr el script SQL de las tablas
6. Ejecutar el proyecto desde Visual Studio

## Repositorio del frontend

https://github.com/josemamani-dev/taskmanager-app
