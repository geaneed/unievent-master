# UniEventMaster

Aplicación de escritorio desarrollada en **C# (Windows Forms)**, **Entity Framework** y **SQL Server** para centralizar la gestión de actividades académicas universitarias (charlas, seminarios y conferencias), el control de aforo y la trazabilidad de registros.

> Proyecto colaborativo desarrollado en el marco de la carrera de **Ingeniería de Sistemas de Información** en la **UPC** (curso *Fundamentos de Sistemas de Información*, ciclo 2026-10).

## Arquitectura y diseño

El sistema está estructurado bajo una **arquitectura de tres capas** para separar responsabilidades y facilitar el mantenimiento:

* **Capa de Presentación:** Interfaces en Windows Forms (Login, Dashboard, gestión de eventos, ponentes, alumnos, inscripciones, lugares, responsables y módulo de reportes con visualizaciones y `DataGridView`).
* **Capa de Negocio:** Reglas del dominio, validación de aforo y disponibilidad de espacios, prevención de inscripciones duplicadas y generación de reportes.
* **Capa de Datos / Persistencia:** Mapeo objeto-relacional con **Entity Framework** y base de datos relacional normalizada en **3FN** en **Microsoft SQL Server**.

### Trazabilidad y auditoría (`Audit Fields`)

Las entidades del sistema incorporan trazabilidad de operaciones mediante los campos de auditoría (`CreatedBy`, `CreatedAt`, `ModifiedBy`, `ModifiedAt`), gestionados desde el modelo/lógica del sistema y presentados en modo de solo lectura en las vistas de control para resguardar la integridad de los datos.

## Funcionalidades principales

* **Gestión de eventos:** Registro, edición y administración de actividades académicas con control de capacidad y programación.
* **Gestión de catálogos y actores:** Administración de alumnos (con validación de código universitario), ponentes, responsables y lugares/ambientes con su capacidad física.
* **Inscripciones y asistencia:** Vinculación de estudiantes a eventos, validación de cupos/duplicados y registro de asistencia.
* **Módulo de reportes:** Consulta de aforo (ocupados vs. disponibles), listados de asistentes por evento, consolidado por tipo de actividad e historial por estudiante.

## Tecnologías y herramientas

* **Lenguaje:** C#
* **Interfaz:** Windows Forms (.NET)
* **ORM / Acceso a datos:** Entity Framework
* **Base de datos:** Microsoft SQL Server
* **Entorno de desarrollo:** Visual Studio / SQL Server Management Studio (SSMS)

## Estructura del repositorio

* `UniEventMaster/` — Código fuente, formularios, clases de dominio y lógica de la aplicación.
* `Script_UniEvent_Final.sql` — Script de creación de la base de datos, tablas, relaciones y datos iniciales en SQL Server.
* `Accesos.txt` — Credenciales de prueba para acceder al sistema.

## Cómo ejecutarlo

1. Clona o descarga este repositorio.
2. Ejecuta `Script_UniEvent_Final.sql` en **SQL Server Management Studio (SSMS)** para crear la base de datos y los datos base.
3. Abre la solución dentro de la carpeta `UniEventMaster/` con **Visual Studio**.
4. Revisa la cadena de conexión a tu instancia local de SQL Server, compila y ejecuta con `F5`.
5. Inicia sesión utilizando los accesos de prueba indicados en `Accesos.txt`.
