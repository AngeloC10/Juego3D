# Arquitectura maestra del nivel de Angelo

## Referencia y sistema métrico

La escena de trabajo es `Assets/Niveles/Angelo/Scenes/NivelAngelo.unity`. El plano vigente tiene 1817 × 866 píxeles e incluye la columna «Orden de construcción». Los dos rótulos S02 identifican el mismo sector.

La raíz `Arquitectura_Angelo` está en (0, 0, 0), con rotación identidad y escala unitaria. Su hijo `Replanteo/Origen_CruceCentral` fija el centro del cruce. X crece hacia el este del dibujo, Z hacia su borde superior e Y hacia arriba. Las posiciones de este documento son metros locales de esa raíz y coinciden con las coordenadas de mundo mientras conserve su transformación.

Se adoptaron **10 píxeles por metro**, tomando el píxel (410, 635) como origen. Para una lectura del plano desde su esquina superior izquierda, `X = (u − 410) / 10` y `Z = (635 − v) / 10`. Y procede de las cotas de superficie transitable. En S01 rige la revisión de alturas y vanos del 28 de noviembre: la plataforma de las gradas está a +1,20 m. La escala permite colocar módulos de 3 m y pasar con una cápsula de 1 m de diámetro. Conservar esta calibración en imágenes redimensionadas mediante conversión previa a la resolución de referencia.

## Dimensiones de construcción

| Elemento | Medida y criterio |
| --- | --- |
| Retícula | Módulo principal de 3 m. Ejes de replanteo en décimas de metro. Resolver chaflanes, testas e ingletes sobre el eje del dibujo. |
| Muros | Núcleo de 0,25 m y 0,30 m con ambos rodapiés. Altura nominal de sala de 4,80 m desde cota 0. El papel conserva su repetición vertical y el rodapié mide 0,12 m. Los espesores gráficos de las líneas negras se interpretan como ejes. |
| Suelo y techo | El panel de 3 × 3 m tiene su cara superior en el pivote y el intradós 0,25 m por debajo. En S01 el techo de las salas está a +4,80 m. Sobre el rellano de +1,20 m quedan 3,60 m libres. El último tramo hacia S02, desde X = −8,80 hasta −6,20, tiene el techo a +3,60 m. |
| Circulación | En el pasillo principal reservar aproximadamente 3 m libres. En ramales ordinarios, 2,20–2,60 m donde lo admita el dibujo. Las reservas puntuales de la tabla tienen prioridad. Los estrechamientos especiales se miden individualmente. |
| Puerta S01 | Paso libre medido de 2,172 m de ancho y dintel a +3,600 m. El pomo está a +1,14 m. La hoja se encuentra abierta a 92°. El marco y la hoja usan adaptaciones locales. |
| Vano de vigilancia | 5,68 m libres al pasar por el extremo del tabique en X = −24,00. Altura libre de 4,80 m. |
| Controlador | `PlayerAngelo` usa radio 0,50 m, altura 2,00 m, margen de contacto 0,08 m, peldaño máximo 0,30 m y pendiente máxima de 45°. |
| Desnivel S01 | Dos tramos de 2,20 m de ancho, 1,60 m de desarrollo y 1,20 m de desnivel. Cada tramo tiene seis contrahuellas de 0,20 m y una huella nominal de 0,267 m. Ambos llegan desde el sur al rellano común del norte. |
| Otras cotas | Conservar las etiquetas de cada sala y pasillo en su sesión. La cota del refugio, del retorno superior o del laberinto inferior no se deduce por proximidad entre líneas. |

## Reservas de las secciones

`Replanteo/Limites_XZ/Sxx` contiene dos vacíos, `Noroeste` y `Sureste`, a Y = 0 para lectura en planta. Son envolventes de coordinación que se solapan en trazados plegados. S01–S10 están construidas. Los límites de S03, S05, S06, S07, S08, S09 y S10 incluyen el espesor de sus cerramientos terminados.

| Sección | X mín. a máx. (m) | Z mín. a máx. (m) |
| --- | --- | --- |
| S01 | -34,90 a -6,20 | -14,40 a 5,60 |
| S02 | -6,20 a 79,40 | -4,40 a 3,20 |
| S03 | -5,80 a 57,70 | -18,90 a -1,30 |
| S04 | 55,50 a 85,40 | -19,20 a -6,90 |
| S05 | 39,50 a 84,00 | -1,90 a 59,40 |
| S06 | -22,50 a 18,30 | 3,00 a 32,80 |
| S07 | 16,80 a 59,60 | 1,70 a 32,10 |
| S08 | 56,30 a 80,30 | 6,80 a 32,60 |
| S09 | -24,80 a 69,20 | 32,50 a 55,00 |
| S10 | -34,50 a -6,60 | 6,90 a 52,80 |

## Uniones entre sesiones

Cada vacío de `Replanteo/Uniones` señala el centro del paso. Su eje azul local mira desde el primer sector al segundo. Sus hijos `Borde_izquierdo` y `Borde_derecho` señalan los extremos del ancho reservado. En la tabla, Y indica la cota del suelo. Las catorce uniones enlazan sectores construidos. La altura libre se obtiene restando la cota del suelo a la del intradós o del dintel que limita el paso.

| Identificador | X | Y | Z | Giro Y | Ancho (m) | Techo (m) | Estado |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| `U01_02_AccesoCruce` | -6,20 | 0,00 | 0,35 | 90° | 5,12 | +3,60 | S01 y S02 conectadas |
| `U02_03_SurCruce` | -1,20 | 0,00 | -3,90 | 180° | 3,00 | +4,80 | S02 y S03 conectadas, 4,80 m libres |
| `U02_03_RamalB` | 32,00 | 0,00 | -1,40 | 180° | 2,30 | +3,60 | S02 y S03 conectadas, 3,60 m libres |
| `U02_05_Perimetro` | 79,40 | 0,00 | 0,10 | 90° | 2,80 | +3,60 | S02 y S05 conectadas y medidas, 3,60 m libres |
| `U02_06_Servicio` | 0,10 | 0,00 | 3,20 | 0° | 2,40 | +4,80 | Vano abierto, S02 y S06 conectadas |
| `U02_07_Oeste` | 23,00 | 0,00 | 1,90 | 0° | 2,60 | +3,60 | S02 y S07 conectadas y medidas |
| `U02_07_Centro` | 37,90 | 0,00 | 1,80 | 0° | 3,00 | +3,60 | S02 y S07 conectadas y medidas |
| `U02_07_Este` | 53,50 | 0,00 | 1,80 | 0° | 2,60 | +3,60 | S02 y S07 conectadas y medidas |
| `U03_04_Plegado` | 55,60 | -0,60 | -16,20 | 90° | 2,20 | +3,00 | S03 y S04 conectadas y medidas, 3,60 m libres |
| `U06_07_Modulo` | 16,80 | 0,00 | 20,20 | 90° | 1,40 | +2,85 al dintel | S06 y S07 conectadas y medidas |
| `U06_10_B` | -6,70 | 0,00 | 8,40 | 270° | 1,40 | +2,85 al dintel | S06 y S10 conectadas, medidas y recorridas |
| `U07_08_Vestibulo` | 56,30 | -1,20 | 18,90 | 90° | 1,40 | +2,40 | S07 y S08 conectadas y medidas |
| `U08_09_Huida` | 67,00 | -1,20 | 32,50 | 0° | 3,80 | +2,40 | S08 y S09 conectadas y recorridas, 3,60 m libres |
| `U09_10_Estrecho` | -21,60 | 0,00 | 42,90 | 180° | 3,80 | +4,80 | S09 y S10 conectadas, medidas y recorridas |

- En `U01_02_AccesoCruce`, los ejes de las paredes distan 5,42 m. El paso libre entre rodapiés es de **5,12 m**, desde Z = −2,21 hasta +2,91. El suelo está a 0,00 m y el techo a +3,60 m. Tanto el suelo como el techo de S01 terminan en el plano X = −6,20. S02 arranca en ese mismo plano y continúa hacia +X.
- Las tres aberturas construidas en S02 `U02_07` corresponden a tres pasillos distintos. El ingreso al recinto mecánico por el perímetro y las transiciones internas entre E1, E2 y E3 se desarrollan dentro de sus propias secciones. Las salas vecinas que solo comparten un muro conservan esa separación.
- El trazo coloreado del corredor oeste tiene una discrepancia de rótulo con el orden escrito. Se reserva recorrido oeste y refugio para S10, y el sector de servicio para S06. Su encuentro es B.
- En el acceso plegado se leen −0,60 → 0,00 m y, junto a mantenimiento, −0,60 → +1,20 m. S03 desciende desde 0,00 hasta −0,60 m y llega horizontal al corte. S04 continúa ese rellano a −0,60 m y sube a +1,20 m tras el recodo. En el retorno superior, el pasillo de huida marca −1,20 m y el refugio 0,00 m. La escalera de S09 recupera esta altura al final de la recta, antes de girar hacia el ala superior.
- La etiqueta de cota cubre parte del encuentro con servicio. Se conservó el vano de 2,40 × 4,80 m de S02 hacia servicio. La puerta de servicio se situó en B, en el muro oeste, donde el plano señala el encuentro con el retorno.

## Arquitectura construida y procedencia

Todas las rutas siguientes son relativas a `Assets/Niveles/Angelo/`. La guía de procedencia completa está en `Data/AssetSources/ORGANIZACION_ASSETS.md`. La escena contiene las instancias y sus ajustes. No hay un generador en ejecución.

| Elemento | Fuente o derivado local |
| --- | --- |
| Paneles y techos | `Prefabs/Arquitectura/LoafbrrAssets/Floor/BR_Floor_3x3.prefab`. El techo aprovecha la cara acústica inferior. Los recortes conservan la dirección UV y el período de 3 m del panel. |
| Muros y tabiques | `Prefabs/Arquitectura/LoafbrrAssets/Wall/BR_Wall_B_3x*.prefab`, en anchos 0,5, 1, 1,5, 2 y 3 m. Las piezas de 0,5 y 1,5 m tienen pivote lateral. Las demás usan el punto medio en planta. |
| Marco y hoja | `Wall/BR_Wall_B_3x3_Door_A.prefab` y `DoorWindow/Door_A_Grp.prefab`, bajo la misma carpeta de prefabs. La hoja y el pomo comparten la transformación alrededor del eje de bisagra. |
| Gradas | `Prefabs/Arquitectura/LoafbrrAssets/Stairs/Stair_1x2.prefab`. Las dos instancias conservan este vínculo de prefab. Su malla de seis peldaños se obtuvo de `Stairs/Stair_2x2.prefab` y se guarda con los remates locales. El desarrollo colocado es de 1,60 m. Su extremo alto se encuentra en −Z local. |
| Mallas derivadas | `Models/Arquitectura/S01_Remates.asset` contiene recortes de las losas, ingletes, testas, cantos de grada, seis peldaños, paneles altos, frente del techo rebajado y marco adaptado. Los paneles completos mantienen sus referencias a los prefabs y al FBX del kit. |
| Materiales | `Materials/Arquitectura/S01_PapelMate.mat`, `S01_Rodapie.mat`, `S01_Moqueta.mat`, `S01_CieloAcustico.mat` y `S01_EsmalteBlanco.mat`. Derivados URP/Lit de BRW_B, DWTrim_A, BRF_B, BRC_a y DWTrim_B respectivamente. Reutilizan texturas locales, incluida la emisión del techo y el relieve de la hoja. |
| Luz del recinto | Diez focos de techo en `S01_AccesoVigilancia/LuzInterior`. La luz direccional preexistente permanece en la escena con su componente desactivado para evitar que ilumine a través de los cerramientos. |

## Encaje de S01

El jugador aparece en (−31,50, 1,025, −11,80) mirando al norte hacia la puerta. El vano este da acceso a vigilancia alrededor del extremo libre del tabique. Por la puerta norte se alcanza la sala de sillas. El ascenso occidental y el descenso oriental tienen sus centros en (−19,10, 0, +0,70) y (−12,70, 0, +0,70). El rellano alto ocupa la franja entre ellos y llega a la pared norte. La huella de las gradas sigue el plano. La petición posterior de aumentar su altura eleva el rellano de la cota dibujada de +0,60 m a la cota construida de +1,20 m. La entrada y el umbral del cruce siguen a 0,00 m.

Para editar esta sección, trabajar bajo `Arquitectura_Angelo/S01_AccesoVigilancia` en la escena guardada. Sus grupos separan suelos, techos, muros, tabiques, puerta, gradas, remates y luz de interior. Los objetos vacíos de replanteo están fuera de esa raíz de sección.

## Encaje de S02

La instancia vinculada `Arquitectura_Angelo/S02_CrucePasilloPrincipal` utiliza el prefab `Prefabs/Arquitectura/S02_CrucePasilloPrincipal.prefab`. Su suelo plano enlaza S01 en X = −6,20 con el perímetro de S05 en X = +79,40. Los 85,60 m corresponden a la extensión en X. El cruce se ensancha con esquinas achaflanadas. Su techo está a +4,80 m entre X = −5,75 y +6,70. El enlace occidental y el pasillo longitudinal tienen techo a +3,60 m, con la excepción del tramo piloto oriental. Fuera del piloto, el pasillo mide 2,90 m libres en tramos rectos y termina con 2,80 m en el perímetro.

El prefab contiene 38 losas, 42 piezas de techo y dintel, 69 paños de muro y testas, y 15 luces. Conserva referencias a los prefabs del kit `BR_Floor_3x3` y `BR_Wall_B_3x3`. Sus mallas ajustadas están en `Models/Arquitectura/S02_Remates.asset` y las del piloto en `Models/Arquitectura/S02_TramoPiloto_Remates.asset`. Reutiliza los cuatro acabados de papel, rodapié, moqueta y cielo acústico de S01. Las siete salidas de S02 enlazan con dos accesos de S03, uno de S05, uno de S06 y los tres accesos independientes de S07.

### Tramo piloto de S02

El tramo va de X = +63,00 a +73,00 m, al este del último ramal a S07. El eje permanece en Z = +0,20 m y el suelo en Y = 0,00 m. Entre X = +64,50 y +71,50 m hay 7,60 m de ancho libre entre rodapiés. Cada chaflán de 1,50 m conecta con los 2,90 m originales. El intradós queda a +9,60 m dentro de los 10,00 m del piloto. Dos frentes de papel pintado cierran los cambios de altura a +3,60 m. Se ajustaron doce paños, dos losas y dos techos mediante mallas derivadas. Los frentes comparten una malla de 6,00 m de altura. Los focos 12 y 13 están a Y = +9,42 m, en X = +65,70 y +70,30 m. Los encuentros con otras secciones conservan sus cotas.

## Encaje de S03 — Laberinto inferior A–D

La instancia vinculada `Arquitectura_Angelo/S03_LaberintoInferior` usa `Prefabs/Arquitectura/S03_LaberintoInferior.prefab`. Desde el cruce, el pasillo en codo conduce al fondo ciego occidental y a la sala A. Al salir de A, el distribuidor permite escoger entre B, elevada, y C, hundida. Ambos recorridos desembocan en el distribuidor oriental. Desde allí se alcanza D, se vuelve al pasillo principal por el ramal B o se toma el recorrido inferior hacia S04. Al este del ramal B queda un segundo pasillo ciego.

| Sala | Suelo absoluto | Techo absoluto | Altura libre | Accesos construidos |
| --- | ---: | ---: | ---: | --- |
| A | 0,00 m | +4,80 m | 4,80 m | Puertas oeste y sur |
| B | +1,20 m | +6,00 m | 4,80 m | Dos vanos abiertos, uno al final de cada escalera |
| C | −1,20 m | +3,60 m | 4,80 m | Puertas oeste y este, precedidas por rellanos de 1,50 m |
| D | +0,60 m | +5,40 m | 4,80 m | Puerta oeste, tras un rellano de 2,00 m |

Los cinco marcos tienen 1,803 m libres entre jambas y 2,850 m al dintel. Con la hoja abierta a 92°, la franja recta libre a lo largo del paso mide aproximadamente 1,715 m, incluido el volumen del pomo. Los pomos están a 1,14 m sobre el suelo respectivo. Las hojas quedan fijas abiertas durante esta fase de arquitectura. El umbral sur del cruce conserva sus 4,80 m de altura libre y los pasos rebajados de circulación tienen 3,60 m.

| Tramo | Cotas conectadas | Contrahuellas | Desarrollo | Huella nominal |
| --- | --- | --- | ---: | ---: |
| B oeste y B este | 0,00 ↔ +1,20 m | 6 × 0,20 m por lado | 1,80 m | 0,30 m |
| C oeste y C este | −1,20 ↔ 0,00 m | 6 × 0,20 m por lado | 1,80 m | 0,30 m |
| Acceso a D | 0,00 ↔ +0,60 m | 3 × 0,20 m | 1,10 m | 0,367 m |
| Tramo plegado inferior | −0,60 ↔ 0,00 m | 3 × 0,20 m | 1,10 m | 0,367 m |

En el centro de las huellas, a 6,5 cm sobre la moqueta, el ancho libre mínimo medido fue de 2,325 m en B oeste, 2,350 m en B este, ambas gradas de C y el plegado, y 2,450 m en D. La altura libre mínima sobre los peldaños fue de 4,80 m en B y D y de 3,60 m en C y el plegado.

Las losas transitables abarcan X = −5,50 a +57,50 y Z = −18,70 a −1,40 m. Los cerramientos llegan hasta X = +57,65 m al este de D. En `U03_04_Plegado`, el suelo y el techo terminan en X = +55,60 m, con bordes libres en Z = −17,30 y −15,10 m. Las losas de S04 arrancan en ese mismo plano.

**Cotas pendientes de confirmar en el plano.** La sala D está rotulada a +0,60 m y su pictograma de grada anuncia 0,00 → +1,20 m. Se construyó la llegada a la cota rotulada de la sala. El pictograma del ramal ciego noreste, cerca del píxel (770, 680), carece de cota de llegada. Su fondo quedó transitable a 0,00 m; queda pendiente el desnivel de ese punto.

**Procedencia.** Las losas recortadas, los paños ajustados a sus ingletes, los frentes de techo, los marcos y la grada de tres contrahuellas se guardan en `Models/Arquitectura/S03_Remates.asset`. El prefab conserva instancias de `BR_Floor_3x3`, `BR_Wall_B_3x3`, `BR_Wall_B_3x3_Door_A`, `Door_A_Grp` y `Stair_1x2`. Los tramos de seis peldaños reutilizan la malla de S01. El papel, el rodapié, la moqueta, el cielo acústico y el esmalte proceden de los derivados de S01. Los cantos de grada y los herrajes conservan materiales del kit. Los 37 focos de techo están agrupados en `Iluminacion_interior`.

## Encaje de S04 — Acceso y mantenimiento

La instancia vinculada `Arquitectura_Angelo/S04_AccesoMantenimiento` prolonga el ramal inferior de S03. El pasillo sale hacia +X, gira al norte y enfila al este para subir a la única puerta de mantenimiento. La sala conserva los chaflanes y retranqueos del extremo inferior derecho del plano. Su planta entre ejes de muro abarca 230,65 m², con espacio libre para equipamiento. El acceso a S05 parte del pasillo principal de S02.

| Espacio | Suelo absoluto | Techo absoluto | Altura libre |
| --- | ---: | ---: | ---: |
| Corte con S03 y pasillo plegado | −0,60 m | +3,00 m | 3,60 m |
| Nueve huellas del ascenso | −0,40 a +1,20 m | +4,80 m | 5,20 a 3,60 m |
| Rellano antes de la puerta | +1,20 m | +4,80 m | 3,60 m |
| Sala de mantenimiento | +1,20 m | +6,00 m | 4,80 m |

| Referencia local respecto a `Arquitectura_Angelo` | Centro o límites | Orientación y medida confirmada |
| --- | --- | --- |
| `Replanteo/Uniones/U03_04_Plegado` | (+55,60, −0,60, −16,20) | +X, giro Y 90°. Vano de 2,20 × 3,60 m. Los bordes libres siguen en Z = −17,30 y −15,10 m a ambos lados del corte. |
| `S04_AccesoMantenimiento/Grada_de_mantenimiento` | X = +59,50 a +62,38 m, eje Z = −13,70 m | Ascenso hacia +X. Nueve contrahuellas de 0,20 m y huellas de 0,32 m. Desarrollo de 2,88 m y ancho libre de 2,40 m. |
| `S04_AccesoMantenimiento/Rellano_superior` | X = +62,38 a +64,00 m, eje Z = −13,70 m | 1,62 m hasta el eje de la puerta y 1,47 m hasta la cara del marco. Ancho libre de 2,40 m. |
| `S04_AccesoMantenimiento/Puerta_de_mantenimiento` | (+64,00, +1,20, −13,70) | Entrada hacia +X, giro Y 90°. Marco de 1,803 × 2,850 m, dintel absoluto a +4,050 m. Con la hoja a 92° quedan 1,689 m de franja recta libre, incluido el pomo. |

La bisagra está en (+64,134, +1,200, −14,596), con giro hacia el interior de la sala. El pomo queda a 1,14 m sobre el pavimento. La hoja se guarda fija en posición abierta para esta fase. La envolvente terminada de S04 llega de X = +55,60 a +85,35 m y de Z = −19,20 a −6,90 m. El intradós cambia de altura en el pie de la grada y en la pared de la puerta.

**Recursos.** `Prefabs/Arquitectura/S04_AccesoMantenimiento.prefab` conserva instancias de los módulos LoafbrrAssets de suelo, muro, escalera, marco y hoja. `Models/Arquitectura/S04_Remates.asset` contiene 65 mallas locales para losas, paños a inglete, grada, rodapiés y cierres. El marco reutiliza la malla de puerta oeste de D en `S03_Remates.asset`. La hoja y el pomo conservan las mallas del FBX. Se reutilizaron los cinco acabados de S01, los materiales de canto y herrajes del kit y el período de 3 m de los revestimientos. Nueve focos interiores iluminan el recodo, la subida, el umbral y la sala.

## Encaje de S05 — Perímetro y sala mecánica

La instancia `Arquitectura_Angelo/S05_PerimetroSalaMecanica` enlaza directamente con S02. Tras el primer chaflán, el recorrido gira al norte por el borde oriental, sube la escalera y gira al oeste hacia la puerta independiente. Para llegar a la salida hay que entrar en la sala mecánica y cruzar el portón de su pared este. La planta interior entre ejes ocupa 627,33 m² en la sala mecánica y 133,31 m² en la salida. La sala mecánica conserva los retranqueos del cierre norte y el tabique corto del muro oeste.

| Espacio | Suelo absoluto | Techo absoluto | Altura libre |
| --- | ---: | ---: | ---: |
| Entrada desde S02 y corredor inferior | 0,00 m | +3,60 m | 3,60 m |
| Escalera hacia el norte | Huellas de +0,20 a +1,20 m | +4,80 m | De 4,60 a 3,60 m sobre las huellas |
| Rellano y acceso independiente | +1,20 m | +4,80 m | 3,60 m hasta el marco |
| Sala mecánica y salida | +1,20 m | +6,00 m | 4,80 m |

La salida y la grada tienen cota en el plano. Se adoptó +1,20 m para el suelo de la sala mecánica, que carece de rótulo propio, dando continuidad al rellano, la puerta y la salida. El frente de cambio de techo termina en el plano del primer peldaño, Z = +31,65 m.

| Referencia | Centro local (X, Y, Z) en m | Orientación | Ancho libre | Techo o dintel absoluto / altura libre | Estado |
| --- | --- | --- | ---: | --- | --- |
| `Replanteo/Uniones/U02_05_Perimetro` | (+79,40, 0,00, +0,10) | +X · 90° | 2,800 m | +3,60 / 3,60 m | Confirmada a ambos lados, entre Z = −1,30 y +1,50 m |
| `Referencias/Pie_de_grada` | (+81,325, 0,00, +31,65) | +Z · 0° | 4,350 m | +3,60 m al aproximarse, +4,80 m sobre el tramo | Confirmada |
| `Referencias/Cabecera_de_grada` | (+81,325, +1,20, +34,35) | +Z · 0° | 4,350 m | +4,80 / 3,60 m | Confirmada |
| `Referencias/Acceso_independiente` | (+71,70, +1,20, +40,30) | −X · 270° | 1,803 m entre jambas. Franja recta de 1,689 m con hoja y pomo | +4,05 / 2,85 m | Confirmada |
| `Referencias/Umbral_salida` | (+71,70, +1,20, +49,20) | +X · 90° | 4,200 m entre guías | +4,80 / 3,60 m | Confirmada |

`Referencias` pertenece a la raíz de S05 y también contiene una copia local del marcador del encuentro con S02. Todas las posiciones de la tabla se expresan respecto a `Arquitectura_Angelo`. La escalera tiene seis contrahuellas de 0,20 m, huellas de 0,45 m y 2,70 m de desarrollo. Desde la cabecera quedan 1,77 m de tramo recto hasta el comienzo del chaflán interior. La bisagra del acceso está en (+71,541, +1,200, +41,196), la hoja abre 92° hacia la sala y el pomo queda a 1,14 m sobre el suelo. El portón de dos hojas está abierto. Cada hoja tiene un recorrido horizontal de 2,16 m hasta el cierre central a Z = +49,20 m.

**Continuidad con los sectores futuros.** El cierre oriental de filtración sigue el perímetro de S05. Ambas circulaciones están separadas. S09 conserva la independencia del corredor de huida a −1,20 m junto a la sala mecánica. El único paso de S05 a otra sección es el de S02.

**Recursos.** El prefab `Prefabs/Arquitectura/S05_PerimetroSalaMecanica.prefab` conserva referencias a los módulos LoafbrrAssets de losa, muro, escalera, marco y hoja. `Models/Arquitectura/S05_Remates.asset` agrupa 200 mallas y tres acabados del portón. Las losas y los paños a inglete mantienen el período de 3 m del revestimiento. El marco usa la malla de S03, la escalera usa la malla de seis peldaños de S01 y el portón incorpora jambas, hojas nervadas, soportes y carril superior. Se reutilizaron los cinco acabados de S01 y dos materiales del kit. Los 23 focos están en `Iluminacion_interior`. La envolvente terminada abarca X = +39,55 a +84,00 y Z = −1,60 a +59,35 m.

## Encaje de S06 — Servicio y salas centrales

La instancia `Arquitectura_Angelo/S06_ServicioSalasCentrales` enlaza con el lado norte del cruce. Servicio ocupa el saliente sur. Desde allí se entra a Ocupante, con el recinto lateral al oeste y el puesto del módulo al este. Se conservaron los retranqueos y chaflanes del contorno. Las cuatro salas tienen suelo absoluto a **0,00 m**, techo absoluto a **+4,80 m** y **4,80 m de altura libre**. El recorrido es horizontal en su totalidad. Los núcleos de muro miden 0,25 m de espesor y los rodapiés, 0,30 m entre caras exteriores y 0,125 m de alto. La geometría acabada se extiende de X = −22,40 a +18,20 y de Z = +3,20 a +32,80 m.

| Unión respecto a `Arquitectura_Angelo/Replanteo/Uniones` | Centro local (X, Y, Z) en m | Dirección hacia el segundo sector | Medida en el corte y estado |
| --- | --- | --- | --- |
| `U02_06_Servicio` | (+0,10, 0,00, +3,20) | +Z, 0° | Vano de 2,40 × 4,80 m entre X = −1,10 y +1,30. Suelo y techo continuos, confirmados por los dos lados. |
| `U06_07_Modulo` | (+16,80, 0,00, +20,20) | +X, 90° | Marco de 1,400 × 2,850 m entre Z = +19,50 y +20,90. Ambos lados confirmados. S07 empieza en X = +16,80. |
| `U06_10_B` | (−6,70, 0,00, +8,40) | −X, 270° | Marco de 1,400 × 2,850 m entre Z = +7,70 y +9,10. Confirmado por S06 y S10. El suelo de S10 termina en X = −6,70. |

La raíz de S06 conserva copias de los tres marcadores y sus bordes en `Referencias`. En los cortes de módulo y B, las losas de suelo y techo llegan a la cara exterior del marco. La losa alta tiene el intradós a +4,80 m y el dintel limita el paso a +2,85 m. La comprobación a 5 mm de cada corte encontró suelo y dintel por el lado construido. El puesto enlaza con S07. El retorno de S10 enlaza por B.

| Objeto bajo `S06_ServicioSalasCentrales/Puertas` | Centro del marco (X, Y, Z) en m | Giro Y del conjunto y sentido de apertura | Ancho entre jambas / franja recta libre con pomo |
| --- | --- | --- | --- |
| `Servicio_B` | (−6,55, 0,00, +8,40) | 90°, hacia servicio | 1,400 / 1,273 m |
| `Servicio_Ocupante` | (+0,40, 0,00, +14,90) | 0°, hacia Ocupante | 1,803 / 1,689 m |
| `Ocupante_Lateral` | (−12,65, 0,00, +25,45) | 270°, hacia el recinto lateral | 1,803 / 1,689 m |
| `Ocupante_Modulo` | (+7,55, 0,00, +20,45) | 90°, hacia el puesto | 1,803 / 1,689 m |
| `Modulo_E1` | (+16,65, 0,00, +20,20) | 270°, hacia el puesto | 1,400 / 1,273 m |

Los cinco dinteles están a +2,850 m y los pomos a +1,140 m. Las hojas quedan fijas a 92° en esta fase. El recinto lateral toma la cota de Ocupante porque el paso dibujado entre ambos carece de desnivel. La condición de uso de B con la manguera corresponde a la implementación de interacciones.

**Recursos.** `Prefabs/Arquitectura/S06_ServicioSalasCentrales.prefab` conserva instancias de LoafbrrAssets para losas, muros, marcos y hojas. `Models/Arquitectura/S06_Remates.asset` contiene 65 mallas y el esmalte satinado de los marcos, derivado de `Acero_lacado` de S05. Las losas y los 52 paños a inglete usan los acabados de S01 y repiten el revestimiento cada 3 m. Los marcos parten de la malla del acceso oeste de D de S03 y la colocación de hoja, bisagra y pomo de S04. En los dos accesos de 1,40 m se ajustaron jambas, bisagra y anchura de hoja. El papel de cada marco sigue las UV del muro contiguo. La iluminación comprende 19 focos bajo `Iluminacion_interior`.

## Encaje de S07 - Laberinto E1–E3

La instancia vinculada `Arquitectura_Angelo/S07_LaberintoE1_E3` está en `Scenes/NivelAngelo.unity`. La planta conserva las tres llegadas independientes desde S02. La occidental entra en el circuito que lleva a E1 y al puesto del módulo. La central sube directamente a E3. La oriental desemboca en el corredor plegado, con un fondo ciego al oeste del giro y un acceso al distribuidor de E2. El ramal ciego del noreste está junto a la galería norte, a −0,20 m. Las tres salas conservan la superficie interior para su equipamiento.

| Espacio | Suelo absoluto | Techo absoluto | Altura libre |
| --- | ---: | ---: | ---: |
| E1 y sus rellanos altos | +0,60 m | +5,40 m | 4,80 m |
| E2 y su rellano inferior | −1,20 m | +3,60 m | 4,80 m |
| E3 y sus rellanos altos | +1,20 m | +6,00 m | 4,80 m |
| Pasillos ordinarios y tres cortes de S02 | 0,00 m | +3,60 m | 3,60 m |
| Primeros 0,60 m desde el puesto, X = +16,80 a +17,40 | 0,00 m | +4,80 m | 4,80 m después del marco |
| Fondo ciego noreste | −0,20 m | +3,40 m | 3,60 m |
| Rellano del recodo oriental | +0,20 m | +3,80 m | 3,60 m |
| Tramo final al vestíbulo | −1,20 m | +2,40 m | 3,60 m |

### Uniones de S07

Los centros se expresan respecto a `Arquitectura_Angelo`. Se conservaron los objetos y bordes en `Replanteo/Uniones`. S07 contiene copias en `Referencias`. La envolvente de la geometría terminada es X = +16,80 a +59,60 y Z = +1,80 a +32,10 m. El marcador sureste queda en Z = +1,70 por redondeo exterior. El origen, los ejes y la escala de 10 px/m siguen vigentes.

| Referencia | Centro (X, Y, Z), m | Sentido | Ancho libre | Techo o dintel absoluto / altura libre | Estado |
| --- | --- | --- | ---: | --- | --- |
| `U02_07_Oeste` | (+23,00, 0,00, +1,90) | +Z, 0° | 2,60 m | +3,60 / 3,60 m | Ambos lados comprobados |
| `U02_07_Centro` | (+37,90, 0,00, +1,80) | +Z, 0° | 3,00 m | +3,60 / 3,60 m | Ambos lados comprobados |
| `U02_07_Este` | (+53,50, 0,00, +1,80) | +Z, 0° | 2,60 m | +3,60 / 3,60 m | Ambos lados comprobados |
| `U06_07_Modulo` | (+16,80, 0,00, +20,20) | +X, 90° | 1,400 m entre jambas, 1,273 m con el pomo según S06 | Dintel +2,85 / 2,85 m. Losa de techo +4,80 m | Ambos lados comprobados. S07 prolonga el único marco existente y abre a 2,40 m entre rodapiés |
| `U07_08_Vestibulo` | (+56,30, −1,20, +18,90) | +X, 90° | 1,40 m | +2,40 / 3,60 m | S07 y S08 enlazadas en X = +56,30, entre Z = +18,20 y +19,60 m |

### Escaleras y puertas

Las contrahuellas miden 0,20 m. El ancho indicado se midió a 6,5 cm sobre el centro de cada huella. Los intervalos reflejan el encuentro con el rodapié inclinado. Las coordenadas delimitan el tramo de gradas, sin incluir rellanos.

| Escalera | Eje y límites, m | Sentido ascendente | Peldaños × huella | Ancho libre medido | Altura libre mínima | Rellano |
| --- | --- | --- | --- | --- | ---: | --- |
| E1 sur | X = 22,55, Z = 23,70 a 24,90 | +Z, 0,00 a +0,60 | 3 × 0,40 m | 2,400–2,450 m | 4,80 m | 1,05 m hasta la sala |
| E1 este | X = 31,05, Z = 25,15 a 26,35 | +Z, 0,00 a +0,60 | 3 × 0,40 m | 2,450 m | 4,80 m | Giro en terreno horizontal, a 1,35 m de la cabecera hasta el eje del acceso |
| E2 sur | X = 49,65, Z = 18,00 a 20,10 | −Z, −1,20 a 0,00 | 6 × 0,35 m | 2,425–2,450 m | 3,60 m | 1,25 m desde el extremo inferior hasta E2 |
| E3 oeste | Z = 10,80, X = 29,85 a 31,95 | +X, 0,00 a +1,20 | 6 × 0,35 m | 2,450 m | 4,80 m | 1,40 m hasta el eje del marco |
| E3 este | Z = 10,80, X = 43,40 a 45,50 | −X, 0,00 a +1,20 | 6 × 0,35 m | 2,425–2,450 m | 4,80 m | 1,45 m hasta el eje del marco |
| E3 sur | X = 37,90, Z = 4,05 a 6,15 | +Z, 0,00 a +1,20 | 6 × 0,35 m | 3,050 m | 4,80 m | 1,55 m hasta la sala |

La entrada central desde S02 está a 0,00 m y E3 a +1,20 m. Se situó la escalera de enlace en el brazo sur de E3. La entrada este de E1 recupera los 0,60 m en el codo exterior al marco. En el noreste basta un peldaño para la cota rotulada de −0,20 m. En el recodo oriental, cerca del píxel (985, 558), el pictograma carece de cota final. Se adoptó provisionalmente **+0,20 m** para el rellano, con una contrahuella en Z = +8,70 y otra en +10,25 m para volver a 0,00 m.

| Puerta en `S07_LaberintoE1_E3/Puertas` | Centro del marco (X, Y, Z), m | Giro Y del conjunto | Dintel absoluto |
| --- | --- | ---: | ---: |
| `Puerta_E1_este` | (+28,95, +0,60, +27,70) | 270° | +3,45 m |
| `Puerta_E3_oeste` | (+33,35, +1,20, +10,80) | 90° | +4,05 m |
| `Puerta_E3_este` | (+41,95, +1,20, +10,80) | 270° | +4,05 m |

Los tres marcos ofrecen 1,803 × 2,850 m entre caras terminadas. Con la hoja fija abierta a 92° hacia la sala quedan 1,689 m de franja recta libre, incluido el pomo. Cada pomo está a 1,140 m del suelo local. El cruce a E2 y el corte del vestíbulo quedan abiertos.

**Recursos.** `Prefabs/Arquitectura/S07_LaberintoE1_E3.prefab` conserva instancias LoafbrrAssets de losa, muro, escalera, marco y hoja. `Models/Arquitectura/S07_Remates.asset` reúne 243 mallas locales para losas, paños, frentes, contrahuellas y ajustes de UV. Los tramos de tres y seis peldaños parten de las mallas de S03 y S01. Las puertas toman el conjunto adaptado de S06. Se reutilizan los acabados de S01, el esmalte de marco de S06 y los materiales del canto y el pomo del kit. La repetición del papel y la moqueta sigue el módulo de 3 m. La iluminación tiene 42 focos interiores.

## Encaje de S08 — Vestíbulo y filtración

La instancia `Arquitectura_Angelo/S08_VestibuloFiltracion` ocupa el extremo oriental de E2. El vestíbulo mide 84,01 m² entre ejes y filtración, 393,35 m², incluida la zona sur. El perímetro oriental de S08 acompaña el cambio de alineación de S05. La conexión hacia el ala superior sale al norte de filtración. Las dos salas tienen chaflanes y conservan superficie disponible para equipamiento.

| Espacio | Suelo absoluto | Techo absoluto | Altura libre |
| --- | ---: | ---: | ---: |
| Umbral desde E2, entre X = +56,30 y +57,25 | −1,20 m | +2,40 m | 3,60 m hasta el marco |
| Vestíbulo y sala de filtración | −1,20 m | +3,60 m | 4,80 m |
| Arranque del pasillo de huida, entre Z = +31,65 y +32,50 | −1,20 m | +2,40 m | 3,60 m |

**Uniones.** Los centros corresponden al sistema local de `Arquitectura_Angelo`. Los marcadores y sus dos bordes están en `Replanteo/Uniones`, con copias bajo `S08_VestibuloFiltracion/Referencias`.

| Referencia | Centro local (X, Y, Z) | Orientación y bordes libres | Estado |
| --- | --- | --- | --- |
| `U07_08_Vestibulo` | (+56,30, −1,20, +18,90) | +X, giro Y 90°. Z = +18,20 a +19,60. Paso de 1,400 × 3,600 m, techo a +2,40 m. | Ambas secciones medidas y recorridas. La primera puerta de S08 queda 0,95 m después del corte. |
| `U08_09_Huida` | (+67,00, −1,20, +32,50) | +Z, giro Y 0°. X = +65,10 a +68,90. Paso de 3,800 × 3,600 m, techo a +2,40 m. | Confirmado por S08 y S09. Las dos losas coinciden en Z = +32,50. El pasillo sigue hacia +Z antes del giro al oeste. |

**Puertas y separación interior.** Ambos marcos miran hacia +X, con giro Y de 90°. Miden 1,803 × 2,850 m entre caras acabadas. El dintel está a Y = +1,650 m. La hoja se guarda abierta a 92° hacia el recinto al que se entra. La franja recta libre, incluida la proyección del pomo, es de 1,689 m. El centro del pomo está a Y = −0,060 m, a 1,140 m sobre el suelo.

| Objeto bajo `Puertas` | Centro del marco (X, Y, Z) | Eje de bisagra (X, Y, Z) |
| --- | --- | --- |
| `Entrada_al_vestibulo` | (+57,25, −1,20, +18,90) | (+57,409, −1,200, +18,004) |
| `Puerta_de_filtracion` | (+64,15, −1,20, +21,95) | (+64,309, −1,200, +21,054) |

La franja tramada del plano se interpretó como una mampara metálica transversal situada en Z = +12,65 m. Cinco bastidores de suelo a techo separan el fondo sur y permiten verlo desde la sala. El paso lateral oeste tiene 2,154 m libres entre el rodapié y el primer bastidor, y 2,850 m bajo el dintel. Toda S08 es horizontal. La escalera contigua a E2 pertenece a S07 y la del perímetro a S05. El cierre oriental de filtración conserva el acceso independiente a la sala mecánica por S05.

**Cerramientos y recursos.** La envolvente exterior de los acabados en planta abarca de X = +56,300 a +80,290 y de Z = +6,800 a +32,540 m. Las losas tienen 0,25 m de espesor. Los 42 paños conservan el núcleo de 0,25 m, rodapiés de 0,125 m de alto y 0,30 m entre sus caras. En la boca norte, el frente superior enlaza los extremos a inglete y las dos testas terminan en el plano del corte.

El prefab `Prefabs/Arquitectura/S08_VestibuloFiltracion.prefab` conserva instancias LoafbrrAssets de `BR_Floor_3x3`, `BR_Wall_B_3x3`, `BR_Wall_B_3x3_Door_A` y `Door_A_Grp`. Las 59 mallas locales de losas, paños, marcos, frente y mampara están en `Models/Arquitectura/S08_Remates.asset`. Los marcos parten de la puerta oeste de E3. Se reutilizaron los acabados de S01, el esmalte de S06, el metal de los herrajes del kit y los aceros grafito y lacado de S05. Las UV de moqueta, papel y cielo siguen el módulo de 3 m. Doce focos interiores iluminan los dos recintos.

## Encaje de S09 — Pasillo y ala superior

La raíz `Arquitectura_Angelo/S09_PasilloAlaSuperior` inicia en el corte norte de filtración, gira al oeste junto al cierre sur de la sala mecánica y asciende antes de entrar al ala superior. Los retranqueos, los salientes opuestos, el tabique angular exento y la vuelta alrededor del muro occidental siguen el contorno negro del plano. Los dos vanos exteriores y los pasos interiores quedan abiertos. El refugio y el estrechamiento posterior pertenecen a S10.

| Espacio | Suelo absoluto | Techo absoluto | Altura libre |
| --- | ---: | ---: | ---: |
| Entrada y recta del pasillo de huida, al este de X = +38,00 | −1,20 m | +2,40 m | 3,60 m |
| Rellano inferior entre X = +38,00 y +36,40 | −1,20 m | +4,80 m | 6,00 m |
| Gradas, en sentido −X desde +36,40 hasta +34,60 | −1,20 a 0,00 m | +4,80 m | 5,80 a 4,80 m sobre las huellas |
| Rellano superior, salas y recodo oeste | 0,00 m | +4,80 m | 4,80 m |

**Desnivel y anchuras.** El plano rotula el pasillo a −1,20 m y el refugio a 0,00 m sin fijar el punto de ascenso. Se situaron las seis contrahuellas de 0,20 m en la recta anterior al giro. El centro del tramo está en X = +35,50 y Z = +36,065. Mide 1,80 m de desarrollo, con huellas de 0,30 m y 3,63 m libres entre rodapiés. El frente en X = +38,00 cierra el encuentro de los dos techos. El giro al ala mide 4,25 m en Z = +38,07 y el paso entre los dos tabiques centrales mide 3,35 m en X = +10,50. El acceso entre el saliente occidental y el muro sur tiene 4,60 m libres en X = −4,10.

| Unión y objeto de referencia | Centro local (X, Y, Z) | Orientación y bordes libres | Suelo / techo / altura libre | Estado |
| --- | --- | --- | --- | --- |
| `Referencias/U08_09_Huida` | (+67,00, −1,20, +32,50) | +Z, giro Y 0°. X = +65,10 a +68,90 | −1,20 / +2,40 / 3,60 m | S08 y S09 enlazadas. Ancho de 3,80 m medido a ambos lados y tránsito comprobado. |
| `Referencias/U09_10_Estrecho` | (−21,60, 0,00, +42,90) | −Z, giro Y 180°. X = −23,50 a −19,70 | 0,00 / +4,80 / 4,80 m | S09 y S10 enlazadas en este plano. El ancho libre de 3,80 m se conserva a ambos lados. El paso entre paredes queda dentro de S10. |

Ambas referencias tienen sus homólogas en `Arquitectura_Angelo/Replanteo/Uniones`. S09 conserva el origen, la orientación y la escala generales. La envolvente terminada en planta va de X = −24,797 a +69,200 y de Z = +32,500 a +54,950. Los marcadores de límites redondean hacia fuera.

**Recursos.** El prefab `Prefabs/Arquitectura/S09_PasilloAlaSuperior.prefab` contiene 120 instancias del kit con mallas ajustadas en `Models/Arquitectura/S09_Remates.asset`. Los paneles derivan de `Floor/BR_Floor_3x3` y `Wall/BR_Wall_B_3x3`. Las losas tienen 0,25 m de espesor. Los muros mantienen un núcleo de 0,25 m y rodapiés de 0,125 m de altura, con 0,30 m entre caras exteriores. El papel, la moqueta y el cielo acústico repiten cada 3 m. El tramo enlaza con `Stairs/Stair_1x2` y adapta la malla de seis peldaños de S01, procedente de `Stair_2x2`. Se reutilizan los cuatro acabados de S01 y `Surface_Concrete_C` en el intradós de las gradas. Veinticuatro focos acompañan los cambios de dirección y altura.

## Encaje de S10 — Paso estrecho y conexión oeste

La instancia `Arquitectura_Angelo/S10_PasoEstrechoConexionOeste` cierra el retorno del ala superior a servicio. Desde S09 se avanza hacia −Z y se rodea la testa del tabique acodado para entrar al refugio. La sala conserva el contorno escalonado al noroeste y espacio libre para su equipamiento. Su boca sur se estrecha entre dos paredes. Después del estrechamiento, el corredor se desplaza al este, baja hacia el borde inferior del plano y gira hacia +X hasta la puerta B. Todo el trayecto está a la misma cota.

| Espacio | Suelo absoluto | Techo absoluto | Altura libre | Medida en planta |
| --- | ---: | ---: | ---: | --- |
| Entrada desde S09 y refugio | 0,00 m | +4,80 m | 4,80 m | 3,80 m en el corte con S09 |
| Paso entre paredes | 0,00 m | +3,60 m | 3,60 m | Eje X = −30,40. Entre Z = +30,05 y +28,10 hay 1,95 m de desarrollo entre ejes de encuentro. Ancho libre de 1,65 m entre rodapiés en la recta. |
| Corredor oeste y retorno | 0,00 m | +3,60 m | 3,60 m | 4,70 m libres en Z = +20,00 y 2,60 m en X = −15,00 |
| Aproximación final a B | 0,00 m | +4,80 m | 4,80 m hasta el marco | Desde X = −7,90 hasta −6,70. El dintel de S06 limita el cruce a 2,85 m. |

Los centros están expresados en metros locales de `Arquitectura_Angelo`. Cada unión conserva su objeto en `Replanteo/Uniones` y su copia con ambos bordes en `S10_PasoEstrechoConexionOeste/Referencias`.

| Unión | Centro (X, Y, Z) | Orientación hacia S10 | Ancho libre y bordes | Suelo / techo o dintel / altura libre | Estado |
| --- | --- | --- | --- | --- | --- |
| `U09_10_Estrecho` | (−21,60, 0,00, +42,90) | −Z, giro Y 180° | 3,800 m entre X = −23,50 y −19,70 | 0,00 / +4,80 / 4,80 m | Confirmada a ambos lados y recorrida |
| `U06_10_B` | (−6,70, 0,00, +8,40) | −X, giro Y 270° | 1,400 m entre jambas, Z = +7,70 a +9,10. La hoja abierta y el pomo dejan una franja recta de 1,273 m. | 0,00 / +2,85 / 2,85 m. Intradós de losa a +4,80 m. | Confirmada a ambos lados y recorrida |

El marcador interior `Referencias/Luz_del_paso_entre_rodapies` está en (−30,40, 0,00, +29,10), orientado hacia −Z. Sus extremos corresponden a X = −31,225 y −29,575. La anchura de 1,65 m es una decisión de esta sección para materializar el estrechamiento sin alterar el vano de S09. La puerta B pertenece a S06 y mantiene la apertura de 92° hacia servicio y el pomo a 1,14 m. S10 aporta dos encuentros de techo, en Z = +30,05 y X = −7,90. La envolvente de los acabados va de X = −34,463 a −6,675 y de Z = +6,900 a +52,800 m.

**Recursos.** `Prefabs/Arquitectura/S10_PasoEstrechoConexionOeste.prefab` conserva las instancias LoafbrrAssets de `Floor/BR_Floor_3x3` y `Wall/BR_Wall_B_3x3`. `Models/Arquitectura/S10_Remates.asset` contiene diez losas de 0,25 m, 36 paños y dos frentes de techo con colisión. La sección del muro y las UV parten del paño occidental de S09. Conserva el núcleo de 0,25 m, los rodapiés de 0,125 m de alto y 0,30 m entre caras exteriores. Los cuatro materiales URP de papel, rodapié, moqueta y cielo acústico proceden de S01. Las UV del papel, del pavimento y del techo mantienen el período de 3 m. Quince focos iluminan los cambios de dirección y los dos accesos.
