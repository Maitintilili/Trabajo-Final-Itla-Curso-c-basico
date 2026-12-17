# Sistema de Punto de Venta

Proyecto académico con .NET 10, ASP.NET Core MVC, Razor, Entity Framework Core, SQL Server y Docker. Incluye administración de categorías, clientes y productos; registro de ventas con control de existencias; facturación imprimible; anulación y reportes.

## Ejecutar con Docker

Requisitos: Docker Desktop instalado y en ejecución.

1. Copia `.env.example` como `.env` en la carpeta que contiene `compose.yaml`.
2. Edita `.env` y reemplaza `SA_PASSWORD` y `APP_PASSWORD` por contraseñas propias de al menos 12 caracteres. No compartas el archivo `.env`.
3. Inicia la aplicación con `docker compose up --build -d`.

Abre `http://localhost:8080` en la computadora donde corre Docker. Se solicitará la contraseña configurada en `APP_PASSWORD`. Para usar otro puerto, cambia `APP_PORT` en `.env`.

El proyecto puede ejecutarse desde el mismo archivo en otros equipos con Docker: cada equipo crea su propio `.env` y abre la aplicación en su propio `localhost`. Si un equipo va a alojar la aplicación para que otros dispositivos se conecten, configura HTTPS mediante un proxy inverso; el Compose incluido publica HTTP para desarrollo y no cifra el inicio de sesión. No envíes contraseñas por HTTP, ni siquiera en una red privada. En el proxy, configura `Authentication__CookieSecurePolicy=Always`. El puerto de SQL Server queda limitado al equipo anfitrión y no se publica en la red.

Si ya existe un volumen de SQL Server de una ejecución anterior, conserva en `SA_PASSWORD` la misma contraseña usada al crear ese volumen. Cambiar la variable de entorno no cambia la contraseña guardada dentro de una base existente. No elimines el volumen si quieres conservar los datos.

Para un despliegue con HTTPS, configura `DataProtection:KeyPath`, `DataProtection:CertificatePath` y `DataProtection:CertificatePassword` con un certificado PFX montado como secreto en el contenedor. Esto cifra las claves usadas para proteger las cookies de sesión. El volumen persistente de claves y el certificado deben conservarse al actualizar la aplicación para no cerrar las sesiones existentes.

La primera ejecución aplica las migraciones y crea categorías, un cliente y productos de ejemplo si las tablas correspondientes están vacías. Los datos se conservan en el volumen `sqlserver_data`; las claves de sesión se guardan en `data_protection_keys`.

Para detener los contenedores, ejecuta `docker compose down`. Para borrar también los datos guardados, ejecuta `docker compose down --volumes`.

## Ejecutar directamente con .NET

Requisitos: .NET 10 SDK y SQL Server LocalDB, SQL Server Express o una instancia accesible.

Desde la carpeta que contiene `ProyectoFinalCsBasico.slnx`, configura una contraseña para el panel en la sesión actual de PowerShell:

~~~powershell
$env:Authentication__Password = 'EscribeUnaContraseñaPropiaDe12Caracteres'
~~~

Después restaura, actualiza la base de datos y ejecuta:

~~~powershell
dotnet restore ProyectoFinalCsBasico.slnx
dotnet tool restore
dotnet ef database update --project ProyectoFinalCsBasico.Infrastructure/ProyectoFinalCsBasico.Infrastructure.csproj --startup-project ProyectoFinalCsBasico.Web/ProyectoFinalCsBasico.csproj
dotnet run --project ProyectoFinalCsBasico.Web/ProyectoFinalCsBasico.csproj --launch-profile http
~~~

La cadena de conexión local está en `ProyectoFinalCsBasico.Web/appsettings.json`. Personaliza `ConnectionStrings:DefaultConnection` para tu instancia y los datos del negocio bajo `Business` antes de imprimir facturas.

## Funciones

- Categorías: `/catalogos/Categorias`
- Clientes: `/catalogos/Clientes`
- Productos: `/catalogos/Productos` (incluye búsqueda por nombre)
- Ventas: `/Ventas/Index`
- Reportes: `/Reportes`
- Factura: desde el detalle de una venta, selecciona **Ver / Imprimir Factura**

Las ventas se guardan con sus detalles, factura y descuento de stock dentro de una transacción. Las anulaciones devuelven existencias, conservan la factura marcada como anulada y no se incluyen en los reportes de ventas completadas.

## Compilar

~~~powershell
dotnet build ProyectoFinalCsBasico.slnx
~~~

## Estructura

- `ProyectoFinalCsBasico.Domain`: entidades, excepciones y contratos de repositorio.
- `ProyectoFinalCsBasico.Application`: servicios, validación de negocio y modelos de vista.
- `ProyectoFinalCsBasico.Infrastructure`: Entity Framework Core, SQL Server, repositorios y migraciones.
- `ProyectoFinalCsBasico.Web`: controladores, vistas Razor, autenticación y configuración de la aplicación.
