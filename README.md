# SolidAuth

API de **registro y login** en **.NET 10** con **JWT**, **refresh tokens rotativos** y una arquitectura por capas pensada para explicar **SOLID** con código real.

Incluye una **UI mínima** (HTML/CSS/JS sin frameworks) servida por la propia API para probar el flujo completo desde el navegador.

---

## Qué implementa

### Seguridad

| Medida | Cómo está hecha |
| --- | --- |
| Hash de contraseñas | **BCrypt** con work factor 12 (`BCryptPasswordHasher`) |
| Tokens opacos | Refresh token de 256 bits aleatorios; en la base solo se guarda su **hash SHA-256** |
| Rotación de refresh tokens | Cada refresh revoca el token usado y emite uno nuevo |
| Access token | JWT **HS256** de vida corta (15 min) con claims `sub`, `email` y `role` |
| Bloqueo de cuenta | 5 intentos fallidos → bloqueo por 15 minutos (regla en el dominio) |
| Enumeración de cuentas | Mismo mensaje y mismo costo de verificación si el email no existe |
| Fuerza bruta | **Rate limiting** por IP (10 req/min) sobre `/api/auth/*` |
| Superficie de datos | El perfil público no expone hash, intentos fallidos ni fecha de bloqueo |
| Configuración | La clave JWT se valida al arrancar (mínimo 32 bytes) y en producción llega por variables de entorno |

> El access token **no** se persiste. El refresh token viaja en el cuerpo de la respuesta, nunca en la URL.

---

## Arquitectura y SOLID

```
src/
├── SolidAuth.Domain          # Entidades y reglas de negocio (sin dependencias)
├── SolidAuth.Contracts       # DTOs de entrada/salida de la API
├── SolidAuth.Application     # Casos de uso + puertos (interfaces)
├── SolidAuth.Infrastructure  # EF Core, BCrypt, JWT (adaptadores)
└── SolidAuth.Api             # Endpoints, autenticación, UI estática
tests/
├── SolidAuth.UnitTests       # Dominio y caso de uso con dobles en memoria
└── SolidAuth.IntegrationTests# Flujo HTTP real con WebApplicationFactory
```

La dirección de dependencias es siempre **hacia adentro**:

```
Api ──▶ Infrastructure ──▶ Application ──▶ Domain
 │                              │             ▲
 └──────────────────────────────┴─────────────┘
```

El dominio no referencia nada. La aplicación solo conoce sus propios puertos. La infraestructura y la API dependen de esas abstracciones.

### S — Single Responsibility

Cada clase tiene una razón para cambiar:

- `Email` valida y normaliza emails. Nada más.
- `Password` aplica la política de contraseñas. Nada más.
- `User` protege las reglas del agregado (bloqueo, rol).
- `AuthService` orquesta el flujo de autenticación.
- `JwtAccessTokenIssuer` solo firma access tokens.
- `BCryptPasswordHasher` solo hashea contraseñas.

Cuando un endpoint mezcla validación, criptografía y persistencia, cualquier cambio en una de esas áreas obliga a tocar el mismo archivo. Acá cada motivo de cambio vive en una clase distinta.

### O — Open/Closed

El sistema se extiende sin modificar lo existente:

```csharp
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string passwordHash);
}
```

Para migrar de BCrypt a Argon2 alcanza con crear `Argon2PasswordHasher : IPasswordHasher` y cambiar el registro en `DependencyInjection`. Ni el dominio ni los casos de uso se tocan.

### L — Liskov Substitution

Cualquier implementación de un puerto es intercambiable:

- `EfUserRepository` (producción) y un repositorio en memoria (tests) respetan el mismo contrato `IUserRepository`.
- `SystemClock` y `FixedClock` respetan `IClock`.

Los tests del caso de uso no usan base de datos ni BCrypt real y aun así validan las mismas reglas, porque los dobles cumplen el contrato.

### I — Interface Segregation

Los puertos son pequeños y específicos:

```csharp
public interface IUserRepository        // usuarios
public interface IRefreshTokenRepository// sesiones
public interface IPasswordHasher        // contraseñas (BCrypt)
public interface ITokenHasher           // tokens opacos (SHA-256)
public interface IAccessTokenIssuer     // emisión de JWT
public interface IRefreshTokenFactory   // generación de tokens aleatorios
```

`ITokenHasher` está separado de `IPasswordHasher` a propósito: una contraseña necesita un hash **lento con salt**, un token aleatorio de 256 bits se verifica por igualdad. Forzar una sola interfaz obligaría a implementaciones a cargar métodos que no necesitan.

### D — Dependency Inversion

La aplicación define los puertos; la infraestructura los implementa:

```csharp
public interface IUserRepository
{
    Task<User?> FindByEmailAsync(Email email, CancellationToken ct = default);
    Task<User?> FindByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task UpdateAsync(User user, CancellationToken ct = default);
}
```

`AuthService` depende de `IUserRepository`, no de `AppDbContext`. El cableado concreto se hace una sola vez, en `src/SolidAuth.Infrastructure/DependencyInjection.cs`, siguiendo el **composition root**:

```csharp
services.AddScoped<IUserRepository, EfUserRepository>();
services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();
```

---

## Flujo de autenticación

```
Registro / Login
      │
      ├─▶ Dominio valida Email y Password
      ├─▶ AuthService hashea con BCrypt
      ├─▶ Emite access token (JWT, 15 min)
      └─▶ Crea refresh token (7 días) y guarda su hash

Refresh
      │
      ├─▶ Busca refresh token por SHA-256
      ├─▶ Verifica que siga activo
      ├─▶ Revoca el token usado
      └─▶ Emite access + refresh nuevos

Logout
      └─▶ Revoca el refresh token (idempotente)
```

---

## Endpoints

| Método | Ruta | Descripción | Respuestas |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | Crea cuenta y abre sesión | `201`, `400`, `409` |
| `POST` | `/api/auth/login` | Valida credenciales | `200`, `400`, `401`, `423`, `429` |
| `POST` | `/api/auth/refresh` | Rota el refresh token | `200`, `400`, `401` |
| `POST` | `/api/auth/logout` | Revoca el refresh token | `204` |
| `GET` | `/api/profile` | Perfil del usuario autenticado | `200`, `401` |

`423 Locked` indica cuenta bloqueada por intentos fallidos. `429 TooManyRequests` indica rate limit alcanzado.

---

## Arranque rápido

Requisitos: **.NET SDK 10**.

```bash
git clone https://github.com/rockyet12/solid-auth.git
cd solid-auth

dotnet restore
dotnet run --project src/SolidAuth.Api
```

La API queda en **http://localhost:5180**:

- UI: <http://localhost:5180/>
- Scalar (OpenAPI interactivo): <http://localhost:5180/scalar/v1>

En desarrollo la base SQLite (`solidauth.db`) se crea y migra automáticamente al iniciar.

### Probar con curl

```bash
# Registro
curl -i -X POST http://localhost:5180/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"demo@example.com","password":"segura12345"}'
# 201 + tokens

# Login
curl -i -X POST http://localhost:5180/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"demo@example.com","password":"segura12345"}'
# 200 + tokens

# Endpoint protegido
curl -i http://localhost:5180/api/profile \
  -H "Authorization: Bearer <accessToken>"
# 200 {"id":"...","email":"...","role":"Member"}

# Refresh (rotación)
curl -i -X POST http://localhost:5180/api/auth/refresh \
  -H "Content-Type: application/json" \
  -d '{"refreshToken":"<refreshToken>"}'
# 200; reutilizar el token anterior devuelve 401
```

---

## Tests

```bash
dotnet test
```

- **30 tests unitarios**: value objects, reglas del agregado y caso de uso con dobles en memoria.
- **9 tests de integración**: HTTP real sobre `WebApplicationFactory`, con SQLite temporal aislada por ejecución.

Casos cubiertos: email duplicado sin importar mayúsculas, contraseña débil, credenciales incorrectas, bloqueo tras 5 intentos, rotación y reutilización de refresh tokens, expiración, logout y acceso al endpoint protegido.

---

## Configuración

En `src/SolidAuth.Api/appsettings.json`:

```json
{
  "ConnectionStrings": { "Default": "Data Source=solidauth.db" },
  "Jwt": {
    "Issuer": "SolidAuth",
    "Audience": "SolidAuth.Client",
    "SigningKey": "dev-only-signing-key-change-me-please-32+bytes",
    "AccessTokenLifetime": "00:15:00"
  },
  "Auth": { "RefreshTokenDays": 7 }
}
```

**En producción**, sobreescribí la clave por entorno (nunca la dejes en el archivo):

```bash
export ConnectionStrings__Default="Data Source=/var/lib/solidauth/solidauth.db"
export Jwt__SigningKey="$(openssl rand -base64 48)"
```

`JwtOptions.Validate()` corta el arranque si la clave tiene menos de 32 bytes o la vida del access token sale de rango.

---

## Migraciones

```bash
# Aplicar migraciones manualmente
dotnet ef database update \
  --project src/SolidAuth.Infrastructure \
  --startup-project src/SolidAuth.Api

# Crear una migración nueva
dotnet ef migrations add NombreDeLaMigracion \
  --project src/SolidAuth.Infrastructure \
  --startup-project src/SolidAuth.Api \
  --output-dir Persistence/Migrations
```

---

## Estructura de archivos

```
solid-auth/
├── src/
│   ├── SolidAuth.Domain/
│   │   ├── DomainException.cs
│   │   ├── Users/            # Email, Password, User, UserRole, excepciones
│   │   └── Sessions/         # RefreshToken
│   ├── SolidAuth.Contracts/
│   │   └── Auth/             # requests, AuthResponse, UserResponse
│   ├── SolidAuth.Application/
│   │   ├── Abstractions/     # puertos (interfaces)
│   │   └── Auth/             # AuthService, AuthException, AuthSettings
│   ├── SolidAuth.Infrastructure/
│   │   ├── Persistence/      # DbContext, configuraciones, repositorios, migraciones
│   │   ├── Security/         # BCrypt, JWT, generador de tokens, reloj
│   │   └── DependencyInjection.cs
│   └── SolidAuth.Api/
│       ├── Endpoints/        # auth y perfil
│       ├── wwwroot/          # UI mínima
│       └── Program.cs
└── tests/
    ├── SolidAuth.UnitTests/
    └── SolidAuth.IntegrationTests/
```

---

## Stack

| Capa | Tecnología |
| --- | --- |
| API | ASP.NET Core 10 · Minimal APIs |
| Datos | EF Core 10 · SQLite |
| Autenticación | JWT Bearer (HS256) + refresh tokens rotativos |
| Hash de contraseñas | BCrypt.Net-Next |
| Documentación | OpenAPI + Scalar |
| Tests | xUnit + `Microsoft.AspNetCore.Mvc.Testing` |
| UI | HTML, CSS y JavaScript sin dependencias |
