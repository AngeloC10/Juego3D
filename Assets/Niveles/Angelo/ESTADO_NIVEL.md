# Estado y contexto — Nivel de Angelo

Última actualización: 2026-12-03 - America/Lima.

Última tarea: conectar las tres máquinas de S05 con la instalación de piezas y la apertura del portón.

## Objetivo del nivel

Desarrollar un nivel propio, jugable y con acabado profesional dentro de un juego creado por cuatro integrantes, con libertad para modificar movimiento, cámara, brazos y efectos sin editar los recursos de los demás. El objetivo final incluye coherencia visual, jugabilidad completa dentro del alcance definido, audio adecuado, estabilidad y rendimiento comprobado cuando corresponda; no una simple demostración técnica.

Carpeta de trabajo: `Assets/Niveles/Angelo/`.

El nivel se construye por secciones a partir del plano S01–S10. Están guardadas S01–S10. El retorno oeste enlaza el ala superior con servicio a través del refugio. El laberinto E1–E3 comunica el pasillo principal y el puesto del módulo con el vestíbulo y filtración. Desde el cruce se puede seguir el pasillo principal, bajar al laberinto A–D o entrar por el norte a servicio y Ocupante. El laberinto inferior permite regresar por el ramal B o llegar por el pasillo plegado a mantenimiento. Desde el extremo este del pasillo principal se alcanza la salida por el perímetro y la sala mecánica. La guía `ARQUITECTURA_MAESTRA.md` contiene la escala, las cotas y las uniones. `ESTADO_ARQUITECTURA.md` registra las pruebas y los encuentros pendientes.

## Método de trabajo acordado

- El usuario coloca sus recursos en las carpetas del módulo y después da instrucciones al agente sobre el resultado que busca.
- El agente inspecciona los assets disponibles, selecciona los adecuados e implementa la petición directamente con ellos, manteniendo una composición y un comportamiento cuidados.
- No sustituir recursos disponibles por placeholders genéricos ni introducir assets externos, descargas o generación de recursos por iniciativa propia. Identificar los faltantes concretos y esperar la indicación del usuario cuando sean necesarios.
- Conservar las fuentes, sus `.meta` y su procedencia. Crear derivados locales cuando se requieran ajustes que puedan alterar el recurso original.
- Aplicar los criterios de aceptación de `AGENTS.md`: jugabilidad, composición, iluminación, movimiento, interacción, audio, código, rendimiento, aislamiento y presentación, según la tarea.
- Un blockout puede servir como paso de trabajo o entrega expresamente solicitada; no debe presentarse como el acabado final de un nivel profesional.
- Registrar aquí los recursos principales que se utilicen y su función a medida que se desarrollen las tareas. S01 combina el kit de arquitectura con los equipos de vigilancia colocados en la escena.

## Entorno comprobado

| Elemento | Valor |
| --- | --- |
| Proyecto | `C:/juego_fork/Juego3D` |
| Unity | `6000.5.4f1` |
| Renderizado | URP `17.5.0` |
| Entrada | Input System `1.19.0` |
| Navegación disponible | AI Navigation `2.0.13` |
| Namespace propio | `Juego.Niveles.Angelo` |
| Ensamblado | `Scripts/Juego.Niveles.Angelo.asmdef` |
| Referencia explícita del ensamblado | `Unity.InputSystem` |
| Auto Referenced | Desactivado |

## Estado actual

El jugador aparece en (−50,26, 1,025, −17,17), frente a la puerta blanca cerrada de S01. La escena abierta ya tenía aplicada una escala (1,60, 1,40, 1,70) en `Arquitectura_Angelo` y la maquinaria estaba colocada. El guardado de la progresión conserva esa disposición. Las cotas arquitectónicas de referencia corresponden a los prefabs y al replanteo antes de la escala de la raíz.

Tras vigilancia, las dos gradas llevan al cruce de S02. El ramal B conecta con el laberinto inferior y el acceso a mantenimiento de S04. En el extremo oriental del pasillo principal, el perímetro conduce por la escalera a la sala mecánica de S05. La escena conserva el contexto local, la luz direccional desactivada y los focos interiores de cada sección.

En S02, el tramo piloto oriental de X = +63,00 a +73,00 m tiene techo libre de 9,60 m. Sus 7,00 m centrales ofrecen 7,60 m de ancho libre. Dos chaflanes conectan el tramo con el pasillo original. El piloto está guardado en el prefab vinculado de S02.

En S06, servicio, Ocupante, el recinto lateral y el puesto arquitectónico del módulo comparten suelo a 0,00 m. Las puertas `Servicio_Ocupante` y `Ocupante_Modulo` quedan cerradas al iniciar y comparten el bloqueo de servicio. El módulo se recoge en el recinto lateral, delante del supercomputador que el usuario colocó allí.

En S07, E1 queda a +0,60 m, E2 a −1,20 m y E3 a +1,20 m. Cada sala tiene 4,80 m libres. Seis escaleras conectan las galerías con las salas. El enlace con S08 se recorre a −1,20 m y mide 1,40 × 3,60 m.

En S08, el vestíbulo y filtración comparten suelo a −1,20 m y techo a +3,60 m. Dos puertas abiertas enlazan los recintos con E2. Una mampara separa la zona sur, accesible por el lado oeste. El corte norte hacia S09 ofrece 3,80 × 3,60 m.

En S09, la recta de huida conserva el suelo a −1,20 m. Seis gradas recuperan la cota 0,00 m antes de las salas superiores, que tienen 4,80 m de altura libre. El recodo occidental comunica con el refugio de S10.

En S10, el refugio tiene 4,80 m de altura libre y el paso entre paredes mide 1,65 × 3,60 m. El corredor oeste mantiene el suelo a 0,00 m y llega a la puerta B existente, de 1,40 × 2,85 m entre jambas y dintel. Con la hoja abierta quedan 1,273 m libres en línea recta.

Las diez raíces de sección, desde `S01_AccesoVigilancia` hasta `S10_PasoEstrechoConexionOeste`, son hijas de `Arquitectura_Angelo`. El replanteo de los diez sectores está en `Arquitectura_Angelo/Replanteo`.

### Progresión básica

1. Mirar un punto de interacción y pulsar **E** para abrir la puerta blanca, consultar equipos o recoger piezas. La terminal de S01 muestra cuatro cámaras en vivo con una sola cámara activa. Cambiar vista con **E** o las flechas y salir con **Q** o **Esc**.
2. Consultar las piezas pendientes con **E** en el panel de control de S05. El portón permanece cerrado mientras falte alguna pieza.
3. Recoger la manguera en S04 y el cartucho en S08 en cualquier orden. En S08, accionar el paro para abrir la cubierta antes de retirar el cartucho.
4. Abrir el acceso de servicio con las primeras dos piezas y recoger el módulo en el recinto lateral de S06. En la sala mecánica de S05, instalar con **E** la manguera en el generador, el filtro en la caja eléctrica y el módulo en el panel de control. Cada pieza aparece montada en su máquina y se pueden instalar en cualquier orden.
5. Volver al panel de control y pulsar **E** para abrir el portón. Cruzarlo y accionar el cierre interior. Avanzar hasta la señal de salida para completar el capítulo. **R** reinicia desde la pantalla de fin.

Los componentes `ProgresionAngelo`, `PuntoProgresionAngelo` y `PuertaProgresionAngelo` controlan los estados y las interacciones bajo la raíz `Progresion_Angelo`. Los eventos serializados para recoger el filtro, recoger el módulo, abrir la salida y completar el nivel permiten conectar los encuentros posteriores.

| Recurso | Ruta relativa a la carpeta de Angelo | Estado |
| --- | --- | --- |
| Escena | `Scenes/NivelAngelo.unity` | Progresión básica guardada sobre S01–S10 |
| Progresión | `Scripts/ProgresionAngelo.cs`, `Scripts/PuntoProgresionAngelo.cs` y `Scripts/PuertaProgresionAngelo.cs` | Inventario, conexiones, HUD, circuito de vigilancia y puertas animadas |
| Maquinaria | `Models/Decoracion/Maquinas` | S05 usa `simple_control_panel.glb` para el módulo y la apertura, `industrial_electrical_box-11mb.glb` para el filtro y `simple_generatorfixed.glb` para la manguera |
| Piezas | `Models/Recolectables` | `hose.glb`, `pb178_wix_air_filter_low.glb` y `mpu-9250_9-dof_imu_sensor_module.glb` reutilizados en las salas y en sus conexiones instaladas |
| Jugador | `Prefabs/PlayerAngelo.prefab` | Prefab regular independiente, no variante del jugador original |
| Movimiento | `Scripts/PlayerMovementAngelo.cs` | Copia local adaptada para eliminar referencias al sistema de interacción original |
| Cámara | `Scripts/CamaraAngelo.cs` | Copia local sin componente de videograbadora |
| Brazos | `Scripts/BrazosPrimeraPersonaAngelo.cs` | Copia local con animador y referencias propios |
| Contención del HUD externo | `Scripts/ContextoNivelAngelo.cs` | Oculta el HUD automático de tienda durante el nivel y restaura su estado al salir |
| Modelo de brazos | `Models/arms_rig.fbx` | Copia propia |
| Controlador Animator | `Animations/Controllers/BrazosAngelo.controller` | Copia propia; sus clips están dentro del FBX local |
| Materiales y textura | `Materials/arms_01.mat`, `Materials/azul.mat`, `Materials/negro.mat`, `Textures/arms_01.png` | Copias propias con referencias reasignadas |
| Audio de cansancio | `Audio/SFX/clipLatido.mp3` | Copia propia asignada explícitamente |
| Procedencia de los brazos | `Models/ORIGEN.md` | Conservada |
| Decoración | `Models/Decoracion/Backrooms_Vol2_1k` | Fuentes BLEND, FBX, GLB y OBJ/MTL juntas con su atlas para conservar rutas relativas |
| Modelos de arquitectura | `Models/Arquitectura/LoafbrrAssets` | FBX del kit modular |
| Prefabs de arquitectura | `Prefabs/Arquitectura/LoafbrrAssets` | 250 prefabs; se conservan DoorWindow, Floor, Level, Ramps, Stairs y Wall |
| Materiales y shader | `Materials/Arquitectura/LoafbrrAssets` | 13 materiales y el Shader Graph originales |
| Texturas de arquitectura | `Textures/Arquitectura/LoafbrrAssets` | 54 texturas; subcarpetas originales conservadas |
| Iluminación del paquete | `Lighting/LoafbrrAssets/New Lighting Settings.lighting` | Reubicada; sin aplicar ajustes al nivel |
| Licencia y procedencia del kit | `Data/AssetSources/LoafbrrAssets/BackroomsLikeAssetRe/README.txt` | Texto CC0 original conservado |
| Mapa de organización | `Data/AssetSources/ORGANIZACION_ASSETS.md` | Rutas de origen y destino, criterios y comprobaciones |
| Base de construcción | `ARQUITECTURA_MAESTRA.md` | Origen, escala de 10 px/m, límites y 14 uniones |
| Seguimiento de obra | `ESTADO_ARQUITECTURA.md` | Diez secciones construidas y sus uniones comprobadas |
| Paso estrecho y conexión oeste | `Prefabs/Arquitectura/S10_PasoEstrechoConexionOeste.prefab` y `Models/Arquitectura/S10_Remates.asset` | Refugio, corredor y retorno a servicio. Dos uniones medidas y transitadas |
| Pasillo y ala superior | `Prefabs/Arquitectura/S09_PasilloAlaSuperior.prefab` y `Models/Arquitectura/S09_Remates.asset` | Pasillo bajo, seis gradas, salas con tabiques y dos uniones medidas |
| Vestíbulo y filtración | `Prefabs/Arquitectura/S08_VestibuloFiltracion.prefab` y `Models/Arquitectura/S08_Remates.asset` | Dos salas, dos puertas, mampara con paso lateral y dos uniones medidas |
| Laberinto E1–E3 | `Prefabs/Arquitectura/S07_LaberintoE1_E3.prefab` y `Models/Arquitectura/S07_Remates.asset` | Tres salas, tres puertas abiertas, seis escaleras y cinco uniones registradas |
| Servicio y salas centrales | `Prefabs/Arquitectura/S06_ServicioSalasCentrales.prefab` y `Models/Arquitectura/S06_Remates.asset` | Vano hacia S02, cuatro recintos, cinco puertas abiertas con colisión y 19 focos |
| Perímetro y sala mecánica | `Prefabs/Arquitectura/S05_PerimetroSalaMecanica.prefab` y `Models/Arquitectura/S05_Remates.asset` | Enlace confirmado con S02, escalera, acceso independiente, portón de dos hojas y salida |
| Acceso y mantenimiento | `Prefabs/Arquitectura/S04_AccesoMantenimiento.prefab` y `Models/Arquitectura/S04_Remates.asset` | Unión confirmada con S03, una escalera, rellano, puerta abierta, sala terminal y nueve focos |
| Laberinto inferior | `Prefabs/Arquitectura/S03_LaberintoInferior.prefab` y `Models/Arquitectura/S03_Remates.asset` | Cuatro salas, dos fondos ciegos, cinco puertas abiertas, seis tramos de gradas y 37 focos |
| Cruce y pasillo principal | `Prefabs/Arquitectura/S02_CrucePasilloPrincipal.prefab` y `Models/Arquitectura/S02_Remates.asset` | Instancia vinculada, geometría con colisión, cuatro acabados de S01 y quince focos, con dos elevados en el piloto |
| Remates del tramo piloto | `Models/Arquitectura/S02_TramoPiloto_Remates.asset` | 17 mallas derivadas de muros, suelo, techo y frentes |
| Remates de S01 | `Models/Arquitectura/S01_Remates.asset` | Recortes de suelo y techo, ingletes, marco y cantos con colisión |
| Acabados de S01 | `Materials/Arquitectura/S01_*.mat` | Cinco materiales URP locales para papel, moqueta, cielo, rodapiés y hoja blanca |

La escena guarda `PlayerAngelo`, `Directional Light`, `Contexto Nivel Angelo`, `Arquitectura_Angelo`, la maquinaria colocada y `Progresion_Angelo`. Las cámaras del jugador y sus brazos conservan su jerarquía original. Los brazos se separan de su padre durante la ejecución para evitar deformaciones por escala.

La cámara principal y la cámara de brazos conservan FOV 60. La cámara de brazos utiliza el layer existente 9 y se integra como Overlay en el stack de la cámara principal. No se creó ni modificó ningún layer del proyecto. El postprocesado de ambas cámaras está desactivado.

Los valores configurados en el prefab son: velocidad de caminata 4, velocidad de sprint 5.2 y fuerza de salto 0.7. Conservarlos como referencia inicial, no como requisito inmutable.

La escena no se añadió a la lista de escenas de compilación ni al flujo de progresión del juego.

## Organización de carpetas

| Carpeta | Uso |
| --- | --- |
| `Scenes` | Escenas propias |
| `Scripts` | Código y ensamblado propios |
| `Prefabs` | Objetos reutilizables propios |
| `Models` | Modelos 3D y su procedencia |
| `Materials` y `Textures` | Recursos visuales propios |
| `Animations/Clips` y `Animations/Controllers` | Clips independientes futuros y controladores |
| `Audio/Ambience`, `Audio/Music` y `Audio/SFX` | Ambiente, música y efectos |
| `UI` | Recursos de interfaz |
| `Data` | Datos y configuraciones locales |
| `Lighting` | Perfiles y datos de iluminación locales |
| `Navigation` | Datos de navegación locales |
| `Editor` | Herramientas locales del Editor |

## Decisiones y límites

- Modificar únicamente la carpeta de Angelo. Consultar `AGENTS.md` antes de trabajar.
- El jugador se duplicó junto con su código, modelo, materiales, textura, controlador y audio para permitir modificaciones independientes.
- Mantener la vista sin efecto VHS, REC ni interfaz de videograbadora salvo nueva petición del usuario.
- No incluir sistemas de clientes, caja registradora, reposición, inventario de Harold ni lógica de otros niveles.
- `HUDTienda.AutoInicializar` pertenece al código existente y se ejecuta globalmente al iniciar Play Mode. Su HUD persistente puede aparecer aunque la escena no tenga referencias serializadas a la tienda. La contención local evita mostrarlo sin editar ese código.
- Los paquetes, los ajustes de proyecto y los errores de compilación siguen afectando al proyecto común. La separación de recursos no equivale a aislamiento completo del motor.

## Verificaciones y evidencia

### Máquinas y portón de S05

- Se guardaron las tres conexiones en `Scenes/NivelAngelo.unity` mediante MCP Unity. Cada modelo tiene un collider de malla y activa su pieza instalada. Se retiraron los puntos y rótulos de la consola anterior. `Scripts/ProgresionAngelo.cs` administra la interacción del panel y mantiene el portón cerrado hasta que las tres piezas estén instaladas.
- En Play Mode, con el inventario preparado y pulsaciones sintéticas de **E**, se comprobó el bloqueo inicial, la instalación del módulo como primera pieza, el bloqueo con piezas pendientes, la aparición de las tres piezas y la apertura completa tras una pulsación adicional en el panel. Se revisaron las tres vistas renderizadas y se ajustó la posición del filtro entre las palancas. La prueba se centró en S05.

### Progresión básica

- En Play Mode se ejecutaron las interacciones con teclado sintético y posicionamiento de prueba entre salas. Se verificaron la puerta blanca, las cuatro vistas en vivo, el diagnóstico, el bloqueo de servicio, la cubierta del filtro, la recogida en ambos órdenes y el módulo como tercera pieza.
- Se comprobaron las conexiones individuales, el rechazo del compresor con la reparación incompleta, la apertura, el cruce con **W**, el cierre interior y la pantalla de capítulo completado. **R** recargó la escena y dejó vacíos los estados de recogida e instalación.
- Se revisaron las cuatro cámaras y los rótulos en vistas renderizadas. Un recorrido físico complementario con el CharacterController transitó diez tramos entre los hitos, con 1.304,1 m acumulados en la ruta calculada. Se usó una malla de navegación temporal para calcular el trazado. La prueba se realizó por tramos y no mide la duración de una partida humana.

### Construcción y pruebas del tramo piloto de S02

Se duplicaron el ancho y la altura del piloto, se prolongaron los frentes y se ajustaron sus dos focos. Se midieron 18 anchos y se hicieron 334 comprobaciones de suelo, techo y frentes. Se revisaron tres vistas a la altura de ojos del jugador. En Play Mode, PlayerAngelo recorrió 32,91 m de ida y vuelta con teclado sintético, alcanzó 6/6 hitos y cruzó ambos extremos dos veces. Mantuvo el apoyo en las 914 muestras de movimiento, incluidas las dos franjas laterales ampliadas.

### Construcción y pruebas de S10

Se comparó la cenital con el plano y se revisaron nueve vistas finales de la cámara de PlayerAngelo. En Play Mode, el jugador recorrió 193,86 m y alcanzó 71/71 hitos de S09 a servicio y de regreso por la puerta B, sin saltos. Se comprobaron las dos juntas, 4.327 muestras interiores de suelo y techo, las colisiones y el giro de B. Después de corregir dos cantos de techo se repitió el recorrido. La previsualización de la escena guardada confirmó una instancia vinculada con 48 mallas y sus colliders. Al comenzar, la escena ya difería de Git y había materiales de Testigo sin seguimiento. La comparación con la escena de disco previa a S10 conservó esos objetos y el jugador. Los resultados detallados se encuentran en `ESTADO_ARQUITECTURA.md`.

### Construcción y pruebas de S09

Se guardó el corredor de huida y el ala superior hasta el límite del refugio. En Play Mode, PlayerAngelo recorrió 303,06 m y alcanzó 83/83 hitos desde filtración al extremo oeste y de vuelta, con ascenso y descenso sin saltos. La cenital y doce vistas de la cámara del jugador permitieron revisar los giros, los vanos y las gradas. Se comprobaron los apoyos y techos en 8.506 puntos, las colisiones de los muros, las juntas y el cierre hacia S05. La escena guardada conserva las 120 referencias de módulo con malla y colisión, y los recursos visuales locales. Las medidas de ambas uniones y el perfil de las gradas figuran en la guía maestra.

### Construcción y pruebas de S08

Se verificó que NivelAngelo era la única escena abierta y estaba guardada. Se cotejó la cenital con el plano y se revisaron doce vistas finales con la cámara de PlayerAngelo. Se midieron 6.226 puntos interiores, 171 puntos de juntas, las dos puertas y el paso lateral de la mampara. Tras ajustar las bisagras y el frente de techo, el jugador repitió en Play Mode 69/69 hitos y 245,78 m de ida y vuelta sin saltar. La escena guarda el prefab vinculado y las dependencias de Assets permanecen en Angelo. Las medidas, el barrido de giro y la posición del corte de S09 figuran en los documentos de arquitectura.

### Construcción y pruebas de S07

Se confirmó la ruta de NivelAngelo, única escena abierta y guardada al empezar. Se comparó la planta de S07 con el plano y se revisaron 24 vistas desde la cámara del jugador. Se verificaron 3.975 muestras de suelo y techo, 153 de juntas, ambas caras de los 167 paños y el giro de las tres puertas. En Play Mode, PlayerAngelo alcanzó 193/193 hitos de ida y vuelta y recorrió 715,84 m sin saltar con entrada de teclado sintética. Tras el ajuste de las UV se repitieron las vistas y el recorrido. La escena guardada conserva el prefab vinculado, sus 249 mallas con collider y las referencias de Assets dentro del módulo. La guía maestra recoge las medidas, el rellano provisional del recodo oriental y el corte para S08.

### Construcción y pruebas de S06

Se confirmó que NivelAngelo era la única escena abierta y estaba guardada antes de trabajar. La revisión incluyó la planta, ocho vistas con la cámara del jugador, 4.881 muestras de suelo y techo, 92 en la junta con S02 y ambas caras de los 52 paños. Se comprobó el barrido de las cinco puertas entre 0° y 92° y se corrigió el acabado de los marcos. En Play Mode, PlayerAngelo alcanzó 61/61 hitos y recorrió 238,10 m de ida y vuelta con teclado sintético. Se verificaron los extremos de los dos cortes futuros y la persistencia del prefab vinculado con sus 75 mallas y colliders. Las condiciones y medidas de las pruebas figuran en los documentos de arquitectura.

### Construcción y pruebas de S05

Se comparó la cenital con el plano y se inspeccionaron las puertas y ambos extremos de la escalera, incluidas vistas con la cámara y los brazos de PlayerAngelo en Play Mode. Se verificaron 8.692 muestras interiores de suelo y techo, 104 en la junta con S02, 91 paños y los barridos de la puerta y las dos hojas del portón. PlayerAngelo alcanzó los 65 hitos de ida y vuelta y recorrió 250,34 m con W sintética, sin saltar. La escena guardada conserva el prefab vinculado y las dependencias de Assets dentro de Angelo. La consulta de mallas efectuada durante la transición de Play Mode se repitió en edición, con resultado correcto. Las medidas y las condiciones de prueba figuran en los dos documentos de arquitectura.

### Construcción y pruebas de S04

La vista cenital confirmó el pasillo plegado y la sala terminal en el extremo inferior derecho. Se revisaron el recodo, los dos extremos de la escalera, el umbral y el interior desde la altura de ojos del jugador. Se midieron 4.598 puntos de suelo y techo y 84 puntos adicionales en la junta S03–S04. Se comprobó el giro de la hoja y el pomo en 93 posiciones. PlayerAngelo recorrió 116,03 m con W sintética en Play Mode, alcanzó los 40 hitos y regresó a S03 sin saltar. Se reabrió la escena guardada y se confirmaron una instancia vinculada, 68 mallas con sus colliders y dependencias de Assets íntegramente locales.

### Construcción y pruebas de S03

La revisión cenital y las vistas con la cámara del jugador cubrieron el trazado, los vanos y ambos extremos de las gradas. Se verificaron 5.607 muestras de suelo y techo, las dos caras de 197 paños y 88 puntos de las juntas con S02. En Play Mode, una copia del movimiento y del CharacterController de PlayerAngelo completó 185/185 hitos con teclado sintético y recorrió 454,66 m sin saltar. Se comprobó la persistencia del prefab vinculado, sus 261 mallas con colisión y la procedencia local de sus dependencias de Assets. Las medidas de puertas, gradas y cotas provisionales están en los dos documentos de arquitectura.

### Integración y pruebas de S02

Se verificaron en Unity los ocho vanos, las tres salidas a S07, la junta con S01 y 3.732 puntos de suelo y techo. Se inspeccionaron la planta y cuatro vistas interiores. En Play Mode se probaron la ida y la vuelta con una copia del movimiento del jugador y entrada W sintética. Completó 42/42 puntos y 227,72 m. La escena guardada contiene una sola instancia vinculada del prefab de S02. Los resultados y las medidas de cada unión figuran en los documentos de arquitectura.

### Actualización del prompt

Se contrastó el prompt con AGENTS.md y ARQUITECTURA_MAESTRA.md. Se incorporaron las medidas vigentes de S01 y su prioridad frente a las cotas anteriores del plano. En esta tarea documental no se realizaron pruebas en Unity. Git mostraba además cambios preexistentes en Packages/manifest.json y Packages/packages-lock.json.

### Revisión de alturas y vanos de S01

- En Unity se midieron los tres accesos, las seis huellas de cada tramo y las cotas de suelo y techo. Se revisaron cuatro vistas representativas con el campo de visión del jugador y se corrigió el papel pintado sobre el marco.
- La sección ampliada superó 2.990 muestras de suelo y techo, y 1.258 pruebas de impacto sobre los paños altos. La copia física temporal en Play Mode recorrió 118,26 m, con 50/50 puntos de ida y vuelta y llegada apoyada en el suelo.
- Se verificaron 113 mallas con su collider en la escena reabierta. El punto de aparición, el eje del cruce y la escala horizontal quedaron confirmados. Detalles y condiciones de prueba en `ESTADO_ARQUITECTURA.md`.

### Comprobaciones históricas de la construcción inicial de S01

- Se contrastaron el plano de 1817 × 866 px, la escena, las dimensiones y los pivotes reales del kit con el controlador de 1 m de diámetro y 2 m de altura.
- Se revisaron la planta y las vistas interiores en Unity. Se corrigieron ingletes con pivote lateral y se ajustaron los materiales URP y la iluminación interior. Se midieron 1,358 × 2,250 m en el marco de entrada y 2,40 m de altura libre sobre el rellano.
- Las 2.956 muestras de suelo y techo y las pruebas de colisión en paños y encuentros resultaron satisfactorias. En Play Mode, el movimiento del jugador completó 30/30 hitos y 76,13 m entre entrada, vigilancia, ambas gradas y el umbral de S02. Terminó apoyado en el suelo.
- Se reabrió una copia de previsualización de la escena guardada para inspeccionar las referencias. La escena y el prefab de jugador mantienen sus dependencias serializadas de Assets dentro del módulo. La consola de Play Mode devolvió cero errores tras el recorrido.
- `MatTest` estaba abierta con cambios al comenzar. Se solicitó apertura aditiva de `NivelAngelo` y guardado exclusivamente de esta última. Antes de Play Mode, el editor solo enumeraba `NivelAngelo`; no se pudo verificar el estado final en memoria de `MatTest`. Las pruebas detalladas están en `ESTADO_ARQUITECTURA.md`.

### Comprobaciones históricas de la organización de assets

- Se leyeron las instrucciones y el estado vigentes, y se revisó el estado de Git antes de editar.
- Se confirmó la instancia Unity 6000.5.4f1 y el proyecto `C:/juego_fork/Juego3D`. Los siete movimientos se ejecutaron con `AssetDatabase.MoveAsset` mediante MCP Unity, sin sobrescribir destinos.
- La comparación con el inventario anterior al movimiento conservó los 382 GUID originales de archivos y carpetas del módulo. Las dependencias directas de los 344 assets originales coincidieron por GUID; cero diferencias detectadas.
- Se conservaron los tipos, nombres e identificadores locales de 2.333 subassets de modelos y las 243 asignaciones de texturas revisadas en materiales independientes y materiales integrados en los modelos.
- Los 250 prefabs reubicados cargaron correctamente en Unity. Las dependencias recursivas de los dos paquetes, de `NivelAngelo.unity` y de `PlayerAngelo.prefab` no apuntan a recursos de `Assets` externos al módulo.
- La escena de prueba abierta `MatTest` ya tenía cambios pendientes y su ruta no correspondía a un archivo presente en el inventario de disco. Se conservaron su ruta, su indicador de cambios y sus tres objetos raíz; no se guardó, cerró ni descartó.
- La consulta de consola antes y después mostró el mismo error preexistente del Package Manager: consulta de paquetes cancelada. No aparecieron errores nuevos durante los movimientos y la validación.
- No se cambió código ni jugabilidad; no se ejecutaron pruebas en Play Mode ni una revisión visual de compatibilidad artística o URP. Las comprobaciones de esta tarea verifican conservación de referencias, no corrigen posibles defectos anteriores de los paquetes.

### Comprobaciones históricas del estándar profesional

- Se actualizaron `AGENTS.md` y este estado para incorporar el método de trabajo y los criterios de acabado profesional, sin cambios funcionales. Ambos documentos se comprobaron como UTF-8 válido en esa tarea.

### Comprobaciones históricas de la documentación inicial

- Se inspeccionó `NivelAngelo` fuera de Play Mode y sin cambios pendientes, con jugador, luz direccional y contexto local como objetos raíz.
- La consulta recursiva de dependencias serializadas mediante MCP Unity encontró **0 recursos de Assets fuera de la carpeta de Angelo**. No implica ausencia de efectos globales iniciados por código ni sustituye una revisión posterior a nuevos cambios.
- La consola consultada en esa tarea no contenía entradas de error.

### Comprobaciones históricas de la creación del jugador

- Compilación correcta y ausencia de scripts faltantes en la escena inspeccionada.
- Pruebas de componentes en Play Mode con entrada sintética: caminar, sprint con consumo de estamina, salto y mirada con ratón. Se verificaron velocidades aproximadas de 4 y 5.2, desplazamiento vertical positivo al saltar y giro horizontal de 15 grados.
- Animador de brazos inicializado e inspección visual de los brazos sin efecto VHS.
- Ocultación del HUD automático en el nivel y restauración al destruir el contexto local durante la prueba.
- Las pruebas usaron un suelo temporal que no quedó guardado. No equivalen a una prueba manual completa de un nivel terminado.

## Pendientes y limitaciones

1. Probar una partida manual completa para afinar la orientación entre salas y medir su duración. La verificación de la progresión básica cubre sus hitos físicos y funcionales.
2. El recodo oriental de S07 mantiene una cota provisional de +0,20 m en el pictograma sin rótulo. En S03 siguen por confirmar la cota de D (+0,60 m en la sala frente a +1,20 m en el pictograma) y el desnivel del fondo ciego noreste.
3. Integrar los encuentros, sus puntos de control y la huida. Quedan pendientes el audio específico de maquinaria y el rastro de orientación.
4. Integrar la transición al siguiente capítulo y verificar una compilación del juego cuando el equipo incorpore `NivelAngelo` al flujo compartido.

El siguiente paso es enlazar el encuentro del Ocupante y la huida con los estados de servicio y recogida de piezas.

## Historial reciente

| Fecha local | Tarea | Resultado |
| --- | --- | --- |
| 2026-11-29 | Construir y verificar S06 | Cuatro recintos guardados, cinco marcos medidos y enlace con S02 comprobado. PlayerAngelo recorrió las salas y ambos cortes futuros y regresó al cruce |
| 2026-11-30 | Construir y verificar S07 | Tres salas, seis escaleras y tres puertas guardadas. Cuatro enlaces transitados y corte de S08 medido. Ida y vuelta de 715,84 m |
| 2026-11-30 | Construir y verificar S08 | Vestíbulo y filtración enlazados con E2. Dos puertas, mampara y corte de S09 medidos. Ida y vuelta de 245,78 m |
| 2026-11-30 | Construir y verificar S09 | Unión con filtración, seis gradas y ala superior guardadas. Recorrido de ida y vuelta de 303,06 m y corte de S10 medido |
| 2026-12-01 | Construir y verificar S10 | Refugio y retorno oeste unidos a S09 y S06. Paso de 1,65 m y recorrido de ida y vuelta de 193,86 m comprobados |
| 2026-12-01 | Estimar cambios de escala | Se revisaron las cotas documentadas y la escena activa. Se propuso un tramo piloto en S02. Sin cambios funcionales |
| 2026-12-02 | Construir y verificar el piloto de S02 | Tramo de 10,00 m, ancho central de 3,80 m, techo de 4,80 m y recorrido probado en ambos sentidos |
| 2026-12-02 | Duplicar el ancho y la altura del piloto de S02 | Ancho central de 7,60 m y techo a 9,60 m. Tramo de 10,00 m recorrido en ambos sentidos |
| 2026-12-02 | Implementar la progresión básica | Entrada, vigilancia, tres piezas, servicio, reparación, portón y fin del capítulo verificados en Play Mode |
| 2026-12-03 | Conectar las máquinas de S05 | Manguera, filtro y módulo montados en sus modelos. Bloqueo y apertura desde el panel verificados en Play Mode |

Actualizar este documento antes de cerrar cada prompt relacionado con el nivel. Mantener el estado consolidado y un máximo de diez entradas de historial; no acumular afirmaciones obsoletas ni verificaciones que no se hayan ejecutado.
