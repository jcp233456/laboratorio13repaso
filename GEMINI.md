# Proyecto: Laboratorio 13 Repaso

Este es un proyecto de repaso de laboratorio (Laboratorio 13) desarrollado con **Blazor Server** sobre **.NET 10.0**. El objetivo principal parece ser la gestión de diferentes tipos de productos (Alimentos, Electrónicos, Libros) utilizando herencia y persistencia en archivos JSON.

## Descripción General

La aplicación permite la gestión de inventario de productos. Utiliza una arquitectura sencilla con modelos de datos, un servicio de persistencia y componentes de interfaz de usuario en Blazor.

### Tecnologías Principales

- **Framework:** ASP.NET Core Blazor Server
- **Runtime:** .NET 10.0
- **Persistencia:** Archivos JSON locales (`Data/productos.json`)
- **Estilos:** Bootstrap (incluido en `wwwroot/lib/bootstrap`)

## Estructura del Proyecto

- `Models/`: Contiene las clases de dominio.
    - `Producto.cs`: Clase base con propiedades comunes (Código, Nombre, Descripción, Precios).
    - `Alimento.cs`, `Electronico.cs`, `Libro.cs`: Clases derivadas con atributos específicos.
- `Services/`: Lógica de negocio y persistencia.
    - `ProductoService.cs`: Maneja la lectura y escritura de productos en formato JSON. Actualmente implementado principalmente para `Electronico`.
- `Components/`:
    - `Pages/`: Páginas de la aplicación (Home, Counter, Weather, Producto).
    - `Layout/`: Plantillas de diseño como `MainLayout` y `NavMenu`.
- `Program.cs`: Configuración de la aplicación, registro de servicios y pipeline de middleware.

## Comandos Útiles

### Construcción y Ejecución

```bash
# Restaurar dependencias
dotnet restore

# Construir el proyecto
dotnet build

# Ejecutar la aplicación
dotnet run

# Ejecutar con hot reload (desarrollo)
dotnet watch
```

## Convenciones de Desarrollo

- **Nombres de Archivos:** Las clases siguen la convención PascalCase. Los componentes Blazor usan `.razor`.
- **Inyección de Dependencias:** Los servicios se registran en `Program.cs` y se inyectan en los componentes usando `@inject`.
- **Persistencia:** Se utiliza `System.Text.Json` para serializar y deserializar objetos en archivos situados en la carpeta `Data/`.
- **Estilo de Código:** Se utiliza C# moderno con `ImplicitUsings` y `Nullable` habilitado.

## Pendientes / TODOs

- [ ] Implementar la gestión de `Alimento` y `Libro` en `ProductoService` (actualmente está muy orientado a `Electronico`).
- [ ] Mejorar la validación de formularios en las páginas de ingreso.
- [ ] Asegurar que la carpeta `Data/` sea creada automáticamente si no existe al intentar guardar un producto.
