# Tienda Online

Aplicación para administrar tiendas, artículos y clientes, con inicio de sesión y carrito de compras.

## Tecnologías

| Parte | Herramientas |
|---|---|
| Backend | .NET 10, ASP.NET Core, Entity Framework Core, Dapper y ADO.NET |
| Base de datos | SQL Server |
| Frontend | Angular 21, Tailwind CSS y Angular CDK |
| Pruebas | xUnit, Moq y Vitest |

## Estructura

```
backend/
  TiendaOnline.Entities    Clases que representan las tablas
  TiendaOnline.Business    Reglas de negocio e interfaces de los repositorios
  TiendaOnline.Data        Acceso a SQL Server: implementa esas interfaces
  TiendaOnline.Api         Endpoints HTTP: punto de entrada del backend
  TiendaOnline.Tests       Pruebas unitarias
frontend/                  Aplicación Angular
database/                  Procedimientos, vistas y funciones en T-SQL
docs/                      Diagramas
```

## Modelo de datos

![Modelo de datos](docs/modelo-de-datos.png)

## Requisitos

- SDK de .NET 11, que compila el proyecto para .NET 10, y el runtime de ASP.NET Core 10
- Node.js 22.12 o superior
- SQL Server

## Comandos

```bash
# Backend
cd backend
dotnet build
dotnet test

# Frontend
cd frontend
npm install
npm start
npm test
```
