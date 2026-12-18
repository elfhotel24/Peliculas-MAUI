# Peliculas-MAUI

Aplicación móvil y de escritorio desarrollada con **.NET MAUI** para explorar, visualizar y gestionar un catálogo de películas.

## 🎬 Descripción
Proyecto multiplataforma construido con .NET MAUI (C# y XAML) enfocado en la gestión y presentación de películas, aplicando navegación entre vistas, enlace de datos (Data Binding) y diseño adaptable a Android, iOS, Windows y macOS.

## ✨ Funcionalidades
- Listado de películas en interfaz gráfica adaptable (CollectionView / ListView).
- Vista de detalle de cada película (título, género, sinopsis, año, póster).
- Navegación entre páginas mediante Shell / NavigationPage.
- Gestión de datos y estado de la aplicación (modelos y ViewModels / servicios).
- Interfaz con estilos personalizados en XAML y recursos compartidos.

## 🛠️ Tecnologías utilizadas
- C#
- .NET MAUI
- XAML
- Patrón MVVM / Data Binding
- Visual Studio 2022

## 📁 Estructura del proyecto
- `Models/` — Clases de modelo (Película, Categoría, etc.).
- `Views/` — Páginas XAML de la interfaz (listado, detalle, etc.).
- `ViewModels/` — Lógica de presentación (si aplica).
- `Services/` — Acceso a datos o consumo de API local/remota.
- `Resources/` — Imágenes, fuentes, estilos y colores.
- `MauiProgram.cs` — Configuración e inyección de dependencias.
- `App.xaml` / `AppShell.xaml` — Punto de entrada y navegación.

## 🚀 Cómo ejecutar
1. Clona el repositorio:
   git clone https://github.com/elfhotel24/Peliculas-MAUI.git
2. Abre la solución (`.sln`) en **Visual Studio 2022** con la carga de trabajo **.NET Multi-platform App UI (MAUI)** instalada.
3. Restaura los paquetes NuGet.
4. Selecciona la plataforma destino (Windows Machine, Android Emulator, etc.).
5. Compila y ejecuta con F5.

También desde terminal:
   dotnet build
   dotnet run

## ⚠️ Notas
- Los archivos generados por compilación (`bin/`, `obj/`), configuración local de Visual Studio (`.vs/`) y paquetes compilados están excluidos mediante `.gitignore`.

## 👤 Autor
- GitHub: @elfhotel24
