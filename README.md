# Ejecucion de script de base de datos
CREATE DATABASE IntergalaxyDB;
GO

USE IntergalaxyDB;
GO
CREATE TABLE Personajes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ExternalId INT NOT NULL,
    Nombre NVARCHAR(150) NOT NULL,
    Estado NVARCHAR(50),
    Especie NVARCHAR(100),
    Genero NVARCHAR(50),
    Origen NVARCHAR(150),
    ImagenUrl NVARCHAR(500),
    FechaImport DATETIME2 NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Solicitudes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    IdExterno NVARCHAR(100) NULL,
    PersonajeId INT NOT NULL,
    Solicitante NVARCHAR(150) NOT NULL,
    Evento NVARCHAR(150) NOT NULL,
    FechaEvento DATETIME2 NOT NULL,
    Estado INT NOT NULL, -- 0: Pendiente, 1: EnProceso, 2: Aprobada, 3: Rechazada
    FechaCreacion DATETIME2 NOT NULL DEFAULT GETDATE(),
    FechaActualizacion DATETIME2 NULL,

    CONSTRAINT FK_Solicitudes_Personajes
    FOREIGN KEY (PersonajeId) REFERENCES Personajes(Id)
);

CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    Nombre NVARCHAR(150),
    Rol NVARCHAR(50) NOT NULL, -- Admin, User, etc
    Activo BIT NOT NULL DEFAULT 1,
    FechaCreacion DATETIME2 NOT NULL DEFAULT GETDATE(),
    FechaUltimoLogin DATETIME2 NULL
);

CREATE TABLE RefreshTokens (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId INT NOT NULL,
    Token NVARCHAR(500) NOT NULL,
    FechaExpiracion DATETIME2 NOT NULL,
    Revocado BIT NOT NULL DEFAULT 0,
    FechaCreacion DATETIME2 NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_RefreshTokens_Usuarios
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
);

CREATE INDEX IX_Personajes_ExternalId ON Personajes(ExternalId);
CREATE INDEX IX_Solicitudes_PersonajeId ON Solicitudes(PersonajeId);
CREATE INDEX IX_Usuarios_Email ON Usuarios(Email);

INSERT INTO Usuarios (Email, PasswordHash, Nombre, Rol)
VALUES ('fabianjsanchezpulifo@hotail.com', 'Kakashi2403*', 'Administrador', 'Admin');
# 🧩 Solicitudes API — .NET 8 | Clean Architecture | Azure-ready

API REST para la gestión de **personajes** (importados desde Rick & Morty) y **solicitudes** asociadas.  
Incluye autenticación JWT, Swagger, EF Core (Code First/Database First) y preparación para despliegue en cloud.

---

## 🚀 Stack

- .NET 8 Web API
- Entity Framework Core (SQL Server)
- Arquitectura en capas (Clean / Hexagonal)
- AutoMapper
- JWT Bearer Authentication
- Swagger / OpenAPI
- HttpClient (consumo API externa)

---

## 🏗️ Arquitectura

0.Core (Domain)
├── EntitiesCore
└── Interfaces

1.Application
└── UseCases (lógica de negocio)

2.Infrastructure
├── Persistencia (DbContext + Entities)
├── Adapters (API externa, repositorios)
└── Services (UnitOfWork, TokenService)

API (Startup/Program, Controllers)


- **Core**: entidades de dominio e interfaces (sin dependencias externas)
- **Application**: casos de uso (orquestación)
- **Infrastructure**: EF Core, repositorios, adapters HTTP
- **API**: endpoints, configuración, middleware

---

## 🔐 Autenticación

- JWT Bearer
- Configuración en `appsettings.json`:

```json
"JwtSettings": {
  "SecretKey": "CLAVE_SEGURA_MIN_32_CHARS"
}

Swagger incluye botón Authorize para probar endpoints protegidos.
🌐 API Externa

Se consume:

https://rickandmortyapi.com/api/character
Se recorren páginas (info.next)
Se persisten personajes en BD evitando duplicados (ExternalId)
Manejo de rate limit (429 Too Many Requests) con reintentos y delay

📦 Endpoints principales
🔹 Personajes
POST /api/personajes/importar
Importa personajes desde la API externa y los guarda en BD.
GET /api/personajes
Lista personajes desde BD (no golpea la API externa).
GET /api/personajes/{id}
Detalle de personaje.
🔹 Solicitudes
POST /api/solicitudes
Crear solicitud.
GET /api/solicitudes
Listado con filtros.
GET /api/solicitudes/{id}
Detalle.
PATCH /api/solicitudes/{id}/estado
Cambio de estado con validación de transición.
🔹 Auth
POST /api/auth/login
Genera JWT.
🗄️ Base de Datos
SQL Server
EF Core
Tabla clave:
Personajes (
    Id,
    ExternalId UNIQUE,
    Nombre,
    Estado,
    Especie,
    Genero,
    Origen,
    ImagenUrl,
    FechaImport
)
⚙️ Configuración
Connection String
"ConnectionStrings": {
  "SolicitudesDb": "Server=.;Database=IntergalaxyDB;Trusted_Connection=True;TrustServerCertificate=True;"
}

▶️ Ejecución
1. Restaurar dependencias
dotnet restore
2. Ejecutar
dotnet run
3. Swagger
https://localhost:{port}/swagger
🧪 Pruebas
Proyecto Solicitudes.Tests
Cobertura mínima:
Importación de personajes
Creación de solicitud
Cambio de estado
