# Estado de arquitectura

Última revisión del 2 de diciembre de 2026. Escena guardada en `Scenes/NivelAngelo.unity`. Las coordenadas y las reservas de encuentro están en `ARQUITECTURA_MAESTRA.md`.

| Sección | Estado | Alcance |
| --- | --- | --- |
| S01 | Construida y comprobada | Entrada, vigilancia, sala de sillas, tabiques, dos gradas y abertura este |
| S02 | Construida y comprobada | Cruce, pasillo principal y tramo piloto de 7,60 m de ancho libre y 9,60 m de alto |
| S03 | Construida y recorrida, con dos cotas interiores por confirmar | Salas A–D, dos accesos desde S02, dos fondos ciegos, seis tramos de gradas y enlace confirmado con S04 |
| S04 | Construida y recorrida en ambos sentidos | Acceso plegado, nueve gradas, rellano, puerta y sala terminal de mantenimiento |
| S05 | Construida y recorrida en ambos sentidos | Perímetro desde S02, seis gradas, puerta independiente, sala mecánica y portón hacia la salida |
| S06 | Construida y recorrida en ambos sentidos | Servicio, Ocupante, recinto lateral y puesto del módulo. Conexión con S02 y puertas hacia S07 y S10 |
| S07 | Construida y recorrida en ambos sentidos | E1–E3, tres entradas desde S02, paso desde el módulo y corte del vestíbulo. Cota provisional en el recodo oriental |
| S08 | Construida y recorrida en ambos sentidos | Vestíbulo, filtración, dos puertas, mampara transversal y corte norte para S09 |
| S09 | Construida y recorrida en ambos sentidos | Pasillo de huida, seis gradas, ala superior con tabiques y corte oeste |
| S10 | Construida y recorrida en ambos sentidos | Refugio, paso de 1,65 m y corredor oeste enlazado con la puerta B de servicio |

## S01 — Acceso y vigilancia

Raíz de escena `Arquitectura_Angelo/S01_AccesoVigilancia`. Se construyó a partir del contorno negro del plano. La hendidura entre vigilancia y la sala de sillas, los retranqueos, los tabiques, el vano lateral de vigilancia y la puerta norte de entrada se conservan en planta. La puerta está fijada abierta para esta fase de arquitectura. La sala de vigilancia y la sala de sillas mantienen sitio para incorporar su contenido posteriormente.

El circuito sube por el tramo occidental desde 0,00 m, cruza el rellano a +1,20 m y baja al este a 0,00 m. La puerta conserva su marco y pomo. El hueco al cruce queda libre al este. Los paneles completos y las gradas utilizan instancias del kit. Los paneles que terminan en un giro llevan mallas ajustadas a inglete. Los recortes de suelo y techo llegan hasta las paredes y tienen colisión.

Los archivos de S01 son la escena, `Models/Arquitectura/S01_Remates.asset` y los cinco materiales `Materials/Arquitectura/S01_*.mat` enumerados en la guía maestra. El jugador conserva su prefab independiente y utiliza una posición de inicio propia de la escena. Los diez sectores tienen marcadores vacíos de límites y se reservaron catorce uniones.

## Revisión de alturas, puertas y vanos

La revisión del 28 de noviembre adoptó muros de 4,80 m y un techo de paso de 3,60 m hacia S02. El marco, la hoja y la bisagra se ajustaron al nuevo hueco. Se acortó el tabique de vigilancia, se abrió el tramo oriental y se prolongaron sus losas hasta los nuevos ejes. El centro del enlace a S02 permanece en (−6,20, 0, +0,35).

| Comprobación de la revisión | Resultado |
| --- | --- |
| Pasos terminados, ancho × alto | Puerta 2,172 × 3,600 m. Vigilancia 5,680 × 4,800 m. Conexión con el cruce 5,120 × 3,600 m. |
| Peldaños y rellano | Se midieron las seis huellas de ambos tramos a +0,20, +0,40, +0,60, +0,80, +1,00 y +1,20 m. El rellano tiene 3,60 m de altura libre. |
| Suelo y techo | 2.990 muestras interiores, todas con un único apoyo y techo a la cota esperada. Alturas libres entre 3,60 y 4,80 m. |
| Muros | 1.258 rayos a Y = 4,55 m dieron impacto en el perímetro. |
| Vistas | Se revisaron en Unity la entrada, el acceso a vigilancia, la escalera desde abajo y el paso al cruce desde el rellano, con el campo de visión del jugador. Se corrigió la escala del papel pintado sobre la puerta y en los extremos de tabique. |
| Paso del jugador | En Play Mode, una escena física temporal reprodujo los colliders guardados y el controlador de PlayerAngelo con su script de movimiento y entrada W. La prueba de ida y vuelta alcanzó 50/50 destinos y recorrió 118,26 m desde la entrada, por vigilancia, las gradas y el umbral de S02. Pasó dos veces por el rellano, sin salto, y terminó apoyado en el suelo. El primer intento sobre la instancia principal había comenzado fuera del punto de aparición. |
| Guardado y aislamiento | La escena guardada se reabrió en previsualización. Sus 113 mallas renderizadas tienen materiales compatibles y colliders correspondientes. No se encontraron dependencias de Assets fuera del módulo. El jugador conserva el punto de aparición documentado. Se retiraron la escena física y el teclado de prueba. La consola de Play Mode devolvió cero errores y avisos al final de la verificación. |

## Antecedente de la construcción inicial

El nivel se abrió aditivamente porque `MatTest` figuraba abierta y con cambios pendientes. El único guardado de escena solicitado fue el de `NivelAngelo`. Al comprobar la configuración del editor **antes** de Play Mode, Unity ya mostraba solo `NivelAngelo`; no se pudo confirmar la conservación del estado en memoria de `MatTest`.

## S02 — Cruce y pasillo principal

Se integró el prefab local en `Arquitectura_Angelo/S02_CrucePasilloPrincipal` una vez comprobado que la escena estaba guardada y que esa instancia aún faltaba. La guía maestra registra el prefab, las mallas derivadas y las ocho aberturas con sus medidas. La planta conserva el cruce achaflanado, el ramal inferior, las tres salidas al laberinto E1–E3 y el extremo abierto al perímetro.

| Comprobación | Resultado |
| --- | --- |
| Planta y vistas interiores | Se cotejó la planta con el plano de 1817 × 866 px. Se inspeccionaron cuatro vistas de interior con FOV de 60° desde la llegada de S01, el cruce, los ramales y el perímetro. Las aberturas dejan ver el espacio que ocuparán los sectores vecinos. |
| Suelos y techos | 3.732 muestras de S02 con una superficie de apoyo en Y = 0 y un techo a la cota prevista. En la junta S01–S02 se midieron otros 20 puntos a ambos lados del corte, con una sola superficie de suelo y techo. |
| Muros y vanos | Los 69 paños devolvieron impacto físico. Los ocho vanos coincidieron con sus marcadores. Las tres salidas a S07 midieron 2,60 m, 3,00 m y 2,60 m de oeste a este. |
| Tránsito en Play Mode | Una copia temporal del CharacterController y de PlayerMovementAngelo, con la configuración del jugador y entrada W sintética, recorrió la geometría real de la escena. Alcanzó 42/42 puntos de ida y vuelta, desde S01 por el cruce, los umbrales y el inicio del perímetro. Recorrió 227,72 m y terminó apoyada. La prueba se ejecutó por pasos de movimiento a 0,02 s. |
| Recursos y persistencia | 147 mallas verificadas con collider y material, 588 asignaciones de textura base o normal y cero dependencias serializadas de Assets fuera del módulo. La escena guardada se reabrió en previsualización y contenía una sola instancia vinculada de S02. |

### Tramo piloto oriental

| Comprobación | Resultado |
| --- | --- |
| Geometría y colisión | 18 medidas de ancho y 334 comprobaciones de suelo, techo y frentes. El tramo central ofrece 7,60 m libres y el techo mide 9,60 m dentro del piloto. |
| Revisión visual | Tres vistas de la ampliación renderizadas con el campo de visión de PlayerAngelo desde 1,82 m, mirando en ambos sentidos. Se revisaron el papel, los rodapiés, los chaflanes y los dos focos elevados. |
| Recorrido en Play Mode | PlayerAngelo recorrió 32,91 m con W sintética, completó 6/6 hitos y cruzó ambos límites dos veces. Mantuvo apoyo en las 914 muestras de movimiento y recorrió ambos lados de la superficie ampliada. |
| Persistencia | Se reabrió NivelAngelo desde disco. La instancia vinculada usa 17 mallas derivadas en 18 piezas con colisión. Los dos frentes comparten malla y las dependencias de Assets del prefab son locales. |

## S03 — Laberinto inferior A–D

Raíz de escena `Arquitectura_Angelo/S03_LaberintoInferior`. El prefab `Prefabs/Arquitectura/S03_LaberintoInferior.prefab` y el archivo de mallas `Models/Arquitectura/S03_Remates.asset` contienen la arquitectura. Los distribuidores enlazan las cuatro salas y dan acceso a ambos fondos ciegos. Las salas conservan 4,80 m libres. Los cinco conjuntos de puerta incluyen marco, hoja abierta, pomo y colisión. La posición de cada uno, las cotas y los desarrollos de las gradas figuran en la guía maestra.

| Comprobación | Resultado |
| --- | --- |
| Planta y vistas | Se comparó una cenital de Unity con el sector inferior del plano. Se revisaron los accesos y ambos extremos de los seis tramos con FOV de 60°, incluida una serie a la altura de ojos medida en el jugador, 1,837 m. |
| Suelos y techos | 5.607 muestras interiores con un único suelo y techo a la cota prevista. Incluyen 208 muestras de peldaños. Las 88 muestras adicionales a ambos lados de las dos juntas S02–S03 dieron suelo a 0,00 m y techo continuo. |
| Cerramientos | Se comprobó impacto sobre las dos caras de cada uno de los 197 paños. En los ingletes cortos se midió sobre la cara real de la malla. |
| Puertas | Se midieron 1,803 × 2,850 m en los cinco marcos y aproximadamente 1,715 m de franja recta con la hoja abierta. El barrido del volumen de hoja y pomo entre 0° y 92°, cada 2°, quedó libre de penetraciones superiores a 1,2 cm con los muros del recinto y las gradas. |
| Tránsito en Play Mode | Una copia temporal del CharacterController y de PlayerMovementAngelo caminó sobre la geometría de la escena con entrada W sintética, a pasos de 0,02 s. Alcanzó 185/185 hitos de ida y vuelta, recorrió 454,66 m sin salto y terminó apoyada. Visitó las cuatro salas, los dos fondos ciegos, ambos accesos de S02 y el extremo hacia S04. |
| Guardado y recursos | La escena guardada se reabrió en previsualización. Se comprobó el vínculo al prefab, 261 mallas con collider y materiales compatibles, y cero dependencias serializadas de Assets fuera de Angelo. Tras reanudar el editor se confirmaron las cotas, los tres marcadores y los 37 focos. La consola consultada al finalizar la prueba estaba libre de avisos y errores. |

En D se adoptó provisionalmente +0,60 m según la sala; el rótulo de su grada indica +1,20 m. El ramal ciego noreste permanece a 0,00 m hasta identificar la cota que corresponde a su pictograma. En la sesión de S03 se midió el primer lado del encuentro con S04. La verificación de ambos lados figura más abajo. El guardado final ajustó el marcador sureste de S03 hasta X = +57,70 m para contener el muro oriental de D.

## S04 — Acceso y mantenimiento

La escena contiene una instancia vinculada de `Prefabs/Arquitectura/S04_AccesoMantenimiento.prefab` bajo `Arquitectura_Angelo`. Las mallas nuevas están en `Models/Arquitectura/S04_Remates.asset`. Se completó el pasillo desde `U03_04_Plegado`, el tramo de nueve gradas hasta +1,20 m, el rellano, la puerta abierta y la sala del extremo sureste. El sector termina en mantenimiento. La guía maestra registra las cotas absolutas y el espacio libre de cada paso.

| Comprobación | Resultado de la sesión |
| --- | --- |
| Planta y primera persona | Se contrastó la vista cenital con el plano de 1817 × 866 px. Se inspeccionaron el recodo desde S03, el pie y la cabecera de la escalera, el vano y la sala mirando hacia la puerta. Se emplearon el FOV de 60° y la altura de ojos de 1,837 m del jugador. La revisión dio lugar a un rodapié continuo en pendiente. |
| Suelos, techos y junta | 4.598 muestras con suelo y techo a la cota esperada, incluidas 110 sobre la escalera. Las 84 muestras adicionales a ambos lados de la junta S03–S04 encontraron una sola superficie de suelo y techo. El vano midió 2,20 × 3,60 m. |
| Cerramientos y gradas | Hubo impacto en ambas caras de los 56 paños. Las nueve huellas suben de −0,40 a +1,20 m en incrementos de 0,20 m. El tramo conserva 2,40 m de ancho y un mínimo de 3,60 m hasta el techo. |
| Puerta | Se ajustaron el eje de bisagra y la holgura de la hoja. Se comprobaron las cajas envolventes de hoja y pomo frente a los colliders de la sección en 93 posiciones, de 0° a 92° en pasos de 1°. Ninguna penetración superó 0,5 mm. En la posición abierta quedan 1,689 m de franja recta libre. |
| Tránsito en Play Mode | Se situó al PlayerAngelo de la escena en S03 al inicio de la prueba. Con W sintética, su movimiento habitual y giros dirigidos, llegó al extremo de la sala y volvió a S03. Alcanzó 40/40 hitos y recorrió 116,03 m en planta sin saltar. Se comprobó apoyo en la sala superior y tras el descenso. |
| Persistencia y recursos | Se reabrió la escena guardada en previsualización. S04 contiene 68 mallas con su collider, siete materiales con shaders compatibles y texturas locales, y nueve focos. La instancia está vinculada y la escena conserva el punto de aparición de S01. Se retiró el teclado temporal. La consulta de consola al terminar el recorrido devolvió cero errores y avisos. |

## S05 — Perímetro y sala mecánica

La escena guardada contiene una instancia vinculada de `Prefabs/Arquitectura/S05_PerimetroSalaMecanica.prefab`. El sector conecta el pasillo principal con la salida a través del perímetro, la escalera y la puerta independiente de la sala mecánica. Las hojas del portón quedan abiertas para la fase de arquitectura. La guía maestra recoge los cinco marcadores, las cotas, las dimensiones terminadas y la procedencia de `Models/Arquitectura/S05_Remates.asset`.

| Comprobación | Resultado de la sesión |
| --- | --- |
| Planta y cámaras | La cenital de Unity se cotejó con los giros del perímetro, las gradas, el contorno escalonado de la sala y la posición de la salida. Se revisaron ambos accesos y la escalera desde sus dos extremos. En Play Mode se renderizaron cuatro vistas con la cámara principal de PlayerAngelo, sus brazos y FOV de 60°. |
| Apoyo y techos | 8.692 muestras interiores con un apoyo y un techo a la cota prevista, incluidas 112 en la escalera. Otras 104 muestras a ambos lados de la junta S02–S05 confirmaron un solo suelo a 0,00 m y un techo a +3,60 m. Se comprobó el cambio de intradós justo antes y después de la primera contrahuella. |
| Cerramientos y escalera | Se comprobaron por impacto ambas caras de los 91 paños. Se midieron seis huellas a cotas consecutivas de +0,20 a +1,20 m, con 4,350 m de ancho libre entre rodapiés. |
| Acceso independiente | Marco de 1,803 × 2,850 m y franja recta de 1,689 m con la hoja a 92°. Se ajustó la bisagra 25 mm y se comprobaron las cajas envolventes de hoja y pomo frente a la sección en 93 ángulos de 0° a 92°, sin penetración detectada en la posición final del eje. |
| Portón | Vano de 4,200 × 3,600 m. Tras ajustar hojas y soportes, se comprobó la holgura frente al marco, el carril y los cerramientos en 109 posiciones por hoja, cada 0,02 m. Las mitades recorren 2,16 m hasta encontrarse en el centro. |
| Tránsito | El PlayerAngelo de la escena caminó desde S02, subió, atravesó ambas puertas, recorrió la sala y la salida y regresó al punto inicial en S02. Con W sintética, giros dirigidos y pasos de movimiento de 0,02 s alcanzó 65/65 hitos y recorrió 250,34 m en planta sin saltar. Llegó apoyado tanto a la salida como al final del regreso. |
| Persistencia y recursos | Se reabrió la escena guardada en previsualización y se confirmó una instancia vinculada, 305 mallas con collider coincidente, diez materiales con shaders compatibles, catorce texturas locales y 23 focos. La escena conserva el punto de aparición de S01 y todas sus dependencias serializadas de Assets están en Angelo. |
| Consola | La primera prueba de recorrido terminó con cero errores y avisos. Una consulta de vértices durante la salida del segundo Play Mode produjo mensajes de lectura de mallas. Al terminar la transición se repitió la inspección en edición y se confirmaron las dos caras de los 91 paños. |

## S06 — Servicio y salas centrales

Se guardó una instancia vinculada de `Prefabs/Arquitectura/S06_ServicioSalasCentrales.prefab` bajo `Arquitectura_Angelo`. Las losas, los paños y los marcos adaptados están en `Models/Arquitectura/S06_Remates.asset`. Desde el cruce se entra a servicio y después a Ocupante. Las dos salas laterales se alcanzan desde Ocupante. El vano hacia S02 queda libre y las cinco hojas quedan abiertas. La guía maestra registra las tres uniones, los cinco marcos, los límites y las cotas medidas.

| Comprobación | Resultado de la sesión |
| --- | --- |
| Planta y escala | Se cotejó una cenital de Unity con el plano de 1817 × 866 px. Coinciden el saliente de servicio, la posición de los tres espacios del norte, los chaflanes y los accesos. Las cuatro salas quedan libres de equipamiento. |
| Primera persona | Se revisaron ocho vistas de la entrada, los marcos y los interiores con la cámara principal de PlayerAngelo, los brazos y FOV de 60°. Tras ver motivos del atlas de la hoja en los marcos, se aplicó un esmalte satinado local y se alinearon las UV del papel con cada muro. Se volvió a revisar el conjunto en Play Mode. |
| Suelos, techos y límites | 4.881 muestras en los cuatro recintos confirmaron un único apoyo a 0,00 m y losa de techo a +4,80 m. Otras 92 muestras confirmaron la continuidad de ambas superficies en S02–S06. Se verificó el fin de las superficies en los cortes hacia S07 y S10 a 5 mm por cada lado. |
| Muros y pasos | Los 52 paños devolvieron impacto por ambas caras a media altura. En 416 extremos del papel y del rodapié se encontró contacto con el paño, el marco o el muro de S02 contiguo dentro de 2 mm. El vano de S02 midió 2,400 m entre testas. Se midieron los cinco marcos y la proyección de hojas y pomos abiertos. Los dos pasos menores conservan 1,273 m de franja recta y los tres interiores, 1,689 m. |
| Giro de puertas | En cada puerta se comprobaron las cajas orientadas de la hoja y del pomo frente a los colliders de la sección en 93 posiciones, de 0° a 92°. Ninguna penetración detectada superó 0,5 mm. |
| Recorrido | PlayerAngelo caminó con W sintética y giros dirigidos en pasos de 0,02 s. Alcanzó 61/61 hitos y recorrió 238,10 m sin saltar. Visitó ambos cortes futuros y los cuatro recintos, y regresó apoyado al cruce. El recorrido se repitió tras ajustar los materiales. |
| Persistencia y recursos | La escena guardada se reabrió en previsualización. Conserva el punto de aparición de S01 y una sola instancia vinculada de S06. Se comprobaron 75 mallas con su collider, siete materiales compatibles, once texturas locales y 19 focos. Las dependencias serializadas de Assets de la escena permanecen dentro de Angelo. |
| Consola y alcance | Al regresar a edición, la consulta de consola devolvió cero errores y avisos. Git mostraba desde el inicio cambios en los dos archivos de paquetes y en tres ajustes de proyecto. Se conservó ese trabajo previo. |

El encuentro con S02 está confirmado en ambos sentidos. Los extremos B y módulo tienen suelo y marco terminados por S06. El tránsito del módulo a S07 se comprobó el 30 de noviembre. El retorno desde B se comprobó en la sesión de S10. La restricción de la manguera en B y los eventos del Ocupante corresponden a la fase jugable.

## S07 - Laberinto E1–E3

La escena contiene una instancia vinculada en `Arquitectura_Angelo/S07_LaberintoE1_E3`. El prefab es `Prefabs/Arquitectura/S07_LaberintoE1_E3.prefab` y las mallas derivadas se guardan en `Models/Arquitectura/S07_Remates.asset`. Se construyeron tres salas, los distribuidores, dos fondos ciegos, seis escaleras, tres puertas abiertas y el corte hacia S08. La guía maestra registra las cinco uniones y las dimensiones de cada acceso, peldaño y rellano.

| Comprobación | Resultado de la sesión |
| --- | --- |
| Planta y cámara | Se comparó la planta renderizada, con los techos ocultos temporalmente, con el plano de 1817 × 866 px. Se distinguieron los tres accesos desde el pasillo principal, el bucle occidental, el corredor oriental plegado, los fondos ciegos y el paso al vestíbulo. En Play Mode se inspeccionaron 24 vistas con la cámara de PlayerAngelo a 60°, incluidos los extremos de las seis escaleras. Se ajustaron las UV de los peldaños, marcos y paños y se repitió la revisión. |
| Superficies y juntas | 3.975 muestras interiores encontraron un único suelo o huella y un único techo a la cota esperada. La medición distinguió las superficies de apoyo de las hojas y rodapiés. Otras 153 muestras confirmaron las losas a ambos lados de los cuatro encuentros construidos y por el lado S07 del vestíbulo. |
| Cerramientos y gradas | Impacto en las dos caras de los 167 paños. En los 158 encuentros emparejados, los vértices de papel y rodapié coincidieron dentro de 2 mm. Se comprobó por ambas caras el conjunto de 15 frentes de techo y contrahuellas aisladas. Se midieron las 30 huellas de los seis tramos. |
| Puertas | Se midieron las tres luces de marco y la proyección de hoja y pomo. Las cajas orientadas que envuelven hoja y pomo se contrastaron con los colliders cercanos en 93 posiciones por puerta, de 0° a 92°. No se detectó penetración. |
| Tránsito | Con el PlayerAngelo de la escena, W sintética, giros dirigidos y pasos de movimiento de 0,02 s se alcanzaron 193/193 hitos y se recorrieron 715,84 m en planta sin saltar. La ida y vuelta pasó por S02, el puesto de S06, E1, E2, E3, las seis escaleras, los dos fondos ciegos y el extremo de S08. El jugador terminó apoyado en S02. La prueba se repitió después del ajuste de UV. |
| Guardado | La escena guardada, reabierta en previsualización, contiene una instancia vinculada y conserva la aparición de S01. Se verificaron 249 mallas con su collider, ocho materiales con shader compatible, 14 texturas, 42 focos y cero dependencias serializadas de Assets externas a Angelo. Al volver a edición, la consulta de consola devolvió cero errores y avisos. |

El recodo oriental tiene un rellano provisional a +0,20 m porque su pictograma carece de cota. El lado S07 de `U07_08_Vestibulo` está terminado. El tránsito a través del vestíbulo se confirmó durante la construcción de S08.

## S08 — Vestíbulo y filtración

La escena guarda una instancia vinculada en `Arquitectura_Angelo/S08_VestibuloFiltracion`. El prefab es `Prefabs/Arquitectura/S08_VestibuloFiltracion.prefab` y las mallas están en `Models/Arquitectura/S08_Remates.asset`. Se construyeron dos recintos a −1,20 m, dos umbrales rebajados, dos puertas abiertas y una mampara de cinco bastidores con un paso lateral hacia el fondo sur. La guía maestra recoge el replanteo, las cotas y las dimensiones libres.

| Comprobación | Resultado |
| --- | --- |
| Planta y primera persona | Se contrastó la cenital de Unity con el vestíbulo al oeste, la sala alargada, los chaflanes del sur, la mampara y el corte norte del plano. En Play Mode se revisaron doce vistas con la cámara de PlayerAngelo, los brazos y FOV de 60°, incluidas vistas de ambos marcos, las dos caras de la separación, la salida de huida y los extremos de la escalera de E2 en S07. |
| Losas y cortes | 6.226 muestras interiores dieron un único suelo y una única losa de techo a las cotas previstas. Otras 171 comprobaron la junta con S07, el extremo hacia S09 y el cambio de techo en el acceso de huida. Las losas de S08 llegan hasta Z = +32,50 m. |
| Cerramientos | Se verificaron ambas caras de los 42 paños y 288 puntos de papel y rodapié en 36 juntas. La diferencia máxima entre vértice y posición de encuentro fue inferior a 0,01 mm. Las dos testas del vano norte devolvieron impacto en Z = +32,50 m. Se comprobaron 60 impactos sobre el cierre oriental, a tres alturas. |
| Puertas y mampara | Se desplazaron las bisagras 25 mm hacia el interior y se comprobó el volumen envolvente de hoja y pomo en 93 posiciones por puerta. Ninguna penetración superó 1 mm. Se midieron los dos marcos, los pomos y la franja transitable con la hoja abierta. Los cinco bastidores y el dintel lateral devolvieron impacto. El paso de la mampara mide 2,154 × 2,850 m. |
| Recorrido | El PlayerAngelo de la escena caminó con W sintética, giros dirigidos y pasos de movimiento de 0,02 s. Descendió por la escalera de S07, entró en E2, cruzó ambos marcos de S08, visitó el fondo de la mampara y el corte norte y regresó por la escalera. En la repetición final alcanzó 69/69 hitos y recorrió 245,78 m sin saltar. Llegó apoyado al corte y al origen en S07. |
| Persistencia y aislamiento | Se reabrió la escena guardada en previsualización. S08 tiene una instancia vinculada, 59 mallas locales y 63 elementos renderizados con colisión, con 58 MeshCollider y cinco BoxCollider. Se comprobaron nueve materiales compatibles, once texturas y doce focos. Las dependencias serializadas de Assets de la escena están dentro de Angelo. Se preservó la aparición de S01. La consola al salir de Play Mode se consultó sin borrar entradas. |

## S09 — Pasillo y ala superior

Raíz `Arquitectura_Angelo/S09_PasilloAlaSuperior`, prefab `Prefabs/Arquitectura/S09_PasilloAlaSuperior.prefab` y mallas `Models/Arquitectura/S09_Remates.asset`. Desde filtración, el pasillo recorre el exterior de la sala mecánica, gana 1,20 m en seis gradas y enlaza las salas superiores hasta el corte oeste. Se construyeron 90 paños de perímetro, nueve piezas para cinco trazados de tabiques y un frente de techo. Las dos uniones se resuelven con vanos abiertos.

| Comprobación | Resultado de la sesión |
| --- | --- |
| Planta y escala en primera persona | La cenital se cotejó con el plano para comprobar el codo de filtración, la recta, los entrantes del ala, los tabiques y la vuelta oeste. Se revisaron doce vistas de la cámara de PlayerAngelo a 60°, incluida la entrada desde S08, ambos extremos de las gradas, las salas y los dos sentidos del corte oeste. |
| Suelos y techos | En 8.506 muestras interiores, los rayos encontraron una superficie de apoyo y un techo a la cota esperada. Se midieron por separado las seis huellas, los dos rellanos y las dos caras de la junta con S08. En el corte oeste ambas losas terminan en Z = +42,90. |
| Muros y colisiones | Se comprobaron 1.632 caras verticales. En 92 juntas consecutivas el desfase horizontal máximo entre vértices fue inferior a 0,01 mm. Los 48 rayos hacia la mecánica, a tres alturas, dieron contra el cerramiento propio de S09. El paso interior entre tabiques mide 3,35 m. |
| Recorrido | En Play Mode, PlayerMovementAngelo recibió W sintética y giros dirigidos con su CharacterController. Alcanzó 83/83 hitos y recorrió 303,06 m desde filtración al extremo oeste y de regreso por ambas caras del tramo de gradas, sin saltos. Llegó apoyado en los dos extremos. |
| Guardado y referencias | Escena abierta inicialmente sin cambios pendientes. La previsualización de la escena guardada conservó el prefab vinculado, 120 renderizadores con su MeshCollider y referencias del kit, cinco materiales compatibles, doce texturas y 24 focos. Las dependencias de Assets de la escena pertenecen al módulo. La aparición permanece en S01. La consulta final de consola devolvió cero errores y advertencias. |

## S10 — Paso estrecho y conexión oeste

Raíz de escena `Arquitectura_Angelo/S10_PasoEstrechoConexionOeste`. El prefab `Prefabs/Arquitectura/S10_PasoEstrechoConexionOeste.prefab` y las mallas `Models/Arquitectura/S10_Remates.asset` forman el refugio, el tabique de entrada, el paso entre paredes y el corredor hasta B. Ambas uniones están confirmadas. La guía maestra registra sus bordes terminados, los marcadores y las cotas absolutas.

| Comprobación | Resultado de la sesión |
| --- | --- |
| Planta y cámara | Se cotejó una cenital de Unity con el plano. Coinciden el contorno noroeste del refugio, el tabique acodado, la boca sur, los quiebros del corredor y la llegada a B. Se inspeccionaron nueve vistas finales en Play Mode con la cámara de PlayerAngelo a 60°, incluidos el refugio y ambos sentidos del estrechamiento y de B. Se ajustaron dos focos para suavizar los puntos de luz sobre los muros próximos. |
| Superficies y uniones | 4.327 muestras interiores y 124 a ambos lados de las dos juntas confirmaron un único suelo y una única losa de techo a la cota prevista. Se midieron los 3,800 m de S09, los 1,650 m del paso interior y los 1,400 m entre jambas en B. |
| Remates y colisiones | 592 triángulos verticales de los 36 paños y dos frentes respondieron al impacto. En 33 encuentros se compararon 256 vértices de testas consecutivas, con diferencia máxima inferior a 0,001 mm. Se retiraron dos caras de canto coincidentes con los frentes de techo. En la comprobación final, los 138 rayos encontraron un solo frente en el plano esperado. |
| Puerta B | Se midieron 2,850 m al dintel, 1,140 m al eje del pomo y 1,273 m de franja recta con la hoja abierta. Las cajas orientadas de hoja y pomo se comprobaron contra el entorno de S06 y S10 en 93 posiciones de 0° a 92°, sin penetración detectada. |
| Recorrido | Con W sintética y giros dirigidos, PlayerMovementAngelo movió al jugador de la escena en pasos de 0,02 s. Alcanzó 71/71 hitos y recorrió 193,86 m desde S09, por el refugio y el corredor, hasta el interior de servicio y de vuelta. Se comprobó apoyo en ambos extremos. El recorrido se repitió después de corregir los cantos. |
| Guardado y alcance | La previsualización de la escena guardada confirmó una única instancia vinculada, 48 mallas con sus MeshCollider, cuatro materiales con shaders compatibles, nueve texturas y 15 focos. Las dependencias de Assets de escena y prefab pertenecen a Angelo. El jugador conserva la aparición de S01. La consola consultada al volver a edición devolvió cero errores y advertencias. |

## Próxima sesión

Las diez secciones arquitectónicas están construidas. S10 cierra el circuito S09–S10–S06. Queda para una sesión posterior el recorrido integral del nivel. Siguen pendientes de confirmación dos cotas interiores de S03 y una de S07, descritas en sus apartados.
