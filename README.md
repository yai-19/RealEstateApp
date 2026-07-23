# RealEstateApp

Plataforma web integral de gestión inmobiliaria y API REST.

---

# Equipo de Desarrollo

| Nombre | Matrícula |
|:--------|:----------|
| Aliandy Jiménez | 2025-1018 |
| Waldin Ceballos | 2025-1112 |
| Yailyn Santana | 2025-1104 |

---

# Descripción General

**RealEstateApp** es una aplicación web desarrollada con **ASP.NET Core MVC (.NET 9)** que ofrece una solución completa para la compra, venta y alquiler de propiedades inmobiliarias, junto con una **API REST** para desarrolladores externos.

La plataforma permite:

## Visitantes (Público)

- Explorar el catálogo de propiedades disponibles.
- Buscar propiedades mediante filtros avanzados:
  - Tipo de propiedad.
  - Rango de precio.
  - Cantidad de habitaciones.
  - Cantidad de baños.
- Visualizar la ficha técnica completa con carrusel de imágenes.
- Consultar el directorio público de agentes ordenados alfabéticamente.

## Clientes

- Registrarse y activar su cuenta mediante correo electrónico.
- Guardar y eliminar propiedades de favoritos.
- Realizar ofertas económicas.
- Comunicarse directamente con el agente mediante chat.

## Agentes

- Registrarse (requiere aprobación del administrador).
- Administrar propiedades.
- Gestionar ofertas recibidas.
- Responder mensajes de clientes.

## Administradores

- Administrar el dashboard.
- Gestionar agentes.
- Gestionar clientes.
- Gestionar administradores y desarrolladores.
- Administrar catálogos del sistema.

## Desarrolladores

- Consumir la API REST para integrar el sistema con aplicaciones de terceros.

---

# Tecnologías Utilizadas

| Tecnología | Uso |
|:-----------|:----|
| .NET 9 / ASP.NET Core MVC | Framework principal |
| ASP.NET Core Web API | Servicios REST |
| Entity Framework Core | ORM Code First |
| SQL Server | Base de datos |
| ASP.NET Core Identity | Autenticación y roles |
| MailKit / MimeKit | Envío de correos |
| AutoMapper | Mapeo de objetos |
| Bootstrap 5 + CSS | Diseño responsivo |

---

# Arquitectura

El proyecto implementa **Onion Architecture**, garantizando separación de responsabilidades e inversión de dependencias.

```text
RealEstateApp
│
├── RealEstateApp.Core.Domain
├── RealEstateApp.Core.Application
├── RealEstateApp.Infrastructure.Persistence
├── RealEstateApp.Infrastructure.Identity
├── RealEstateApp.Infrastructure.Shared
├── RealEstateApp (MVC)
└── RealEstateApi (REST API)
```

## RealEstateApp.Core.Domain

Contiene:

- Entidades del dominio.
- Enumeraciones.
- Configuraciones del dominio.
- No depende de infraestructura.

---

## RealEstateApp.Core.Application

Contiene:

- Servicios.
- Interfaces.
- DTOs.
- ViewModels.
- AutoMapper Profiles.

Depende únicamente del proyecto **Domain**.

---

## RealEstateApp.Infrastructure.Persistence

Contiene:

- ApplicationDbContext.
- Repositorios.
- Fluent API.
- Datos semilla.

---

## RealEstateApp.Infrastructure.Identity

Contiene:

- IdentityContext.
- AppUser.
- Servicios de autenticación.
- Roles.
- Usuarios por defecto.

---

## RealEstateApp.Infrastructure.Shared

Servicios compartidos como:

- EmailService (SMTP).

---

## RealEstateApp (MVC)

Contiene:

- Controllers.
- Views.
- Middleware.
- wwwroot.

---

## RealEstateApi

API REST para desarrolladores.

Incluye endpoints para:

- Propiedades.
- Agentes.
- Tipos de propiedades.
- Tipos de ventas.
- Mejoras.

---

# Funcionalidades Principales

## Módulo Público

- Búsqueda avanzada.
- Ficha técnica.
- Directorio de agentes.

---

## Módulo Cliente

- Registro.
- Activación por correo.
- Favoritos.
- Ofertas.
- Chat.

---

## Módulo Agente

- Gestión de propiedades.
- Gestión de ofertas.
- Gestión de consultas.
- Perfil.

---

## Módulo Administrador

- Dashboard.
- Gestión de agentes.
- Gestión de clientes.
- Gestión de administradores.
- Gestión de catálogos.

---

## API REST

Servicios para integración externa.

---

# Seguridad

- Protección CSRF.
- Validación de usuarios activos.
- Confirmación mediante tokens.
- Integridad referencial.
- Eliminación segura.

---

# Requisitos del Sistema

- Visual Studio 2022 (17.8+)
- .NET 9 SDK
- SQL Server / SQL Server Express / LocalDB

Instalar EF CLI:

```bash
dotnet tool install --global dotnet-ef
```

---

# Configuración

## 1. Configurar appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=RealEstateAppDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true",
    "IdentityConnection": "Server=.;Database=RealEstateAppDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  },
  "MailSettings": {
    "EmailFrom": "tu_correo@gmail.com",
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUser": "tu_correo@gmail.com",
    "SmtpPass": "tu_app_password",
    "DisplayName": "RealEstateApp"
  }
}
```

---

## 2. Aplicar Migraciones

Persistence

```bash
dotnet ef database update \
--project RealEstateApp.Infrastructure.Persistence \
--startup-project RealEstateApp \
--context ApplicationDbContext
```

Identity

```bash
dotnet ef database update \
--project RealEstateApp.Infrastructure.Identity \
--startup-project RealEstateApp \
--context IdentityContext
```

---

## 3. Ejecutar

```bash
cd RealEstateApp
dotnet run
```

La aplicación iniciará en:

```
http://localhost:5135
```

o

```
https://localhost:7259
```

---

# Estructura del Proyecto

```text
RealEstateApp/
│
├── RealEstateApp.Core.Domain/
│   ├── Common/
│   ├── Entities/
│   └── Settings/
│
├── RealEstateApp.Core.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Mappings/
│   ├── Services/
│   └── ViewModels/
│
├── RealEstateApp.Infrastructure.Persistence/
│   ├── Contexts/
│   ├── Repositories/
│   └── Seeds/
│
├── RealEstateApp.Infrastructure.Identity/
│   ├── Contexts/
│   ├── Entities/
│   ├── Seeds/
│   └── Services/
│
├── RealEstateApp.Infrastructure.Shared/
│   └── Services/
│
├── RealEstateApp/
│   ├── Controllers/
│   ├── Views/
│   └── wwwroot/
│
└── RealEstateApi/
    └── Controllers/
```

---

# Características Principales

- Arquitectura Onion.
- ASP.NET Core MVC (.NET 9).
- ASP.NET Core Web API.
- Entity Framework Core (Code First).
- SQL Server.
- ASP.NET Core Identity.
- MailKit y MimeKit.
- AutoMapper.
- Catálogo inmobiliario.
- Favoritos.
- Sistema de ofertas.
- Chat entre clientes y agentes.
- Dashboard administrativo.
- Protección CSRF.
- Integridad referencial.
- Diseño responsive.

---

# Licencia

Proyecto desarrollado con fines académicos.
