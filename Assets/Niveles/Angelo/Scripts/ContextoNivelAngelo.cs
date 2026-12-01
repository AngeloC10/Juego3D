using UnityEngine;

namespace Juego.Niveles.Angelo
{
    /// <summary>Contains the legacy shop HUD while this level is loaded.</summary>
    [DisallowMultipleComponent]
    public sealed class ContextoNivelAngelo : MonoBehaviour
    {
        private GameObject hudAutomaticoTienda;
        private bool restaurarHudAlSalir;

        private void Start()
        {
            // The existing shop bootstrap creates this persistent object in every
            // scene. Hide only that automatic HUD, and only for this level.
            hudAutomaticoTienda = GameObject.Find("HUD_Tienda_Auto");
            if (hudAutomaticoTienda == null) return;
            restaurarHudAlSalir = hudAutomaticoTienda.activeSelf;
            hudAutomaticoTienda.SetActive(false);
        }

        private void OnDestroy()
        {
            if (restaurarHudAlSalir && hudAutomaticoTienda != null)
                hudAutomaticoTienda.SetActive(true);
        }
    }
}