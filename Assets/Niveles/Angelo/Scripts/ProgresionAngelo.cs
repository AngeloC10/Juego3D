using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Accion = Juego.Niveles.Angelo.PuntoProgresionAngelo.Accion;

namespace Juego.Niveles.Angelo
{
    [DefaultExecutionOrder(120)]
    [DisallowMultipleComponent]
    public sealed class ProgresionAngelo : MonoBehaviour
    {
        [Flags]
        public enum Pieza { Ninguna = 0, Manguera = 1, Filtro = 2, Modulo = 4 }
        private const Pieza PrimerasPiezas = Pieza.Manguera | Pieza.Filtro;
        private const Pieza TodasLasPiezas = PrimerasPiezas | Pieza.Modulo;

        [Serializable]
        private struct Vista
        {
            public string nombre;
            public Transform encuadre;
        }

        [SerializeField] private PlayerMovementAngelo jugador;
        [SerializeField] private CamaraAngelo mirada;
        [SerializeField] private PuertaProgresionAngelo entrada;
        [SerializeField] private PuertaProgresionAngelo[] accesosServicio;
        [SerializeField] private PuertaProgresionAngelo porton;
        [SerializeField] private PuertaProgresionAngelo tapaFiltro;
        [SerializeField] private Collider zonaTrasPorton;
        [SerializeField] private Transform finalCapitulo;
        [SerializeField] private Camera camaraVigilancia;
        [SerializeField] private Vista[] vistas;
        [SerializeField, Min(.5f)] private float alcance = 3f;
        [SerializeField] private UnityEvent alRecogerFiltro;
        [SerializeField] private UnityEvent alRecogerModulo;
        [SerializeField] private UnityEvent alAbrirSalida;
        [SerializeField] private UnityEvent alCompletarNivel;

        private readonly RaycastHit[] impactos = new RaycastHit[24];
        private RenderTexture imagenVigilancia;
        private PuntoProgresionAngelo foco;
        private string indicacion;
        private string aviso;
        private float avisoHasta;
        private bool entradaAbierta;
        private bool servicioAbierto;
        private bool filtroHabilitado;
        private bool vistaConsultada;
        private bool averiaDetectada;
        private bool abriendoSalida;
        private bool cerrandoSalida;
        private bool enVigilancia;
        private int vistaActual;
        private GUIStyle texto, titulo, tenue, centrado, reticula;
        private static readonly Color Fondo = new Color(.045f, .052f, .043f, .94f);
        private static readonly Color Acento = new Color(.80f, .87f, .66f);

        public Pieza Recogidas { get; private set; }
        public Pieza Instaladas { get; private set; }
        public bool Completado { get; private set; }

        private void Update()
        {
            if (cerrandoSalida && porton.Cerrada && !Completado &&
                Vector3.Distance(jugador.transform.position, finalCapitulo.position) <= 2f)
            {
                Completado = true;
                alCompletarNivel?.Invoke();
            }

            var teclado = Keyboard.current;
            if (Completado)
            {
                if (teclado != null && teclado.rKey.wasPressedThisFrame)
                    Reiniciar();
                return;
            }

            if (enVigilancia)
            {
                if (teclado == null)
                    return;
                if (teclado.escapeKey.wasPressedThisFrame || teclado.qKey.wasPressedThisFrame)
                {
                    SalirDeVigilancia();
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    return;
                }
                if (teclado.eKey.wasPressedThisFrame || teclado.rightArrowKey.wasPressedThisFrame)
                    CambiarVista(1);
                if (teclado.leftArrowKey.wasPressedThisFrame)
                    CambiarVista(-1);
                return;
            }

            foco = BuscarPunto();
            indicacion = foco ? Indicacion(foco.Tipo) : null;
            if (teclado != null && teclado.eKey.wasPressedThisFrame && foco && indicacion != null)
                Interactuar(foco);
        }

        private PuntoProgresionAngelo BuscarPunto()
        {
            var ojos = mirada.transform;
            int cantidad = Physics.RaycastNonAlloc(ojos.position, ojos.forward, impactos, alcance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            Collider primero = null;
            float distancia = alcance;
            for (int i = 0; i < cantidad; i++)
            {
                var impacto = impactos[i];
                if (impacto.distance >= distancia || impacto.collider.transform.IsChildOf(jugador.transform))
                    continue;
                if (impacto.collider.isTrigger && !impacto.collider.TryGetComponent<PuntoProgresionAngelo>(out _))
                    continue;
                primero = impacto.collider;
                distancia = impacto.distance;
            }
            return primero != null ? primero.GetComponentInParent<PuntoProgresionAngelo>() : null;
        }

        private string Indicacion(Accion accion)
        {
            var pieza = PiezaDe(accion);
            return accion switch
            {
                Accion.Entrada => entradaAbierta ? null : "Abrir puerta blanca",
                Accion.Vigilancia => "Consultar cámaras",
                Accion.ControlMecanico or Accion.InstalarModulo when abriendoSalida => null,
                Accion.InstalarModulo when Tiene(Recogidas, Pieza.Modulo) && !Tiene(Instaladas, Pieza.Modulo) =>
                    "Instalar módulo de control",
                Accion.ControlMecanico or Accion.InstalarModulo =>
                    Instaladas == TodasLasPiezas ? "Abrir portón" : "Consultar piezas pendientes",
                Accion.EquipoFiltracion => filtroHabilitado ? null : "Detener y abrir equipo de filtración",
                Accion.Servicio => servicioAbierto ? null : "Abrir acceso de servicio",
                Accion.CerrarSalida => abriendoSalida && porton.Abierta && !cerrandoSalida &&
                    zonaTrasPorton.bounds.Contains(jugador.transform.position) ? "Cerrar portón desde la salida" : null,
                _ when EsInstalacion(accion) => Tiene(Instaladas, pieza) ? null :
                    Tiene(Recogidas, pieza) ? "Instalar " + Nombre(pieza) : "Revisar conexión de " + Nombre(pieza),
                _ => "Recoger " + Nombre(pieza)
            };
        }

        private void Interactuar(PuntoProgresionAngelo punto)
        {
            var accion = punto.Tipo;
            switch (accion)
            {
                case Accion.Entrada:
                    entradaAbierta = true;
                    entrada.MoverA(1);
                    break;
                case Accion.Vigilancia:
                    EntrarAVigilancia();
                    break;
                case Accion.ControlMecanico:
                    AccionarPorton();
                    break;
                case Accion.InstalarModulo:
                    if (Tiene(Recogidas, Pieza.Modulo) && !Tiene(Instaladas, Pieza.Modulo))
                        Instalar(punto, Pieza.Modulo);
                    else
                        AccionarPorton();
                    break;
                case Accion.EquipoFiltracion:
                    filtroHabilitado = true;
                    tapaFiltro.MoverA(1);
                    MostrarAviso("Equipo detenido. Retira el cartucho.");
                    break;
                case Accion.Servicio:
                    if (Tiene(Recogidas, PrimerasPiezas))
                    {
                        servicioAbierto = true;
                        foreach (var acceso in accesosServicio)
                            acceso.MoverA(1);
                        MostrarAviso("Acceso de servicio abierto.");
                    }
                    else
                        MostrarAviso("Acceso bloqueado. Falta " + Nombres(PrimerasPiezas & ~Recogidas) + ".");
                    break;
                case Accion.CerrarSalida:
                    cerrandoSalida = true;
                    porton.MoverA(0);
                    break;
                default:
                    if (EsInstalacion(accion))
                        Instalar(punto, PiezaDe(accion));
                    else
                        Recoger(punto, PiezaDe(accion));
                    break;
            }
        }

        private void AccionarPorton()
        {
            if (abriendoSalida)
                return;

            if (Instaladas != TodasLasPiezas)
            {
                averiaDetectada = true;
                MostrarAviso("Portón bloqueado. Falta instalar " + Nombres(TodasLasPiezas & ~Instaladas) + ".");
                return;
            }

            abriendoSalida = true;
            porton.MoverA(1);
            alAbrirSalida?.Invoke();
        }

        private void Recoger(PuntoProgresionAngelo punto, Pieza pieza)
        {
            if (Tiene(Recogidas, pieza))
                return;
            if (pieza == Pieza.Filtro && !filtroHabilitado)
            {
                MostrarAviso("Detén y abre el equipo para retirar el cartucho.");
                return;
            }
            if (pieza == Pieza.Modulo && !servicioAbierto)
            {
                MostrarAviso("Abre el acceso de servicio primero.");
                return;
            }

            Recogidas |= pieza;
            punto.gameObject.SetActive(false);
            indicacion = null;
            MostrarAviso("Recogiste " + Nombre(pieza) + ".");
            if (pieza == Pieza.Filtro)
                alRecogerFiltro?.Invoke();
            if (pieza == Pieza.Modulo)
                alRecogerModulo?.Invoke();
        }

        private void Instalar(PuntoProgresionAngelo punto, Pieza pieza)
        {
            if (!Tiene(Recogidas, pieza))
            {
                MostrarAviso("Necesitas " + Nombre(pieza) + ".");
                return;
            }
            if (Tiene(Instaladas, pieza))
                return;

            Instaladas |= pieza;
            punto.PiezaInstalada.SetActive(true);
            MostrarAviso(Instaladas == TodasLasPiezas ? "Abre el portón desde el panel de control." :
                "Pieza instalada. Falta instalar " + Nombres(TodasLasPiezas & ~Instaladas) + ".");
        }

        private void EntrarAVigilancia()
        {
            if (imagenVigilancia == null)
            {
                imagenVigilancia = new RenderTexture(640, 360, 24) { name = "Vigilancia Angelo" };
                camaraVigilancia.targetTexture = imagenVigilancia;
            }
            vistaConsultada = true;
            enVigilancia = true;
            jugador.enabled = false;
            mirada.EstablecerControlManualPausado(true);
            vistaActual = 0;
            CambiarVista(0);
            camaraVigilancia.enabled = true;
        }

        private void CambiarVista(int paso)
        {
            vistaActual = (vistaActual + paso + vistas.Length) % vistas.Length;
            var encuadre = vistas[vistaActual].encuadre;
            camaraVigilancia.transform.SetPositionAndRotation(encuadre.position, encuadre.rotation);
        }

        private void SalirDeVigilancia()
        {
            if (!enVigilancia)
                return;
            enVigilancia = false;
            camaraVigilancia.enabled = false;
            jugador.enabled = true;
            mirada.EstablecerControlManualPausado(false);
        }

        private void OnDisable()
        {
            SalirDeVigilancia();
            if (imagenVigilancia == null)
                return;
            camaraVigilancia.targetTexture = null;
            imagenVigilancia.Release();
            Destroy(imagenVigilancia);
            imagenVigilancia = null;
        }

        private string Objetivo()
        {
            if (!entradaAbierta) return "Abre la puerta blanca";
            if (cerrandoSalida) return "Avanza hasta el fondo de la salida";
            if (abriendoSalida) return porton.Abierta ? "Cruza el portón y acciona el cierre" : "Espera a que se abra el portón";
            if (Instaladas == TodasLasPiezas) return "Abre el portón desde el panel de control";
            if (Recogidas == TodasLasPiezas)
            {
                if (!Tiene(Instaladas, Pieza.Manguera)) return "Instala la manguera en el generador de la sala mecánica";
                if (!Tiene(Instaladas, Pieza.Filtro)) return "Instala el filtro en la caja eléctrica de la sala mecánica";
                return "Instala el módulo en el panel de control";
            }
            if (!averiaDetectada && Recogidas == Pieza.Ninguna)
                return vistaConsultada ? "Localiza el portón por el pasillo principal" : "Busca el puesto de vigilancia";
            if (Tiene(Recogidas, PrimerasPiezas))
                return servicioAbierto ? "Recoge el módulo en el recinto lateral de servicio" : "Abre el acceso de servicio";
            return "Busca " + Nombres(PrimerasPiezas & ~Recogidas, true);
        }

        private void MostrarAviso(string mensaje)
        {
            aviso = mensaje;
            avisoHasta = Time.unscaledTime + 5f;
        }

        private static bool Tiene(Pieza conjunto, Pieza pieza) => (conjunto & pieza) == pieza;

        private static bool EsInstalacion(Accion accion) =>
            accion is Accion.InstalarManguera or Accion.InstalarFiltro or Accion.InstalarModulo;

        private static Pieza PiezaDe(Accion accion) => accion switch
        {
            Accion.Manguera or Accion.InstalarManguera => Pieza.Manguera,
            Accion.Filtro or Accion.InstalarFiltro => Pieza.Filtro,
            Accion.Modulo or Accion.InstalarModulo => Pieza.Modulo,
            _ => Pieza.Ninguna
        };

        private static string Nombre(Pieza pieza) => pieza switch
        {
            Pieza.Manguera => "manguera",
            Pieza.Filtro => "filtro",
            Pieza.Modulo => "módulo de control",
            _ => string.Empty
        };

        private static string Nombres(Pieza piezas, bool salas = false) => piezas switch
        {
            PrimerasPiezas => salas ? "la manguera en mantenimiento y el filtro en filtración" : "la manguera y el filtro",
            TodasLasPiezas => "la manguera, el filtro y el módulo",
            Pieza.Manguera | Pieza.Modulo => "la manguera y el módulo",
            Pieza.Filtro | Pieza.Modulo => "el filtro y el módulo",
            Pieza.Manguera => salas ? "la manguera en mantenimiento" : "la manguera",
            Pieza.Filtro => salas ? "el filtro en filtración" : "el filtro",
            _ => "el módulo de control"
        };

        private void Reiniciar()
        {
#if UNITY_EDITOR
            var parametros = new LoadSceneParameters(LoadSceneMode.Single);
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(gameObject.scene.path, parametros);
#else
            SceneManager.LoadScene(gameObject.scene.path);
#endif
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint)
                return;
            PrepararEstilos();
            float escala = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            float ancho = Screen.width / escala;
            float alto = Screen.height / escala;
            var matriz = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(escala, escala, 1));

            if (Completado)
            {
                Pintar(new Rect(0, 0, ancho, alto), Fondo);
                GUI.Label(new Rect(0, alto / 2 - 54, ancho, 42), "Capítulo completado", titulo);
                GUI.Label(new Rect(0, alto / 2 + 6, ancho, 32), "[R]  Volver al inicio", centrado);
            }
            else if (enVigilancia)
            {
                Pintar(new Rect(0, 0, ancho, alto), Fondo);
                float x = (ancho - 928) / 2;
                float y = (alto - 600) / 2;
                GUI.Label(new Rect(x, y, 600, 34), $"Vigilancia  /  {vistaActual + 1:00}   {vistas[vistaActual].nombre}", texto);
                GUI.DrawTexture(new Rect(x, y + 42, 928, 522), imagenVigilancia, ScaleMode.ScaleToFit);
                GUI.Label(new Rect(x, y + 569, 928, 30), "[←] [→]  Cambiar cámara     [E]  Siguiente     [Q]  Volver", tenue);
            }
            else
            {
                Pintar(new Rect(28, 28, 560, 73), Fondo);
                Pintar(new Rect(28, 28, 3, 73), Acento);
                GUI.Label(new Rect(44, 37, 525, 27), Objetivo(), texto);
                GUI.Label(new Rect(44, 66, 525, 24),
                    $"Manguera {EstadoPieza(Pieza.Manguera)}    ·    Filtro {EstadoPieza(Pieza.Filtro)}    ·    Módulo {EstadoPieza(Pieza.Modulo)}", tenue);
                GUI.Label(new Rect(ancho / 2 - 12, alto / 2 - 12, 24, 24), "•", reticula);
                if (indicacion != null)
                    RotuloCentrado(ancho, alto / 2 + 25, "[E]  " + indicacion, centrado);
                if (Time.unscaledTime < avisoHasta)
                    RotuloCentrado(ancho, alto - 90, aviso, centrado);
            }

            GUI.matrix = matriz;
        }

        private string EstadoPieza(Pieza pieza) =>
            Tiene(Instaladas, pieza) ? "instalada" : Tiene(Recogidas, pieza) ? "recogida" : "pendiente";

        private void RotuloCentrado(float ancho, float y, string mensaje, GUIStyle estilo)
        {
            float anchoCaja = estilo.CalcSize(new GUIContent(mensaje)).x + 38;
            var caja = new Rect((ancho - anchoCaja) / 2, y, anchoCaja, 40);
            Pintar(caja, Fondo);
            GUI.Label(caja, mensaje, estilo);
        }

        private void PrepararEstilos()
        {
            if (texto != null)
                return;
            texto = CrearEstilo(18, Color.white, TextAnchor.MiddleLeft);
            titulo = CrearEstilo(34, Color.white, TextAnchor.MiddleCenter);
            tenue = CrearEstilo(15, Acento, TextAnchor.MiddleLeft);
            centrado = CrearEstilo(18, Color.white, TextAnchor.MiddleCenter);
            reticula = CrearEstilo(18, Acento, TextAnchor.MiddleCenter);
        }

        private static GUIStyle CrearEstilo(int tamano, Color color, TextAnchor ancla)
        {
            var estilo = new GUIStyle(GUI.skin.label) { fontSize = tamano, alignment = ancla };
            estilo.normal.textColor = color;
            return estilo;
        }

        private static void Pintar(Rect rect, Color color)
        {
            var anterior = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = anterior;
        }
    }
}
