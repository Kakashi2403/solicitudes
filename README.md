# Respuestas a las preguntas de liderazgo técnico (sección 9)
•
¿Como planificarías la migración completa del sistema legado en etapas graduales?
•Planificaría la migración con un enfoque incremental, priorizando la continuidad operativa y la reducción del riesgo. Primero realizaría un levantamiento funcional y técnico del sistema actual para identificar módulos, dependencias, reglas de negocio, integraciones, puntos críticos y deuda técnica. Con base en eso, dividiría la migración en fases pequeñas y controladas, empezando por componentes de menor acoplamiento y mayor valor para el negocio.

Luego definiría una estrategia tipo Strangler Fig, donde el sistema nuevo va reemplazando gradualmente funcionalidades del legado sin hacer un “big bang”. En cada etapa establecería objetivos claros: migrar un módulo, exponerlo como API moderna, validar resultados con usuarios clave y medir estabilidad antes de pasar al siguiente. También incluiría pruebas unitarias, de integración y validación funcional en cada entrega, además de un plan de rollback por si alguna salida a producción falla.

Finalmente, documentaría supuestos, riesgos, decisiones técnicas y criterios de aceptación por fase. Así la migración avanza de forma ordenada, con visibilidad para negocio y con menor impacto sobre la operación.

¿Qué estrategia usarías si el sistema legado debe operar en paralelo durante la transición?
•Si el sistema legado debe seguir funcionando durante la transición, usaría una estrategia de convivencia controlada entre ambos sistemas. La idea es que ciertas funcionalidades sigan operando en el legado mientras otras ya se atienden desde la nueva plataforma. Para lograrlo, definiría claramente qué módulos quedan en cada sistema y controlaría el enrutamiento por funcionalidad, usuario o proceso de negocio.

En este escenario implementaría mecanismos de sincronización de datos o integración temporal para evitar inconsistencias, por ejemplo mediante APIs, colas o procesos programados, dependiendo del nivel de criticidad. También establecería reglas de “fuente de verdad” para cada entidad, de modo que en cada etapa esté claro cuál sistema manda sobre los datos. Esto es clave para evitar duplicados, conflictos y errores operativos.

Adicionalmente, mantendría monitoreo, trazabilidad y métricas comparativas entre ambos entornos. Antes de apagar el legado, haría una fase de estabilización con pruebas end-to-end, revisión de datos y acompañamiento a usuarios. El objetivo es que la operación en paralelo no sea indefinida, sino una transición temporal, medible y segura.

¿Como organizarías a un equipo de 3 desarrolladores para este módulo? (roles, code reviews, ramas Git)
Organizaría al equipo asignando responsabilidades claras pero manteniendo colaboración continua. Como Lead, yo asumiría la definición técnica del módulo, lineamientos de arquitectura, estándares de calidad, revisión de decisiones críticas y acompañamiento al equipo. El segundo desarrollador podría enfocarse principalmente en backend y reglas de negocio, incluyendo casos de uso, persistencia, validaciones e integración con la API externa. El tercer desarrollador podría centrarse en API, pruebas, documentación técnica y soporte a integración, ayudando también en refactorización y cobertura de testing.

Trabajaría con una estrategia de ramas basada en main, develop y ramas feature/ por tarea. Ningún cambio entraría directo a main; todo pasaría por Pull Request hacia develop y luego por promoción controlada. Las ramas tendrían nombres descriptivos como feature/importacion-personajes, feature/auth-jwt o fix/manejo-429-api.

En cuanto a code reviews, aplicaría revisión obligatoria por al menos un compañero antes de fusionar cambios. Para cambios sensibles de arquitectura o seguridad, la revisión final la haría yo como Lead. Definiría checklist de revisión: cumplimiento de arquitectura, legibilidad, manejo de errores, pruebas, seguridad, naming y ausencia de código hardcodeado. Además, haría sesiones cortas de seguimiento técnico para desbloquear al equipo y asegurar que todos avancen alineados con el diseño del módulo.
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
