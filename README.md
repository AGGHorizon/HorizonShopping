# Horizon Shopping

**Desarrollado por AGG Horizon**

## Descripción

Horizon Shopping es una aplicación para gestionar listas de la compra de forma sencilla, rápida y organizada por secciones.

El proyecto comenzó como una aplicación de escritorio desarrollada con C# y Windows Forms y evolucionó hacia una arquitectura por capas que permite reutilizar la lógica de negocio desde diferentes interfaces.

Actualmente, el desarrollo principal se realiza con .NET MAUI, utilizando Android como plataforma principal de ejecución y pruebas.

Horizon Shopping es un proyecto personal desarrollado durante la formación en Desarrollo de Aplicaciones Web (DAW), con el objetivo de aplicar conocimientos de programación, arquitectura de software, persistencia de datos y desarrollo de aplicaciones multiplataforma.

## Tecnologías utilizadas

- C#
- .NET 8
- .NET MAUI
- XAML
- Android
- Windows Forms
- JSON
- Supabase
- PostgreSQL
- Visual Studio 2022
- Git y GitHub

## Arquitectura

La solución de Visual Studio, denominada `AGG Horizon`, está organizada en tres proyectos:

- **HorizonShopping.Core:** contiene la lógica compartida, los modelos, los Controllers y los Repositories.
- **HorizonShopping.Maui:** contiene la interfaz principal de la aplicación, desarrollada con .NET MAUI.
- **HorizonShopping.WinForms:** conserva la interfaz de la primera etapa del proyecto y se mantiene como versión Legacy.

La arquitectura separa la interfaz de usuario, la gestión de la lógica de negocio y el acceso a los datos.

La documentación técnica se encuentra en la carpeta `Documentation`.

## Funcionalidades

### Gestión de productos

- Añadir productos individualmente o en una misma operación.
- Editar nombres y cantidades.
- Eliminar productos.
- Organizar los productos por secciones.
- Asignar automáticamente una cantidad inicial de 1.
- Finalizar la compra.

### Gestión de secciones

- Crear secciones personalizadas.
- Editar y eliminar secciones.
- Consultar todos los productos.
- Filtrar productos por sección.
- Mostrar las secciones dinámicamente.
- Acceder a las opciones de cada sección mediante pulsación prolongada.

### Reconocimiento de iconos

La aplicación identifica iconos representativos a partir del nombre de los productos mediante un sistema local de reconocimiento basado en palabras clave, variantes y alias.

No requiere servicios externos ni conexiones a Internet para identificar los iconos.

### Apariencia y configuración

La aplicación incluye diferentes opciones de configuración:

- Personalización de la apariencia.
- Información sobre la aplicación.
- Sincronización entre dispositivos.
- Guía de ayuda integrada.

Los temas disponibles son:

- Lila.
- Rojo.
- Verde.
- Rosa.
- Amarillo.

El tema seleccionado se guarda mediante las preferencias de la aplicación y se recupera al volver a iniciarla.

### Persistencia local

La aplicación utiliza archivos JSON para conservar los datos localmente en el dispositivo.

La configuración visual se almacena mediante las preferencias de la aplicación.

### Sincronización entre dispositivos

Horizon Shopping utiliza Supabase como backend y PostgreSQL como base de datos remota.

Las funcionalidades implementadas incluyen:

- Vinculación de dispositivos mediante un código temporal de seis cifras.
- Compartición de una misma lista entre dispositivos vinculados.
- Sincronización de productos y secciones.
- Propagación de modificaciones y eliminaciones.
- Gestión de conflictos de edición.
- Gestión de eliminaciones mediante marcas de borrado lógico (*tombstones*).
- Recuperación y envío de cambios pendientes después de una desconexión.
- Sincronización automática mientras la aplicación está activa.

La sincronización se ha probado en dos dispositivos Android físicos, incluyendo operaciones de alta, modificación y eliminación, así como escenarios de desconexión y reconexión.

### Ayuda integrada

La aplicación incorpora una sección de ayuda que explica visualmente las principales funciones mediante instrucciones y capturas de pantalla.

## Android

La aplicación se desarrolla con .NET MAUI y se ejecuta en Android.

Se ha generado una versión APK firmada y se ha instalado correctamente en dispositivos Android físicos para realizar pruebas de funcionamiento.

## Estado del proyecto

Las funcionalidades principales de gestión de productos, secciones, personalización, persistencia local, ayuda y sincronización entre dispositivos están implementadas y probadas.

El proyecto continúa en evolución, con especial atención a la calidad del código, la seguridad, la documentación y la preparación de futuras versiones.

## Evolución del proyecto

1. Desarrollo inicial mediante Windows Forms.
2. Separación de responsabilidades mediante Models, Controllers y Repositories.
3. Consolidación de `HorizonShopping.Core`.
4. Migración de la interfaz principal a .NET MAUI.
5. Incorporación de productos, secciones y personalización visual.
6. Integración de Supabase y desarrollo de la sincronización entre dispositivos.
7. Incorporación de reconocimiento local de iconos.
8. Desarrollo de la ayuda integrada.
9. Generación e instalación de la versión APK para Android.

## Próximos objetivos

- Revisar la arquitectura y la calidad del código.
- Seguir comprobando la seguridad del backend.
- Preparar futuras versiones de distribución.
- Evaluar funcionalidades como códigos de barras, favoritos, precios y exportación de listas.
- Mantener actualizada la documentación.

## Autor

**AGG Horizon**

Antonio Gómez García

Proyecto personal de aprendizaje desarrollado durante los estudios de Desarrollo de Aplicaciones Web (DAW).