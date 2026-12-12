# HumintasCris — Web API
**Estudiante:** Cristhian Leonardo Flores Carballo

Web API desarrollada en **ASP.NET Core (`net10.0`)** para la gestión de un ecosistema de comercio electrónico de humintas y productos derivados (**HumintasCris**). El proyecto implementa el patrón **Repository**, separación de responsabilidades por capas, consultas dinámicas/agregadas con **LINQ** y **Entity Framework Core** sobre **PostgreSQL**.

---

## Arquitectura y estructura del proyecto

El proyecto separa el acceso a datos, la lógica de negocio y la exposición HTTP dentro de `HumintasCris/`:

- `Controllers/` — Controladores API (`PedidosApiController.cs`, `ProductosApiController.cs`, `ReportesApiController.cs`) encargados de recibir peticiones HTTP, validar entradas y retornar códigos de estado apropiados.
- `Models/` — Entidades POCO del dominio (`Categoria.cs`, `Producto.cs`, `Pedido.cs`, `DetallePedido.cs`) y sus relaciones.
- `DTOs/` — Contratos de entrada y salida (`ProductoCatalogoDto.cs`, `ItemPedidoRequestDto.cs`, `CrearPedidoDto.cs`, `PedidoConfirmadoDto.cs`, `TopProductoDto.cs`, `StockCriticoDto.cs`, `ResumenHumintasCrisDto.cs`) para evitar exponer directamente las entidades de base de datos.
- `Interfaces/` y `Repositories/` — Contratos (`IProductoRepository.cs`, `IPedidoRepository.cs`) e implementaciones (`ProductoRepository.cs`, `PedidoRepository.cs`) que encapsulan EF Core y LINQ (`AsNoTracking()`, consultas dinámicas y agregaciones).
- `Data/` y `Migrations/` — Contexto de base de datos (`HumintasCrisDbContext.cs`) y migraciones de EF Core (`InitialMigration.cs`).
- `appsettings.json` y `Properties/launchSettings.json` — Configuración de la aplicación, cadena de conexión y perfiles de ejecución.
- `HumintasCris.http` — Archivo con peticiones HTTP de prueba para el API.

---

## Requisitos previos

- **.NET SDK** compatible con `net10.0`.
- **PostgreSQL** en ejecución.

---

## Pasos de configuración y ejecución

1. **Clonar o descomprimir el proyecto** y ubicarse en la carpeta de la solución/proyecto (donde esta este archivo `HumintasCris.slnx`).
2. **Configurar la cadena de conexión a PostgreSQL** en `HumintasCris/appsettings.json` (y/o `appsettings.Development.json`, recomendado en este) según tu entorno local.
3. **Restaurar dependencias y aplicar migraciones** de Entity Framework Core para crear el esquema en PostgreSQL:

```bash
dotnet restore
dotnet tool restore
dotnet ef database update --project HumintasCris/HumintasCris.csproj
```
4. **Ejecutar la API**
```bash
dotnet run --project HumintasCris/HumintasCris.csproj
```
5. **Abra** el **navegador** e **ingrese a** la URL http://localhost:5108/swagger/index.html
6. **Probar** los endpoints utilizando Swagger UI (habilitado en entorno de desarrollo según los paquetes incluidos) o las peticiones definidas en en el archivo `HumintasCris.http`.

---

## Servicios web (Endpoints)

1. **Catálogo Inteligente y Filtrado Dinámico** — `GET /api/productos/buscar`
   - Filtra productos mediante parámetros opcionales en query string (`categoriaId`, `precioMax`, `soloDisponibles`, `termino`) usando LINQ diferido, `AsNoTracking()`, ordenamiento y proyección a `ProductoCatalogoDto` (`200 OK`).
2. **Procesamiento Transaccional de Pedidos (Checkout)** — `POST /api/pedidos`
   - Recibe `CrearPedidoDto`, valida automáticamente el modelo, ejecuta una transacción en base de datos, verifica existencia y stock de cada producto, calcula precios y totales en el servidor (regla *Zero Trust* con `decimal`), descuenta stock, registra `Pedido` y `DetallePedido` y confirma (`201 Created`, o `404` / `400` / `409` según corresponda).
3. **Analítica de Ventas e Inventario Crítico** — `GET /api/reportes/consultar`
   - Calcula mediante agregaciones LINQ en base de datos los ingresos totales acumulados, total de pedidos, top 3 de productos más vendidos y alertas de stock crítico (`<= 5` unidades), devolviendo un DTO consolidado (`200 OK`).
