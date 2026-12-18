# PrimeVideoApp - Examen Práctico Parcial 2

Aplicación web en **ASP.NET Core MVC (.NET 10)** con **Entity Framework Core** y **PostgreSQL 18** hecha para el Examen Práctico Parcial 2 (ESPE).

## Cuentas de prueba (Admin y Consulta)

Al iniciar la aplicación, `Data/DbInitializer.cs` crea los roles y las cuentas base automáticamente:

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | `admin@primevideo.ec` | `ClaveSegura@99` |
| Consulta | `consulta@primevideo.ec` | `ClaveSegura@99` |

> Las cuentas nuevas que se registren desde `/Identity/Account/Register` quedan automáticamente con el rol **Consulta**.

## Qué incluye el proyecto

- **Database First (`PrimeVideoContext`)**: catálogo de PrimeVideo en PostgreSQL (`9.668` títulos, `37.263` personas, `31` géneros y `45` países) con búsqueda por título (`ILike`), filtro por tipo (`MOVIE` / `TV_SHOW`), paginación y vista de detalles.
- **Reportes LINQ (`/Reportes`)**: solo para rol `Administrador`. Muestra distribución por tipo y top 5 de años con más contenido.
- **ASP.NET Core Identity y Roles (`ApplicationDbContext`)**: contexto separado de `PrimeVideoContext`, control de acceso por roles (error 403 para `Consulta` en rutas de admin) y gestión de usuarios en `/AdminUsuarios`.
- **Autenticación multifactor (2FA / TOTP)**: activación con código QR generado con `qrcode.min.js` en `EnableAuthenticator` y validación de código temporal al iniciar sesión.
- **Code First (`Favorito`)**: migración `AgregarTablaFavorito` en `ApplicationDbContext` con índice único `(usuario_id, contenido_id)` y vista `/Favoritos`.
- **Extras**: envío de correo de confirmación por SMTP (`Services/SmtpEmailSender.cs`) y soporte de inicio de sesión con Google OAuth (`/signin-google`), leyendo credenciales desde `user-secrets`.

## Cómo ejecutarlo en local

1. Crear la base de datos `primevideodb` en PostgreSQL e importar `PrimeVideoDB_PostgreSQL.sql`:
   ```bash
   psql -U postgres -d primevideodb -v ON_ERROR_STOP=1 -f PrimeVideoDB_PostgreSQL.sql
   ```

2. Configurar los secretos locales (`dotnet user-secrets`) dentro de la carpeta del proyecto:
   ```bash
   dotnet user-secrets set "ConnectionStrings:PrimeVideoConnection" "Host=localhost;Port=5432;Database=primevideodb;Username=postgres;Password=TU_CLAVE"
   ```
   *(Opcional para SMTP y Google OAuth)*:
   ```bash
   dotnet user-secrets set "SmtpSettings:UserName" "tu_correo@gmail.com"
   dotnet user-secrets set "SmtpSettings:Password" "tu_clave_de_aplicacion"
   dotnet user-secrets set "SmtpSettings:FromEmail" "tu_correo@gmail.com"
   dotnet user-secrets set "Authentication:Google:ClientId" "TU_CLIENT_ID"
   dotnet user-secrets set "Authentication:Google:ClientSecret" "TU_CLIENT_SECRET"
   ```

3. Aplicar las migraciones de Identity y Favoritos:
   ```bash
   dotnet ef database update --context ApplicationDbContext
   ```

4. Levantar el proyecto:
   ```bash
   dotnet run
   ```
