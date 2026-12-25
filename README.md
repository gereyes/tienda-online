# Tienda Online

Aplicación para administrar tiendas, artículos y clientes, con inicio de sesión y carrito de compras.

![Recorrido por la aplicación](docs/demo.gif)

## Qué hace

**Cliente**

- Ve el catálogo sin iniciar sesión, busca por texto y filtra por tienda.
- Arma su carrito, que se conserva al recargar la página.
- Crea su cuenta, compra y consulta su historial.

**Administrador**

- Da de alta, edita y desactiva tiendas, artículos y clientes.
- Asigna el stock de cada artículo por tienda.
- Consulta las compras de cada cliente.

## Tecnologías

| Parte | Herramientas |
|---|---|
| Backend | .NET 10, ASP.NET Core, Entity Framework Core, Dapper y ADO.NET |
| Base de datos | SQL Server |
| Frontend | Angular 21, Tailwind CSS y Angular CDK |
| Pruebas | xUnit, Moq, Vitest y Playwright |
| Contenedores | Docker Compose y nginx |

## Estructura

```
backend/
  TiendaOnline.Entities    Clases que representan las tablas
  TiendaOnline.Business    Reglas de negocio e interfaces de los repositorios
  TiendaOnline.Data        Acceso a SQL Server: implementa esas interfaces
  TiendaOnline.Api         Endpoints HTTP: punto de entrada del backend
  TiendaOnline.Tests       Pruebas unitarias
frontend/                  Aplicación Angular
  e2e/                     Prueba de Playwright
database/                  Procedimientos, vistas y funciones en T-SQL
docs/                      Video de la aplicación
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

## Cómo funciona una compra

1. El navegador envía solo el artículo, la tienda y la cantidad. El precio siempre sale de la base de datos.
2. La API abre una transacción y ejecuta `sp_createCompra`, que crea la compra.
3. Por cada artículo ejecuta `sp_createCompraDetalle`, que revisa y descuenta el stock.
4. Si falta stock de algún artículo, se cancela la compra completa y no se descuenta nada.

El detalle guarda el precio del momento, así que un cambio de precio no altera las compras anteriores.

## Ejecutar con Docker

Es la forma más sencilla: no hace falta instalar .NET, Node.js ni SQL Server. Docker descarga su propio SQL Server y crea ahí la base de datos. Si ya tienes uno instalado, no lo usa ni lo modifica.

**1. Instala lo necesario**

- [Git](https://git-scm.com/downloads)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/). Ábrelo y espera a que termine de iniciar.

**2. Descarga el proyecto**

```bash
git clone https://github.com/gereyes/tienda-online.git
cd tienda-online
```

**3. Levanta la aplicación**

```bash
docker compose up --build --detach --wait
```

La primera vez tarda varios minutos porque descarga SQL Server. Cuando el comando termina, la aplicación está lista. La base de datos, las tablas, las contraseñas y el administrador se configuran solos.

**4. Úsala**

Abre `http://localhost:8080` y entra con esta cuenta:

> **Administrador**
>
> Correo: `admin@tienda.com`
>
> Contraseña: `Admin-2026`

El catálogo empieza vacío, así que primero hay que agregar un artículo:

1. Inicia sesión como administrador.
2. En **Tiendas**, crea una tienda.
3. En **Artículos**, crea un artículo y presiona **Stock** para indicar cuántas piezas hay en la tienda.
4. Presiona **Salir**, abre `http://localhost:8080` y agrega el artículo al carrito.
5. Crea una cuenta de cliente y termina la compra.

**Otros comandos**

| Comando | Qué hace |
|---|---|
| `docker compose down` | Detiene la aplicación y conserva los datos |
| `docker compose down -v` | Detiene la aplicación y **borra los datos** |
| `docker compose logs api` | Muestra los mensajes de la API, útil si algo falla |

Los valores por defecto son solo para levantar la demo local. En producción irían en variables de entorno o en un gestor de secretos.

Si el puerto 8080 está ocupado, cambia `"127.0.0.1:8080:80"` en `docker-compose.yml`, por ejemplo a `"127.0.0.1:8081:80"`, y abre `http://localhost:8081`.

## Ejecutar sin Docker

Esta opción usa el SQL Server instalado en tu computadora.

### Requisitos

- SDK de .NET 11, que compila el proyecto para .NET 10, y el runtime de ASP.NET Core 10
- Node.js 22.12 o superior
- SQL Server instalado en la misma computadora, con autenticación de Windows

### Configuración inicial

La clave que firma los tokens y los datos del primer administrador se guardan como secretos locales, fuera del repositorio:

```bash
cd backend
dotnet tool restore
dotnet user-secrets set "Jwt:Clave" "un-texto-aleatorio-de-al-menos-32-caracteres" --project TiendaOnline.Api
dotnet user-secrets set "AdminInicial:Email" "admin@tienda.com" --project TiendaOnline.Api
dotnet user-secrets set "AdminInicial:Password" "Cambiame-2026" --project TiendaOnline.Api
dotnet ef database update --project TiendaOnline.Data --startup-project TiendaOnline.Api
dotnet run --project TiendaOnline.Api
```

El administrador se crea la primera vez que arranca la API. En desarrollo, los endpoints se pueden probar en `http://localhost:5000/swagger`.

En otra terminal:

```bash
cd frontend
npm install
npm start
```

La aplicación queda en `http://localhost:4200`.

## Pruebas

```bash
# Unitarias del backend
cd backend
dotnet test

# Unitarias del frontend
cd frontend
npm install
npm test

# Recorrido completo en el navegador, con la aplicación levantada en Docker
cd frontend
npm install
npx playwright install chromium
npm run e2e
```

La prueba de Playwright crea una tienda, un artículo y un cliente, y hace una compra. El video queda en `frontend/test-results`.

GitHub Actions ejecuta todas las pruebas en cada pull request y guarda el video como archivo descargable.
