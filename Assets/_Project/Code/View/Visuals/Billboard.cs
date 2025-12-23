using UnityEngine;

namespace AetherDuel.View.Visuals
{
    /// <summary>
    /// Hace que el objeto mire siempre a la cámara principal.
    /// Esencial para el estilo HD-2D (Sprites en mundo 3D).
    /// </summary>
    public class Billboard : MonoBehaviour
    {
        private Camera _mainCamera;

        private void Start()
        {
            _mainCamera = Camera.main;
        }

        private void LateUpdate()
        {
            if (_mainCamera != null)
            {
                // Girar para mirar en la misma dirección que la cámara
                transform.rotation = _mainCamera.transform.rotation;
            }
        }
    }
}