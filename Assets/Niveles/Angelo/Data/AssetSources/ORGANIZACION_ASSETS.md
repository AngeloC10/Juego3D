# Organización de assets — 28 de noviembre de 2026

Todas las rutas de esta guía son relativas a `Assets/Niveles/Angelo/`.

## Recursos disponibles

| Uso | Ubicación actual |
| --- | --- |
| Decoración, modelos fuente y atlas compartido | `Models/Decoracion/Backrooms_Vol2_1k/` |
| Modelo FBX del kit de arquitectura | `Models/Arquitectura/LoafbrrAssets/` |
| Prefabs de puertas, ventanas, suelos, rampas, escaleras y paredes | `Prefabs/Arquitectura/LoafbrrAssets/` |
| Materiales del kit y su Shader Graph | `Materials/Arquitectura/LoafbrrAssets/` |
| Texturas del kit | `Textures/Arquitectura/LoafbrrAssets/` |
| Ajustes de iluminación suministrados | `Lighting/LoafbrrAssets/` |
| Licencia CC0 y enlaces originales del autor | `Data/AssetSources/LoafbrrAssets/BackroomsLikeAssetRe/README.txt` |

Los 250 prefabs conservan las categorías originales: DoorWindow (15), Floor (43), Level (1), Ramps (44), Stairs (15) y Wall (132). El prefab de ejemplo `Level/TstLevel.prefab` sigue siendo un recurso del paquete y no se ha integrado en el nivel.

Backrooms_Vol2_1k contiene versiones BLEND, FBX, GLB y OBJ/MTL de los modelos. No son prefabs de decoración preparados por esta tarea. El atlas `backrooms_1k.png` permanece con esas fuentes: el OBJ referencia el MTL por nombre y el MTL referencia el atlas por ruta relativa. Mantener este conjunto evita alterar también las fuentes que se abran fuera de Unity. Los materiales integrados en los modelos conservan sus asignaciones de texturas.

## Movimientos realizados

Se ejecutaron en el orden de esta tabla mediante `AssetDatabase.MoveAsset`, conservando los `.meta` y los GUID de archivos y carpetas. No se renombraron los archivos fuente.

| Origen | Destino |
| --- | --- |
| `LoafbrrAssets/BackroomsLikeAssetRe/FBX/New Lighting Settings.lighting` | `Lighting/LoafbrrAssets/New Lighting Settings.lighting` |
| `LoafbrrAssets/BackroomsLikeAssetRe/FBX` | `Models/Arquitectura/LoafbrrAssets` |
| `LoafbrrAssets/BackroomsLikeAssetRe/material` | `Materials/Arquitectura/LoafbrrAssets` |
| `LoafbrrAssets/BackroomsLikeAssetRe/prefab` | `Prefabs/Arquitectura/LoafbrrAssets` |
| `LoafbrrAssets/BackroomsLikeAssetRe/Textures` | `Textures/Arquitectura/LoafbrrAssets` |
| `LoafbrrAssets` | `Data/AssetSources/LoafbrrAssets` |
| `Backrooms_Vol2_1k` | `Models/Decoracion/Backrooms_Vol2_1k` |

La carpeta de procedencia conserva los contenedores originales de LoafbrrAssets y sus GUID, además del README. Para volver a la distribución anterior, invertir estos movimientos desde Unity en orden inverso; no copiar archivos sin sus `.meta` ni sobrescribir destinos existentes.

## Validación de esta organización

- 327 archivos fuente de los dos paquetes reubicados; se conservan sus recursos auxiliares y su procedencia.
- 382 GUID originales del módulo comprobados después del movimiento, incluidos los de las carpetas.
- Dependencias directas de los 344 assets originales del módulo comparadas por GUID: cero diferencias.
- 2.333 subassets de modelos comparados por tipo, nombre e identificador local: cero diferencias.
- 243 asignaciones de texturas de materiales comparadas: cero diferencias.
- Los 250 prefabs del kit cargan correctamente en Unity.
- Las dependencias recursivas de ambos paquetes, de la escena NivelAngelo y del prefab PlayerAngelo no apuntan a recursos de Assets externos al módulo.

La verificación compara el estado anterior y posterior: no implica que todos los recursos suministrados estuvieran previamente listos para URP, tuvieran colisiones o fueran adecuados para cada sección. Esas comprobaciones corresponden a su integración en el nivel. No se modificaron escenas ni se guardaron los cambios pendientes de la escena de prueba abierta.
