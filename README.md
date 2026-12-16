# 🥟 Tutti Panzerotti — Sistema de Gestión Comercial

Aplicación de escritorio desarrollada en **C#** con **Windows Forms** y **SQLite** para la administración de un emprendimiento gastronómico. El sistema fue desarrollado como proyecto final integrador y se encuentra actualmente en uso real, cubriendo el circuito completo desde la toma de pedidos hasta la entrega, registro de ventas y reportes.

---

## 🚀 Funcionalidades principales

- **📋 Catálogo:** Administración de sabores con precios diferenciados (por unidad y por empanada) y control de stock en tiempo real.
- **🛒 Pedidos:**
  - **Identificación por teléfono:** Si el cliente ya está registrado en la base de datos, sus datos se autocompletan; de lo contrario, permite cargarlo en el momento.
  - **Control de tope y stock:** Definición de un límite máximo de unidades por pedido y selección de sabores desde el catálogo (mostrando únicamente los que tienen stock disponible).
  - **Grilla temporal (carrito):** Indica cuántas unidades faltan para completar el pedido y permite quitar sabores cargados recuperando el cupo (habilitando nuevamente la edición del tope general si se vacía la grilla). Los datos se guardan en la base recién al confirmar el pedido.
  - **Administración:** Modificación y cancelación de pedidos ya registrados.
- **💰 Ventas:**
  - **Registro de cobros:** Soporta efectivo, transferencia o pago combinado, calculando automáticamente la ganancia neta.
  - **Cierre de ciclo:** Permite marcar los pedidos como *Entregado* tanto desde Ventas como desde Logística.
  - **Modificación y reversión:** Al eliminar una venta, el registro vuelve como pedido activo al módulo de Pedidos; para eliminarlo de forma definitiva hay que cancelarlo desde allí.
- **👥 Clientes:** Alta, modificación, búsqueda y baja lógica (estado activo/inactivo).
- **🚚 Logística:**
  - **Armado y ordenamiento de rutas:** Integración con la **API de Google Gemini** para ordenar las direcciones de entrega y armar un enlace concatenado de Google Maps, el cual se visualiza directamente dentro de un control **WebView2**.
  - **Códigos QR:** Generación de códigos QR con **QRCoder** a partir del enlace de la ruta para poder abrirlo rápido desde el celular.
  - **Plan de respaldo automático:** Si la capa gratuita de la API no está disponible o se queda sin cuota, el sistema avisa al usuario y arma el recorrido siguiendo el orden en que aparecen los pedidos en la grilla.
- **📊 Reportes y Estadísticas:**
  - **Consulta por fecha:** Visualización de las ventas realizadas y entregadas en una fecha específica.
  - **Rankings:** Detalle de cantidad/frecuencia y monto total recaudado para el sabor más vendido, el cliente más frecuente y el volumen general de ventas.
  - **Exportación en PDF:** Generación de reportes con **QuestPDF**, mostrando el balance por medio de pago (totales y porcentajes entre efectivo y transferencia) y el rendimiento semanal.
- **🔐 Seguridad y Control de Acceso:** Inicio de sesión con PIN y pregunta de seguridad guardados con cifrado hash **SHA-256**.

---

## 🛠️ Tecnologías utilizadas

- **Lenguaje y Framework:** C# (.NET) / Windows Forms
- **Base de datos:** SQLite
- **Librerías e Integraciones:**
  - `WebView2` (visualización de Google Maps)
  - `Google Gemini API` (optimización de rutas)
  - `QRCoder` (generación de códigos QR)
  - `QuestPDF` (generación de reportes en PDF)
- **Entorno de desarrollo:** Visual Studio

---

## 🗄️ Estructura de la base de datos

El repositorio incluye el archivo `BaseDatos.db` con todas las tablas creadas (`Clientes`, `Sabores`, `Pedidos`, `Detalle_Pedidos`, `Ventas` y `Credenciales`). La base se sube vacía (sin datos reales de clientes) para proteger la privacidad y permitir probar el sistema desde cero.

---
## 📄 Documentación del Proyecto
Podés consultar la documentación completa, diagramas y casos de uso en el siguiente enlace:
👉 [Ver Documentación en Google Drive](https://docs.google.com/document/d/1JmKUgme_E1mJH9sAPqvMhJ9lDxz869AX6vqmfV3tJGM/edit?usp=sharing)
---
## ⚙️ Instalación y ejecución

1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/PedritoSchool/TuttiPanzerotti_Proyecto_Integrador.git](https://github.com/PedritoSchool/TuttiPanzerotti_Proyecto_Integrador.git)
   ```
2. Abrir el archivo de solución (`.sln`) en **Visual Studio**.
3. Verificar que el archivo `BaseDatos.db` tenga configurada la propiedad *Copiar en el directorio de salida* como `Copiar si es posterior`.
4. Compilar y ejecutar el proyecto (`F5`).

---

## 👨‍💻 Autor

**Pedro Joaquín Giacone**  
Estudiante de Tecnicatura Superior en Desarrollo de Software · San Francisco, Córdoba
