# WorldCards (Card Wars - Modern Unity 6 Port)

Proyecto remasterizado y modernizado de **Card Wars** desarrollado sobre el motor **Unity 6 (6000.6.7f1)**, optimizado para plataformas **Android (con soporte para Android 16+)** y **Windows Standalone**.

---

## 🚀 Resumen de Mejoras y Actualizaciones

### 1. Compatibilidad Moderna de Android (Android 16+)
- **Soporte 64-bit (ARM64)**: Migración completa de Mono a **IL2CPP**, compilando arquitecturas nativas de 32 y 64 bits (`ARMv7` y `ARM64`).
- **Target SDK 36**: Actualizado a **Android API Level 36 (Android 16)** manteniendo soporte mínimo desde Android 12 (API 31).
- **Conexiones HTTP Inseguras**: Configurado `InsecureHttpOption.AlwaysAllowed` para garantizar conectividad con servidores HTTP y endpoints heredados sin bloqueos del sistema operativo.

### 2. Auto-Rotación Horizontal Dinámica (Landscape)
- **Rotación entre ambas orientaciones horizontales**: Se actualizaron las directivas en `SLOTGame.cs` (`SetupScreen`) y `ProjectSettings.asset` para permitir el giro fluido entre:
  - `ScreenOrientation.LandscapeLeft`
  - `ScreenOrientation.LandscapeRight`
- **Bloqueo Vertical**: Las orientaciones `Portrait` y `PortraitUpsideDown` se mantienen desactivadas para proteger la interfaz de usuario y evitar deformaciones en pantalla.

### 3. Icono Oficial de la Aplicación en Android
- **Reemplazo del Icono por Defecto**: Se sustituyó el logo de Unity por el icono oficial del juego (`Assets/Texture2D/app_icon.png`).
- **Soporte Completo de Mipmaps**: Configurado tanto para iconos adaptativos (`anydpi-v26`) como redondeados y legacy (`mipmap-*`).

### 4. Automatización de Compilación (Build Pipelines)
- Implementación de herramientas de compilación por lotes en `Assets/Editor/BuildScript.cs`:
  - **`BuildScript.BuildAndroid`**: Compila y exporta de forma desatendida el APK firmado para desarrollo en `Builds/WorldCards.apk`.
  - **`BuildScript.BuildWindowsV2`**: Compila y genera el ejecutable independiente de 64-bit para Windows en `Builds/Windows_v2/WorldCards.exe`.

### 5. Actualización y Compatibilidad con Unity 6
- Resolución de advertencias y APIs deprecadas de versiones anteriores de Unity.
- Configuración de dependencias embebidas de SDK, NDK (r27c) y OpenJDK en el pipeline de Unity Hub.

### 6. Preservación del Arte Original
- Mantenimiento y protección al 100% de todos los recursos gráficos originales (texturas 2D, cartas, atlas y modelos 3D) para asegurar máxima estabilidad, nostalgia y coherencia estética.

---

## 🛠️ Instrucciones de Compilación

### Compilación para Android (APK)
Ejecutar desde terminal con Unity en modo batch:
```powershell
Unity.exe -batchmode -quit -projectPath "<Ruta_Del_Proyecto>" -executeMethod BuildScript.BuildAndroid -logfile unity_android_build.log
```
El archivo de salida se generará en: `Builds/WorldCards.apk`.

### Compilación para Windows (x64)
Ejecutar desde terminal con Unity en modo batch:
```powershell
Unity.exe -batchmode -quit -projectPath "<Ruta_Del_Proyecto>" -executeMethod BuildScript.BuildWindowsV2 -logfile unity_windows_build.log
```
El ejecutable se generará en: `Builds/Windows_v2/WorldCards.exe`.

---

## 📂 Estructura Principal
```
├── Assets/
│   ├── Editor/BuildScript.cs        # Pipeline automatizado de compilación
│   ├── Scripts/                     # Lógica de juego C# modernizada
│   ├── Texture2D/                   # Recursos visuales y atlas originales
│   └── Scene/                       # Escenas de inicio y batalla
├── ProjectSettings/                 # Configuraciones del reproductor y plataforma
└── README.md                        # Documentación del proyecto
```
