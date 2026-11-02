# Historial de Desarrollo - WorldCards (Unity 6 / 2026)

## [2026-11-01] Migración Oficial a Unity 6 (6000.6.7f1 - Generación 2026)
- **Objetivo**: Actualizar todo el código base nativo de Unity a la versión más reciente oficial (Unity 6000 / 2026) con soporte completo para Android, DirectX 12 y gráficos modernos.
- **Entorno e Instalación**:
  - Instalado Unity 6 Editor `6000.6.7f1` (changeset `b22767f04f04`) en `D:\DEV\tools\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe`.
  - Instalado módulo `Android Support` (AndroidPlayer) para Unity 6000 en `D:\DEV\tools\Unity\Hub\Editor\6000.6.7f1\Editor\Data\PlaybackEngines\AndroidPlayer`.
  - Instalado módulo `WebGL Support` para exportaciones web.
  - Licencia personal oficial activada con éxito a través de Unity Hub (`UnityPersonal`).
- **Adaptaciones de Compatibilidad y Correcciones del Código Fuente para Unity 6**:
  1. `ProjectSettings/ProjectVersion.txt`: Actualizado a `6000.6.7f1 (b22767f04f04)`.
  2. `Packages/manifest.json`:
     - Eliminadas dependencias obsoletas incompatibles con Unity 6 (`com.unity.modules.vr`, `com.unity.xr.legacyinputhelpers`, `com.unity.collab-proxy`, `com.unity.ai.navigation`).
     - Todas las dependencias de UGUI, TextMeshPro, Audio, Physics, 2D Tilemap, Animation resueltas limpiamente por Package Manager.
  3. `Assets/Scripts/Assembly-CSharp/NcSpriteFactory.cs`:
     - Corregido error `CS0592`: atributo `[SerializeField]` removido de declaraciones de clases (`NcSpriteNode`) y enums (`MESH_TYPE`) donde no era válido bajo Roslyn C# moderno.
  4. `Assets/Scripts/Assembly-CSharp/PoolManager.cs`:
     - Corregida API obsoleta `Object.GetInstanceID()` a `prefab.GetEntityId()`.
  5. `Assets/NGUI270Revive/Scripts/Editor/`:
     - `NGUISettings.cs`: Reemplazado uso de `InstanceIDToObject(int)` y `GetInstanceID()` por persistencia de paths de assets vía `AssetDatabase.GetAssetPath` y `AssetDatabase.LoadAssetAtPath<Object>`, garantizando compatibilidad permanente sin APIs deprecadas.
     - `UIFontMaker.cs`, `NGUIEditorTools.cs`, `UIAtlasMaker.cs`: Corregidas llamadas redundantes que pasaban `GetInstanceID()` a `AssetDatabase.GetAssetPath`, pasando los objetos directamente (`AssetDatabase.GetAssetPath(Object)`).
- **Compilación de Scripts**:
  - Compilación de todos los scripts (`Assembly-CSharp.dll`, `Assembly-CSharp-firstpass.dll`, plugins) **EXITOSA al 100%** bajo el compilador de Unity 6 (Roslyn C# 8/9).
- **Base de Datos de Assets**:
  - Proceso de re-importación inicial de la librería de assets (modelos 3D, texturas, audios WAV, prefabs) completado exitosamente para la versión 6000.6.7f1.

## [2026-11-01] Configuración del Toolchain Android y Generación del APK
- **Toolchain Android para Unity 6**:
  - OpenJDK 17 vinculado en `AndroidPlayer/OpenJDK` (`D:\DEV\tools\jdk\jdk-17.0.20.1+1`).
  - Android SDK vinculado en `AndroidPlayer/SDK` (`D:\DEV\tools\android-sdk`).
  - Instalado `build-tools;36.0.0` requerido para Unity 6000.
  - Instalado Android NDK r27c (`android-ndk-r27c`) en `AndroidPlayer/NDK`.
- **Script de Automatización de Build**:
  - Implementado `Assets/Editor/BuildScript.cs` para ejecución headless/batchmode de builds de Android.
- **Generación de APK Oficial**:
  - Comando ejecutado con `Unity.exe -batchmode -executeMethod BuildScript.BuildAndroid`.
  - Resultado: **Build Finished, Result: Success** (Exit code 0).
  - Archivo generado: `D:\DEV\MGame\WorldCards\Builds\WorldCards.apk` (Tamaño: 387,738,646 bytes / ~370 MB).
  - Escenas integradas: `StartupScene.unity` y `BattleScene.unity` con todos los recursos originales y lógica completa.

## [2026-11-01] Generación de Ejecutable Nativo para Windows (PC Playtesting)
- **Compilación Standalone Windows 64-bit**:
  - Implementado `BuildScript.BuildWindows` para generar el player nativo de PC con DirectX 12.
  - Resultado: **Build Finished, Result: Success** (Exit code 0).
  - Ejecutable generado en: `D:\DEV\MGame\WorldCards\Builds\Windows\WorldCards.exe`.
  - Prueba de arranque exitosa: El motor arranca en Unity 6000.6.7f1 sin cuelgues ni errores de dependencias.

## [2026-11-01] Compatibilidad Total Android 12 a 16+ (64-bit ARM64) y Corrección de Conexiones HTTP
- **Problema Detectado en Dispositivos Modernos (Android 14-16)**:
  - Los teléfonos con Android 14, 15 y 16 (ej. Pixel 7/8/9, Galaxy S24, etc.) son exclusivamente de 64 bits y rechazan ejecutables que solo tengan librerías `armeabi-v7a` (32 bits), mostrando el mensaje de "No es compatible con tu teléfono".
  - Unity bloqueaba por defecto conexiones HTTP planas (`insecureHttpOption: 0`), causando la excepción `InvalidOperationException: Insecure connection not allowed` en la pantalla de autenticación.
- **Solución Implementada**:
  1. **Migración del Backend Android a IL2CPP**:
     - `scriptingBackend: Android: 1` (IL2CPP) con NDK r27c.
     - `AndroidTargetArchitectures`: Habilitado **`arm64-v8a`** (64 bits) y `armeabi-v7a`.
  2. **Compatibilidad de Versiones de Android (12 a 16+)**:
     - `minSdkVersion: 31` (Android 12).
     - `targetSdkVersion: 36` (Android 16 / Baklava).
     - `compileSdkVersion: 36` (Android 16 SDK platform instalado vía sdkmanager).
  3. **Permiso de Conexiones Inseguras / HTTP**:
     - `PlayerSettings.insecureHttpOption = InsecureHttpOption.AlwaysAllowed` (valor `2`).
     - `AuthScreenController.cs`: Protegidas todas las llamadas `WWW` en bloques `try/catch` para que si el servidor no responde o no hay internet, el juego ofrezca continuar en modo offline/invitado sin lanzar excepciones rojas en consola.
     - `SQSettings.cs`: Reemplazadas llamadas `[DllImport("__Internal")]` incompatibles con el linker de Android por definiciones multiplataforma.
- **Verificación**:
  - `aapt dump badging` verificado:
    - `compileSdkVersion: '36'`, `targetSdkVersion: '36'`, `sdkVersion: '31'`
    - `native-code: 'arm64-v8a' 'armeabi-v7a'`
  - APK generado: `D:\DEV\MGame\WorldCards\Builds\WorldCards.apk` (387.1 MB).
  - Windows Player actualizado: `D:\DEV\MGame\WorldCards\Builds\Windows\WorldCards.exe`.
