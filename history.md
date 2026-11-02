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
  - Proceso de re-importación inicial de la librería de assets (modelos 3D, texturas, audios WAV, prefabs) en ejecución para la versión 6000.6.7f1.
