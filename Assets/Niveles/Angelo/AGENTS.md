# Instrucciones para agentes — Nivel de Angelo

## Alcance

Este módulo pertenece a un juego desarrollado por cuatro integrantes. Angelo desarrolla su nivel de forma independiente. Las escenas existentes `SampleScene` y `NIvelHarold`, sus recursos y los niveles de los otros integrantes no forman parte de este módulo.

La única ubicación autorizada para crear, modificar, mover o eliminar archivos durante tareas de este nivel es:

`Assets/Niveles/Angelo/`

Esta regla incluye scripts, escenas, prefabs, modelos, materiales, animaciones, texturas, audio, documentos y archivos `.meta`. No reorganizar ni limpiar otras carpetas como parte de una tarea local.

## Objetivo de calidad: nivel jugable con acabado profesional

El usuario espera un nivel jugable, coherente y con acabado profesional. No presentar un prototipo, una demostración técnica o un conjunto de objetos colocados como si fuera una entrega terminada.

Aplicar este estándar al alcance de cada petición: una tarea de iluminación debe terminar con iluminación cuidada y verificada; una interacción debe tener estados y respuesta completos. No ampliar una petición pequeña hasta construir todo el juego ni declarar terminado el nivel por haber completado una parte.

Los blockouts y placeholders pueden ser pasos internos de validación, pero no son el resultado final salvo petición expresa del usuario. Si faltan recursos esenciales para el acabado pedido, identificar exactamente cuáles faltan, su impacto y qué parte queda pendiente.

## Método de trabajo con los recursos del usuario

El usuario coloca sus modelos, texturas, materiales, animaciones, sonidos y otros assets en las carpetas de este módulo; después indica al agente qué quiere conseguir. El agente debe integrarlos directamente con criterio de diseño, arte y desarrollo.

1. **Inspeccionar antes de construir.** Revisar los recursos realmente disponibles: escala, pivotes, materiales, compatibilidad con URP, animaciones, colisiones y dependencias cuando afecten a la tarea. Inspeccionar en Unity los assets visuales relevantes; no determinar su uso solo por el nombre.
2. **Seleccionar con intención.** Elegir los recursos que apoyen el objetivo y la ambientación. No colocar todos los assets por obligación ni mezclar estilos para llenar espacios. Reutilizar los recursos adecuados antes de recrearlos con geometría genérica.
3. **Resolver el encargo.** Definir una composición, recorrido o comportamiento coherentes con las instrucciones. Resolver decisiones técnicas y ajustes rutinarios autónomamente. Preguntar solo por decisiones esenciales que no puedan inferirse; no inventar historia, enemigos, objetivos o mecánicas importantes sin respaldo en la petición.
4. **Integrar y terminar.** Preparar prefabs reutilizables cuando aporten valor, ajustar referencias, colisiones y presentación, y completar la tarea dentro del módulo. No dejar al usuario pasos manuales que el agente pueda realizar con las herramientas disponibles.
5. **Comprobar y corregir.** Verificar el resultado en Unity y corregir los defectos encontrados antes de declarar terminada la tarea. Aplicar los criterios de aceptación pertinentes de este archivo.
6. **Registrar continuidad.** Actualizar `ESTADO_NIVEL.md` con los recursos principales utilizados y su función, las decisiones, las verificaciones y los faltantes concretos. Evitar inventarios enormes sin utilidad.

No descargar, comprar, generar ni incorporar paquetes o assets externos por iniciativa propia. Explicar los faltantes y esperar la indicación del usuario cuando sean necesarios. Se permite crear dentro del módulo los scripts, materiales locales, prefabs, colliders y elementos funcionales necesarios para implementar el encargo con los recursos suministrados.

La geometría simple puede formar parte de un acabado intencional; no utilizarla como sustituto descuidado de un recurso disponible o esencial. No alterar destructivamente las fuentes aportadas: conservar sus `.meta` y su procedencia, y preferir copias o derivados locales claramente identificados cuando se necesiten ajustes.

## Criterios de aceptación del trabajo

Aplicar los criterios relevantes para la petición, sin exigir una auditoría completa del nivel por una edición documental o un cambio menor.

| Área | Condición de aceptación |
| --- | --- |
| Diseño jugable | Recorrido y acciones con propósito, sin bloqueos involuntarios ni elementos necesarios inaccesibles. Para entregar un nivel completo: inicio, progresión y final definidos por el encargo. |
| Composición | Escala y proporciones coherentes, colocación intencional, materiales compatibles; sin objetos flotantes, atraviesos, z-fighting ni huecos involuntarios. Cuidar las repeticiones modulares visibles. |
| Iluminación y efectos | Atmósfera coherente, orientación y acciones legibles, sombras y exposición controladas. No confundir oscuridad ilegible con terror. Sin VHS salvo petición expresa. |
| Movimiento y cámara | Sin enganches, atraviesos, vibraciones o giros involuntarios introducidos; encuadre y brazos correctos, controles y efectos coherentes. |
| Interacción e interfaz | Acciones consistentes, indicaciones claras cuando hagan falta, estados completos y respuesta perceptible; contemplar repetición, cancelación o reinicio cuando corresponda. Sin textos de prueba ni HUD ajeno visible. |
| Audio | Sonidos pertinentes y equilibrados, espacialización adecuada; sin clipping evidente, cortes involuntarios, bucles defectuosos ni fuentes duplicadas. |
| Código | Componentes comprensibles, referencias explícitas, configuración útil y limpieza de eventos y objetos. Sin errores silenciados ni infraestructura innecesaria. |
| Rendimiento | Evitar búsquedas globales por frame, asignaciones o instanciaciones repetidas evitables y costes visuales desproporcionados. Medir con Unity cuando la tarea lo requiera; no afirmar FPS u optimización sin evidencia y contexto del equipo. |
| Aislamiento | Archivos dentro del módulo, dependencias controladas y ningún cambio no autorizado a otros niveles o ajustes globales. |
| Presentación | Escena y prefabs guardados, nombres y jerarquía claros; sin pruebas temporales ni placeholders involuntarios en la parte entregada. |

Si se cambian composición, materiales, iluminación, cámara o efectos visibles, inspeccionar el resultado renderizado desde puntos representativos y corregir defectos evidentes. La jerarquía y los valores del Inspector no sustituyen la revisión visual.

Si se cambia jugabilidad, comprobar en Play Mode la entrada, el resultado de la acción y los estados posteriores relevantes. Confirmar que el juego avanza realmente: entrar a Play Mode o capturar una imagen aislada no demuestra funcionamiento. Para entregar un nivel completo, comprobar su flujo de inicio a fin. Registrar las partes no verificadas si una limitación impide la prueba.

No calificar una entrega como profesional, optimizada, lista para producción o completa solo porque compila. Informar de lo implementado, lo comprobado y las limitaciones reales. Una tarea parcial puede estar terminada dentro de su alcance sin que lo esté el nivel completo.

## Al comenzar cada prompt

1. Leer este archivo y `ESTADO_NIVEL.md` antes de trabajar. Respetar también las instrucciones del repositorio y del usuario.
2. Revisar el estado real de los archivos y `git status --short`. Registrar qué cambios ya existían; no atribuirse ni deshacer trabajo ajeno.
3. Consultar únicamente la información necesaria. Se permite leer archivos externos al módulo para entender dependencias; esa lectura no autoriza modificarlos.
4. Verificar que las rutas de destino estén dentro de `Assets/Niveles/Angelo/`. No confiar solo en el nombre de una carpeta o en la escena seleccionada.

## Límites de modificación

- No modificar otras carpetas de `Assets`, otros niveles, el `AGENTS.md` raíz, `Packages`, `ProjectSettings` ni la configuración global del repositorio.
- No editar los originales de movimiento, cámara, brazos, interacción, tienda ni HUD. Trabajar con las copias de Angelo.
- No cambiar versiones de Unity, paquetes, renderizadores URP, shaders compartidos, Input Actions compartidas, tags, layers, físicas globales ni la lista u orden de escenas de compilación.
- No aplicar cambios al prefab base de otro integrante ni a recursos compartidos. Evitar `Apply All` sobre instancias con origen externo.
- Si una solicitud requiere realmente cambiar un archivo externo, explicar la ruta, el motivo y el impacto, y obtener autorización específica del usuario para esa excepción. Continuar mientras tanto con el trabajo local que sí sea posible.
- No restaurar ni normalizar archivos ajenos automáticamente, aunque Unity los haya marcado como modificados. Revisar la diferencia y comunicarla sin sobrescribir cambios preexistentes.

## Independencia de los recursos y del código

- Mantener dentro del módulo los recursos propios que se necesite modificar. Una copia de un prefab no copia automáticamente sus scripts, materiales ni animaciones; una variante conserva dependencia de su padre.
- Al incorporar recursos externos, copiar a la carpeta apropiada y reasignar sus referencias. No alterar el original. Conservar las licencias y los créditos necesarios.
- Evitar referencias desde las escenas y prefabs de Angelo hacia recursos exclusivos de otros niveles. Los paquetes y la configuración global siguen siendo compartidos y no se duplican como parte del nivel.
- Usar el namespace `Juego.Niveles.Angelo` y el ensamblado `Scripts/Juego.Niveles.Angelo.asmdef`. Mantener los nombres de archivo y clase de los componentes coherentes.
- No añadir dependencias de código hacia `Mundo1`, `Tienda` o clases de otros integrantes. Las referencias de paquetes nuevas deben agregarse solo al ensamblado local y cuando ya estén disponibles en el proyecto.
- Evitar búsquedas globales cuando se puedan asignar referencias locales. Cualquier suscripción, estado estático, objeto persistente o efecto global introducido debe tener un ciclo de vida definido y limpieza al salir del nivel.
- No introducir efectos VHS, REC, ruido de cinta ni interfaz de videograbadora salvo nueva petición expresa del usuario.

## Trabajo en Unity

- Priorizar siempre MCP Unity (`mcpunity` / `unityMCP`). Si no está disponible o no permite una operación necesaria, informar del motivo y del método alternativo eficiente antes de usarlo.
- Verificar la instancia y la ruta del proyecto antes de operar. Verificar la ruta de la escena antes de editar o guardar.
- No guardar, cerrar ni descartar cambios pendientes de escenas ajenas. Evitar guardados globales de assets cuando baste con guardar los recursos locales concretos.
- Crear y editar escenas y prefabs mediante Unity. Mantener sus `.meta`; no regenerar GUID ni editar YAML manualmente como primer recurso.
- Tras modificar scripts, esperar la compilación y leer la consola antes de utilizar sus componentes. No borrar la consola.
- Los objetos temporales de validación deben desaparecer al terminar. No dejar suelos, dispositivos de entrada, pruebas, callbacks ni ajustes temporales guardados por accidente.
- La excepción local existente `ContextoNivelAngelo` oculta el objeto automático `HUD_Tienda_Auto` durante este nivel y restaura su estado al salir. Mantener esta contención local; no editar el bootstrap de la tienda.

## Verificación y Git

- Ejecutar verificaciones proporcionales al cambio. Diferenciar compilación, inspección, pruebas de componentes en Play Mode y prueba manual completa.
- Cuando se cambien referencias o se importen recursos, comprobar dependencias de la escena y del prefab. Documentar cualquier dependencia externa necesaria y su motivo.
- Antes de terminar, revisar `git status` y las diferencias. Los cambios propios deben limitarse al módulo. Señalar los cambios externos preexistentes o producidos por el Editor sin ocultarlos.
- No ejecutar `git reset`, `git clean`, restauraciones masivas ni movimientos destructivos. No hacer commits, merges, pushes ni cambiar de rama salvo que la tarea lo solicite.
- Si se autoriza un commit, seleccionar rutas concretas del módulo y sus `.meta`; no usar `git add .` ni incluir trabajo ajeno.

## Actualización obligatoria al terminar cada prompt

Antes de la respuesta final de **cada prompt relacionado con este nivel**, incluso si fue solo análisis o no hubo cambios de código, actualizar `ESTADO_NIVEL.md` una vez para reflejar el resultado real.

1. Actualizar fecha, última tarea, estado actual y archivos relevantes.
2. Registrar qué cambió o indicar expresamente que no hubo cambios funcionales.
3. Anotar verificaciones ejecutadas y sus resultados. No presentar comprobaciones históricas como si se hubieran repetido en el prompt actual.
4. Mantener decisiones, limitaciones, bloqueos y pendientes vigentes. Retirar o corregir información que haya quedado obsoleta.
5. Indicar el siguiente paso recomendado, sin iniciarlo si no fue solicitado.
6. Añadir una entrada breve al historial y conservar como máximo las diez entradas más recientes.

Si una tarea queda incompleta, falla o se interrumpe y todavía se puede escribir, registrar ese resultado; no marcarla como terminada. Si no es posible actualizar el documento, comunicarlo al usuario.

Esta actualización es una obligación del agente al cerrar la tarea; no presupone un proceso automático ejecutándose en segundo plano.
