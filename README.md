# 👨‍💻 EmployeeCoreApp: Sistema de Gestión de Empleados

Este proyecto es una aplicación web de ejemplo desarrollada con **ASP.NET Core MVC** que demuestra la implementación completa de operaciones CRUD (Crear, Leer, Actualizar, Eliminar) utilizando **Entity Framework Core (EF Core)** como ORM para la persistencia de datos.

## ⚙️ Tecnologías Utilizadas

* **Framework:** ASP.NET Core
* **Lenguaje:** C#
* **Base de Datos:** SQL Server LocalDB
* **ORM:** Entity Framework Core
* **Frontend:** HTML, CSS (Bootstrap) y Razor Pages.

---

## 🚀 Funcionalidades Principales

El sistema permite la gestión completa de registros de empleados, incluyendo su asociación a un Departamento.

| Funcionalidad | Método HTTP | Acción del Controlador | Descripción |
| :--- | :--- | :--- | :--- |
| **Listar** Empleados | GET | `Employee/AllEmployee` | Muestra la lista completa de empleados con sus respectivos departamentos. |
| **Añadir** Empleado | GET/POST | `Employee/AddAnEmployee` | Permite crear un nuevo registro de empleado. |
| **Editar** Empleado | GET/POST | `Employee/EditEmployee/{id}` | Carga los datos existentes y permite su modificación. |
| **Eliminar** Empleado | GET | `Employee/DeleteEmployee/{id}` | Elimina el registro de un empleado de la base de datos. |

---
