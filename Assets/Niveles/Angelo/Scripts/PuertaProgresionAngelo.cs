using System;
using UnityEngine;

namespace Juego.Niveles.Angelo
{
    [DisallowMultipleComponent]
    public sealed class PuertaProgresionAngelo : MonoBehaviour
    {
        [Serializable]
        private struct Hoja
        {
            public Transform transformacion;
            public Vector3 posicionCerrada;
            public Vector3 posicionAbierta;
            public Quaternion rotacionCerrada;
            public Quaternion rotacionAbierta;
            public bool girarSobreEje;
            public Vector3 eje;
        }

        [SerializeField] private Hoja[] hojas;
        [SerializeField, Min(.1f)] private float segundos = 1.2f;
        private float posicion;
        private float destino;

        public bool Abierta => posicion >= .999f;
        public bool Cerrada => posicion <= .001f;

        private void Awake() => AplicarPose();

        public void MoverA(float apertura) => destino = Mathf.Clamp01(apertura);

        private void Update()
        {
            if (posicion == destino)
                return;

            posicion = Mathf.MoveTowards(posicion, destino, Time.deltaTime / segundos);
            AplicarPose();
        }

        private void AplicarPose()
        {
            float progreso = Mathf.SmoothStep(0, 1, posicion);
            foreach (var hoja in hojas)
            {
                var rotacion = Quaternion.Slerp(hoja.rotacionCerrada, hoja.rotacionAbierta, progreso);
                var traslacion = hoja.girarSobreEje
                    ? hoja.eje + rotacion * Quaternion.Inverse(hoja.rotacionCerrada) * (hoja.posicionCerrada - hoja.eje)
                    : Vector3.Lerp(hoja.posicionCerrada, hoja.posicionAbierta, progreso);
                hoja.transformacion.SetLocalPositionAndRotation(traslacion, rotacion);
            }
        }
    }
}
