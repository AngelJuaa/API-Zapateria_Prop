# Zapatería: API REST en ASP.NET Core (.NET 10)


**Tema del proyecto:** Control de proveedores, catálogo, inventario y ventas de una zapatería.

## Tablas
| Tabla | Guarda | Relación |
|---|---|---|
| Proveedores | Quién surte las marcas | 1 proveedor → N marcas |
| Marcas | Marcas de calzado | 1 marca → N zapatos |
| Categorias | Tipo de calzado | 1 categoría → N zapatos |
| Zapatos | Modelo, color y precio | 1 zapato → N inventarios |
| Inventarios | Existencias por talla | 1 inventario → N ventas |
| Ventas | Ventas a clientes | Pertenece a un inventario |

## Diagrama
```mermaid
erDiagram
    Proveedores ||--o{ Marcas : surte
    Marcas ||--o{ Zapatos : fabrica
    Categorias ||--o{ Zapatos : clasifica
    Zapatos ||--o{ Inventarios : tiene
    Inventarios ||--o{ Ventas : registra
```

## Cómo correrlo
Requisitos: SDK de .NET 10, SQL Server en `localhost,1433` y la herramienta `dotnet ef`
(`dotnet tool install --global dotnet-ef`).

1. Ajusta `ConnectionStrings:StoreConnection` en `Backend/appsettings.json` con tu usuario y contraseña.
2. Dentro de `Backend`:
   ```
   dotnet restore
   dotnet ef database update
   dotnet run --launch-profile http
   ```
3. La API queda en `http://localhost:5282` y el documento OpenAPI en `/openapi/v1.json`.

La migración `InitialCreate` ya está creada. Para hacer una nueva: `dotnet ef migrations add NombreDelCambio`.

Usuario de prueba: `admin` / `12345` (sección `Auth` de `appsettings.json`).
Los controladores de proveedor y venta requieren el token (`Authorization: Bearer ...`).

## Endpoints
Para `proveedor`, `marca`, `categoria`, `zapato`, `inventario` y `venta`:
`GET /api/{entidad}`, `GET /api/{entidad}/{id}`, `POST`, `PUT /{id}`, `DELETE /{id}`.

Además: `POST /api/auth/login` y `GET /api/zapato/{id}/precio-usd` (usa la API pública de Frankfurter).

Códigos: 200, 201, 400 (validación), 401 (sin token), 404 (no existe),
409 (nombre repetido o registro con hijos), 503 (API externa caída).

## Inyección de dependencias
| Ciclo de vida | Dónde | Por qué |
|---|---|---|
| Singleton | `TokenService` | No guarda estado por petición; basta una instancia |
| Scoped | `StoreContext`, repositorio genérico, servicios y validadores | Comparten el mismo contexto durante una petición |
| Transient | `TipoCambioService` (registrado con `AddHttpClient`) | Se crea cada vez que se pide; la fábrica reutiliza las conexiones |

Los servicios de las entidades son *keyed services* y se inyectan con `[FromKeyedServices("zapatoService")]`, etc.

## Pruebas
- Postman: importa `Zapateria.postman_collection.json` y ejecuta la colección completa en orden (Run collection).
- Visual Studio / VS Code: `Backend/Backend.http`.

## CORS: demostración antes y después
1. En otra terminal, dentro de `Frontend`: `python -m http.server 3000` y abre `http://localhost:3000`.
2. **Antes:** en `appsettings.json` deja `"AllowedOrigins": []`, reinicia la API y pulsa "Listar zapatos".
   El navegador bloquea la respuesta (F12 → Console).
3. **Después:** restaura `[ "http://localhost:3000" ]`, reinicia y repite. Ahora responde y en
   F12 → Network aparece el header `Access-Control-Allow-Origin`.



| Archivo | Qué mostrar |
|---|---|
| 200.png | GET lista |
| 201.png | POST, con el header Location |
| 400.png | FK inexistente o campo vacío |
| 401.png | Ventas sin token |
| 404.png | Id inexistente |
| 409.png | Eliminar proveedor con marcas |
| cors-antes.png | Consola del navegador con el bloqueo |
| cors-despues.png | Network con `Access-Control-Allow-Origin` |
