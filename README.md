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

```mermaid
erDiagram
    Usuarios ||--o| Clientes : "tiene"
    Clientes ||--o{ Compras : "realiza"
    Compras ||--|{ ComprasDetalle : "contiene"
    Articulos ||--o{ ArticulosTiendas : "disponible en"
    Tiendas ||--o{ ArticulosTiendas : "maneja"
    ArticulosTiendas ||--o{ ComprasDetalle : "se vende en"

    Usuarios {
        int Id PK
        nvarchar Email UK
        nvarchar PasswordHash
        nvarchar Rol "Admin o Cliente"
        bit Activo
    }
    Clientes {
        int Id PK
        int UsuarioId FK, UK
        nvarchar Nombre
        nvarchar Apellidos
        nvarchar Direccion
    }
    Tiendas {
        int Id PK
        nvarchar Sucursal
        nvarchar Direccion
        bit Activo
    }
    Articulos {
        int Id PK
        nvarchar Codigo UK
        nvarchar Nombre
        nvarchar Descripcion
        decimal Precio
        nvarchar ImagenUrl
        bit Activo
    }
    ArticulosTiendas {
        int ArticuloId PK, FK
        int TiendaId PK, FK
        datetime2 Fecha
        int Stock
    }
    Compras {
        int Id PK
        int ClienteId FK
        datetime2 Fecha
    }
    ComprasDetalle {
        int Id PK
        int CompraId FK
        int ArticuloId FK
        int TiendaId FK
        int Cantidad
        decimal PrecioUnitario
    }
```

En `ComprasDetalle`, la combinación `CompraId`, `ArticuloId` y `TiendaId` no se puede repetir.

## Requisitos

- SDK de .NET 11, que compila el proyecto para .NET 10, y el runtime de ASP.NET Core 10
- Node.js 22.12 o superior
- SQL Server

## Configuración inicial

La clave que firma los tokens y los datos del primer administrador se guardan como secretos locales, fuera del repositorio:

```bash
cd backend
dotnet tool restore
dotnet user-secrets set "Jwt:Clave" "un-texto-aleatorio-de-al-menos-32-caracteres" --project TiendaOnline.Api
dotnet user-secrets set "AdminInicial:Email" "admin@tienda.com" --project TiendaOnline.Api
dotnet user-secrets set "AdminInicial:Password" "una-contraseña-segura" --project TiendaOnline.Api
dotnet ef database update --project TiendaOnline.Data --startup-project TiendaOnline.Api
dotnet run --project TiendaOnline.Api
```

El administrador se crea la primera vez que arranca la API. En desarrollo, los endpoints se pueden probar en `http://localhost:5000/swagger`.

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
