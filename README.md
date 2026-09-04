# LinkUp Pro

LinkUp Pro es una aplicación web social construida con ASP.NET Core MVC. Permite a los usuarios crear un perfil, compartir publicaciones, interactuar con otros usuarios y jugar partidas de Battleship.

## Funcionalidades

- Registro, inicio de sesión y cierre de sesión.
- Gestión del perfil de usuario.
- Creación y consulta de publicaciones.
- Comentarios y reacciones en publicaciones.
- Gestión de amistades y solicitudes de amistad.
- Notificaciones de actividad.
- Partidas de Battleship.
- Envío de correo electrónico mediante SMTP.

## Tecnologías

- .NET 9 y ASP.NET Core MVC.
- Entity Framework Core 9 con SQL Server.
- ASP.NET Core Identity para autenticación y usuarios.
- AutoMapper para la conversión entre entidades y DTOs.
- Tailwind CSS 4 para los estilos de la aplicación.
- Node.js y pnpm para compilar los estilos frontend.

## Requisitos previos

- .NET SDK 9.
- Node.js compatible con Tailwind CSS 4.
- pnpm.
- SQL Server local o accesible desde el equipo.
- Un servidor SMTP si se necesita enviar correos.

Puedes comprobar las herramientas instaladas con:

```bash
dotnet --version
node --version
pnpm --version
```

## Configuración

1. Clona el repositorio y entra en su directorio:

	 ```bash
	 git clone <url-del-repositorio>
	 cd linkup-pro
	 ```

2. Configura la cadena de conexión en `LinkUpPro.Web/appsettings.Development.json` o mediante variables de entorno. La aplicación espera una conexión llamada `DefaultConnection` y utiliza SQL Server.

	 Ejemplo de configuración local:

	 ```json
	 {
		 "ConnectionStrings": {
			 "DefaultConnection": "Server=localhost,1433;Database=LinkUpPro;User Id=sa;Password=<tu-password>;TrustServerCertificate=true"
		 }
	 }
	 ```

3. Configura `EmailSettings` con los datos de tu proveedor SMTP si vas a utilizar recuperación de contraseña o notificaciones por correo. No guardes contraseñas reales en el repositorio; usa secretos de usuario o variables de entorno.

4. Instala las dependencias frontend:

	 ```bash
	 cd LinkUpPro.Web
	 pnpm install
	 cd ..
	 ```

## Base de datos

El proyecto incluye migraciones de Entity Framework Core para Identity y para los módulos de negocio. Desde la raíz de la solución, aplica las migraciones con:

```bash
dotnet ef database update \
	--project LinkUpPro.Infrastructure.Persistence \
	--startup-project LinkUpPro.Web
```

Si `dotnet ef` no está instalado, instálalo como herramienta global:

```bash
dotnet tool install --global dotnet-ef
```

Las migraciones de Identity se encuentran en `LinkUpPro.Infrastructure.Identity/Migrations` y las de la aplicación en `LinkUpPro.Infrastructure.Persistence/Migrations`.

## Ejecución en desarrollo

Desde la raíz del repositorio:

```bash
dotnet restore linkup-pro.slnx
dotnet run --project LinkUpPro.Web
```

La aplicación mostrará en la terminal la URL HTTP o HTTPS disponible. También puedes compilar los estilos manualmente desde `LinkUpPro.Web`:

```bash
pnpm run build
```

Para recompilar Tailwind automáticamente mientras desarrollas:

```bash
pnpm run watch
```

El proceso de compilación de .NET ejecuta `pnpm run build` automáticamente antes de compilar el proyecto web.

La configuración de servicios se registra al iniciar la aplicación desde `LinkUpPro.Web/Program.cs`. La ruta MVC predeterminada es:

```text
/{controller=Home}/{action=Index}/{id?}
```

## Compilación y comprobaciones

Para compilar toda la solución:

```bash
dotnet build linkup-pro.slnx
```

Antes de abrir un cambio, comprueba que:

- La base de datos está disponible y las migraciones se aplicaron.
- La aplicación inicia correctamente con `dotnet run --project LinkUpPro.Web`.
- Los estilos se generan con `pnpm run build`.
- Las credenciales SMTP y de SQL Server no están expuestas en el repositorio.

## Licencia

Este proyecto está bajo la licencia MIT. Consulta el archivo [LICENSE](LICENSE) para más detalles.