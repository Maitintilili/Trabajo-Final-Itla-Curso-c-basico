# Punto de venta · Colmado El Progreso

Aplicación académica para gestionar categorías, productos, clientes, ventas y facturas. Usa ASP.NET Core MVC, Razor, EF Core 10 y SQL Server.

## Instalar desde cero en Windows

Necesitas Git, el SDK de .NET 10 y SQL Server LocalDB o una instancia de SQL Server accesible. En PowerShell, ejecuta:

```powershell
git clone https://github.com/Maitintilili/Trabajo-Final-Itla-Curso-c-basico.git
Set-Location Trabajo-Final-Itla-Curso-c-basico
dotnet restore ProyectoFinalCsBasico.slnx
dotnet tool restore
dotnet build ProyectoFinalCsBasico.slnx
```

La configuración de `ProyectoFinalCsBasico.Web/appsettings.json` usa la instancia `(localdb)\MSSQLLocalDB` y la base `PuntoVentaDb`. Si usas LocalDB, puedes iniciarla con `sqllocaldb start MSSQLLocalDB`.

Para usar SQL Server Express en su lugar, define la conexión en la misma sesión antes de migrar y ejecutar:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=.\SQLEXPRESS;Database=PuntoVentaDb;Trusted_Connection=True;TrustServerCertificate=True'
```

Con una cuenta que pueda crear la base y las tablas, aplica las migraciones y arranca el servidor desde la raíz del repositorio:

```powershell
dotnet dotnet-ef database update --project ProyectoFinalCsBasico.Infrastructure --startup-project ProyectoFinalCsBasico.Web
dotnet run --project ProyectoFinalCsBasico.Web --launch-profile http
```

Abre [http://localhost:5239](http://localhost:5239). Usa Ctrl+C para detener el servidor. La migración carga dos categorías, tres productos y un cliente de ejemplo. El negocio y los datos de contacto son ficticios.

## Comprobar los módulos

1. En **Categorías**, **Clientes** y **Productos**, crea, consulta, edita y elimina registros de prueba. Busca «Arroz» y comprueba que pertenece a Alimentos. Intenta eliminar Alimentos mientras tenga productos.
2. En **Nueva venta**, selecciona Consumidor final. Agrega dos libras de arroz y una botella de agua. Con los precios iniciales, los subtotales son RD$ 71.00 y RD$ 25.00. Confirma el total de RD$ 96.00. El stock debe bajar de 50 a 48 y de 20 a 19, respectivamente.
3. Abre **Ventas** y selecciona el número de factura para imprimirla. La primera factura de una base nueva es FAC-000001. Cambiar el precio del producto conserva el precio de ventas previas. El sistema bloquea la eliminación de productos y clientes con ventas.
4. En **Reportes**, filtra por fechas inclusivas. Las ventas confirmadas y los productos más vendidos corresponden al período. El inventario bajo muestra las existencias actuales de cinco unidades o menos.
5. En **Ventas → Ver detalle → Anular venta**, confirma la devolución. Comprueba que el stock se restablece una sola vez, la factura sigue disponible como anulada y la venta se excluye de los ingresos.

## Arquitectura

- **Domain** define las entidades y los contratos de repositorios.
- **Application** contiene servicios, reglas de negocio y modelos de vista.
- **Infrastructure** implementa los repositorios, la transacción de venta, el contexto de EF Core, las migraciones y `AddInfrastructure()`.
- **Web** contiene los controladores, las vistas y el registro de dependencias en `Program.cs`.
