FoodCampus - Sistema de Delivery Universitario
Este proyecto es una aplicación de consola desarrollada en .NET 10 y C# 14, diseñada como parte del examen del segundo parcial para la asignatura de Programación Estructurada en la Universidad Tecnológica Metropolitana.

El sistema permite la gestión de un catálogo de restaurantes y el registro de pedidos bajo un esquema Maestro-Detalle, utilizando una base de datos SQL Server alojada en Somee.com.

🏗️ Arquitectura del Proyecto
La solución sigue estrictamente los principios de Clean Architecture, dividiéndose en las siguientes capas dentro del directorio /src:

Domain: Contiene las entidades puras y reglas de negocio, sin dependencias externas.

Application: Define los casos de uso, interfaces de repositorios y DTOs. Solo referencia a la capa de Domain.

Infrastructure: Implementa la persistencia de datos (Dapper/EF Core 10) y el acceso a la base de datos SQL Server.

API (Consola): Interfaz de usuario interactiva y configuración de Inyección de Dependencias. No tiene acceso directo a la capa de Infrastructure.

🛠️ Características de C# 14 Implementadas
Se han integrado las últimas novedades del lenguaje para optimizar el código:

Palabra clave field: Utilizada en los descriptores de acceso (set) de las entidades para validaciones directas (ej. evitar cantidades menores a 1) sin campos de respaldo explícitos.

Miembros de Extensión (Extension members): Implementación de propiedades estáticas para determinar el estado de apertura de los restaurantes en tiempo real.

Genéricos no vinculados (Unbound generics): Uso del operador nameof(Repository<>) para una configuración de Inyección de Dependencias más limpia y robusta.

📂 Estructura del Repositorio
El repositorio está organizado de la siguiente manera:

/db-scripts: Contiene los archivos SQL (DDL y DML) para la creación de la estructura y carga de datos iniciales.

/prompts: Repositorio de los 8 prompts estructurados utilizados para la generación asistida por IA.

/src: Código fuente de la solución .NET.

🚀 Configuración y Ejecución
Requisitos previos
SDK de .NET 10.

Conexión a internet (para la base de datos en Somee).

SQL Server 2022 Express.

Instalación
Clonar el repositorio.

Ejecutar los scripts de /db-scripts en su instancia de SQL Server.

Configurar el Connection String en la capa de Infrastructure con sus credenciales de Somee.

Ejecutar el comando:

Bash
dotnet run --project src/FoodCampus.API
🛡️ Resiliencia del Sistema
La aplicación está diseñada para ser robusta:

Uso de TryParse para evitar cierres por errores de formato en la entrada del usuario.

Captura de excepciones de conexión (timeouts o fallos de red) con mensajes amigables al usuario en consola.

📽️ Entregables de Evaluación
Screencast: [Enlace a tu video de YouTube/Drive aquí]

El video muestra el proceso de ingeniería de prompts, depuración y ejecución funcional.

Desarrollado por: Ricardo Ruiz
Carrera: TSU en Desarrollo de Software Multiplataforma
Institución: Universidad Tecnológica Metropolitana
