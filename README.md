# Manufacture-practice

CRUD de Customers, Wips y Raw Materials, con asignación de materiales a cada Wip. API en .NET, base de datos PostgreSQL y vista en Angular.

<img width="791" height="509" alt="image" src="https://github.com/user-attachments/assets/8b9b808a-08d5-4891-9030-a8fd8696614f" />
<img width="1102" height="443" alt="image" src="https://github.com/user-attachments/assets/3de69d91-1b86-4423-b449-9eeca2a9a7b5" />
<img width="1227" height="401" alt="image" src="https://github.com/user-attachments/assets/865c859c-8821-4ac1-89dc-f2573c99d724" />
<img width="938" height="326" alt="image" src="https://github.com/user-attachments/assets/9a7c3af8-c154-4d13-afc6-c260841622ca" />

## Requisitos

- .NET SDK 10.0.404
- Node.js 20.19.5 y Angular CLI
- PostgreSQL

## Cómo ejecutarla

### 1. Base de datos

El script es `DB_creation.sql` (raíz del repo).

1. Ejecuta la primera línea para crear la base:
   ```sql
   CREATE DATABASE manufacture_practice;
   ```
2. Conéctate a `manufacture_practice` (en psql: `\c manufacture_practice`).
3. Ejecuta el resto del script para crear las tablas.

### 2. API

1. Entra a la carpeta `BackEnd`.
2. En `appsettings.json`, ajusta la cadena de conexión:
   ```json
   "ConnectionStrings": {"Default": "Host=localhost;Port=5432;Database=manufacture_practice;Username=postgres;Password=<tu password>" }
   ```
3. Ejecuta:
   ```
   dotnet run
   ```
4. La API queda en `http://localhost:5282`.

### 3. Vista (Angular)

1. Entra a la carpeta `FrontEnd`.
2. Instala dependencias y arranca:
   ```
   npm install
   ng serve
   ```
3. Abre `http://localhost:4200`.

## Tablas

| Tabla | Descripción |
|---|---|
| `customer` | Catálogo de clientes |
| `raw_material` | Catálogo de materia prima |
| `wip` | Unidades en proceso; cada una pertenece a un customer |
| `wip_raw_material` | Tabla intermedia de la relación muchos a muchos entre Wip y RawMaterial; guarda `quantity_used` |

## Áreas de mejora

- **Estilos:** agregar estilos a las tablas y a los formularios de las cuatro pantallas.
- **Iconos:** reemplazar los botones de texto (Add, Update, Delete) por iconos en la tabla.
- **Wip Raw Materials:** al editar una asignación, bloquear los selects de Wip y Raw Material para que solo se pueda modificar la cantidad, ya que esos dos campos forman la llave de la tabla.
- **Usuario actual:** `updated_by` hoy se captura a mano en el formulario. Una mejor opción sería obtenerlo automáticamente a partir del usuario autenticado (login o proveedor de identidad).
- **Mensajes de error en la interfaz:** Agregar alertas visibles para el usuario cuando falle algo al guardar, ya que de momento solo se muestran en la consola (por ejemplo, datos inválidos, un campo requerido vacío o un conflicto que regrese la API), mostrando el mensaje que manda el back.
