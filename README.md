# Módulo de Inventario - Sistema de Taller Automotriz

Este repositorio contiene exclusivamente el **Módulo de Inventario**, desarrollado como un proyecto académico para la Universidad de Guayaquil. El objetivo principal fue implementar una solución funcional para el control de stock y gestión de repuestos.

##Alcance del Módulo
Este desarrollo se centra únicamente en la gestión de inventarios, permitiendo:
* **Control de Piezas (CRUD):** Registro, edición y eliminación de repuestos (Marca, Proveedor, Tipo y Stock).
* **Filtros de Búsqueda:** Localización de ítems por criterios específicos en tiempo real.
* **Generación de Reportes:** Exportación del inventario actual a formato **PDF**.
* **Integridad de Datos:** Validaciones de entrada y manejo de excepciones.

## Tecnologías Utilizadas
* **Lenguaje:** C# (.NET)
* **Interfaz:** Windows Forms (WinForms)
* **Base de Datos:** SQL Server

##Ejecución Local
Para probar este módulo:
1. **Clonar el repositorio:** `git clone https://github.com/tu-usuario/TallerAutomotriz-Inventario-CSharp.git`
2. **Base de Datos:** Ejecutar el script `database_schema.sql` en SQL Server.
3. **Configuración:** Ajustar la cadena de conexión en el código fuente.
4. **Abrir:** Ejecutar el archivo `.sln` en **Visual Studio 2022**.

---
*Nota: Este proyecto es de carácter académico y se limita estrictamente a la lógica y funcionalidades del módulo de inventario descrito.*
