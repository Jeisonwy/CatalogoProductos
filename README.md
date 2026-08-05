Esta es una API RESTful desarrollada en **ASP.NET Core (.NET 10)** para la gestión de un catálogo de productos.


*   **Framework:** .NET 10 (ASP.NET Core Web API)
*   **Lenguaje:** C#
*   **Base de Datos:** SQL Server
*   **ORM:** Entity Framework Core (Code First)
*   **Documentación:** Swagger / OpenAPI
*   **Testing de API:** Postman


El proyecto sigue una **Arquitectura en 3 Capas (N-Tier)** para mantener un bajo acoplamiento:

1.  Controllers (Presentación): Exponen los endpoints HTTP, validan las peticiones de entrada y manejan las respuestas y códigos de estado HTTP.

2.  Services (Lógica de Negocio): Contienen las reglas de negocio y orquestan la comunicación entre el controlador y el acceso a datos.

3.  Repositories (Acceso a Datos): Aíslan a Entity Framework Core del resto de la aplicación. Se encargan exclusivamente de las consultas y persistencia en SQL Server.


Modelo entidad relación

```mermaid
erDiagram
    PRODUCT {
        int Id PK
        nvarchar(100) Name
        nvarchar(250) Description
        nvarchar(50) Category
        int Status
        datetime2 Timestamp
    }

//Grafica del Modelo entidad relación (Solo una tabla)

https://mermaid.ai/d/a3ab3a07-9103-4e36-977c-4a0e5fef2505


Requisitos:

.NET 10 SDK
SQL Server
Visual Studio 2022


Repositorio GitHub: 

https://github.com/Jeisonwy/CatalogoProductos



Porfavor abrir el archivo appsettings.json y verificar que la cadena de conexión apunte a la instancia local de SQL Server:


"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CatalogoProductosDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}

Aplicar las Migraciones desde connsola de paquetes
Update-Database