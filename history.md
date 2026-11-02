# Historial de Desarrollo - WorldCards (Unity)

## [2026-11-01] Configuración del Entorno de Desarrollo y Retorno a Unity Nativo
- **Decisión del Proyecto**:
  - Se abandonó la traducción preliminar en Godot por solicitud directa del usuario para trabajar directamente sobre el código base nativo y completo en Unity.
  - Se utiliza el repositorio y código fuente original en `D:\DEV\MGame\WorldCards\`.
- **Instalación de Herramientas**:
  - Instalado Unity Editor `2022.3.33f1` (versión exacta requerida por `ProjectVersion.txt`) en `D:\DEV\tools\Unity_2022.3.33f1\Editor`.
  - Instalado módulo `Android Support` (AndroidPlayer) para compilación y exportación a Android.
  - Configurado Android SDK (`D:\DEV\tools\android-sdk`) y OpenJDK 17 (`D:\DEV\tools\jdk\jdk-17.0.20.1+1`).
  - Configurado control de versiones Git en `D:\DEV\MGame\WorldCards`.
- **Próximos Pasos**:
  1. Abrir e importar el proyecto en Unity 2022.3.33f1 en modo batch para verificar compilación limpia de scripts C# y resolución de paquetes.
  2. Resolver cualquier advertencia o incompatibilidad de API si existiera.
  3. Probar la escena principal de combate (`BattleScene`) y menú (`TitleScene`) en Unity.
  4. Configurar la exportación a Android (APK) y probarla en el dispositivo conectado por ADB.
  5. Iniciar la integración de la tienda (cartas, personajes, compras con moneda virtual estilo Warzone/Fortnite sin valores hardcodeados) y arquitectura de red.
