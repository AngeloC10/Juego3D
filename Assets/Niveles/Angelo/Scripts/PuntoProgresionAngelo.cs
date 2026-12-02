using UnityEngine;

namespace Juego.Niveles.Angelo
{
    [DisallowMultipleComponent]
    public sealed class PuntoProgresionAngelo : MonoBehaviour
    {
        public enum Accion
        {
            Entrada, Vigilancia, ControlMecanico, Manguera, EquipoFiltracion, Filtro, Servicio,
            Modulo, InstalarManguera, InstalarFiltro, InstalarModulo, CerrarSalida
        }

        [SerializeField] private Accion accion;
        [SerializeField] private GameObject piezaInstalada;

        public Accion Tipo => accion;
        public GameObject PiezaInstalada => piezaInstalada;
    }
}
