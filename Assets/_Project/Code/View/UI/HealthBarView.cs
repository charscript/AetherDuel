using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace AetherDuel.View.UI
{
    public class HealthBarView : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private Image _fillImage;     // La barra roja/verde
        [SerializeField] private Image _ghostImage;    // La barra blanca de fondo (daño reciente)
        
        [Header("Settings")]
        [SerializeField] private float _fillSpeed = 5f;
        [SerializeField] private float _ghostDelay = 0.5f;
        [SerializeField] private float _ghostSpeed = 2f;

        private float _targetFillAmount = 1f;
        private Coroutine _ghostRoutine;

        public void Initialize(float current, float max)
        {
            _targetFillAmount = current / max;
            _fillImage.fillAmount = _targetFillAmount;
            if (_ghostImage != null) _ghostImage.fillAmount = _targetFillAmount;
        }

        public void SetHealth(float current, float max)
        {
            _targetFillAmount = Mathf.Clamp01(current / max);
            
            // Si hay daño, iniciamos la rutina del fantasma
            if (_ghostRoutine != null) StopCoroutine(_ghostRoutine);
            _ghostRoutine = StartCoroutine(AnimateBars());
        }

        private IEnumerator AnimateBars()
        {
            // 1. La barra principal baja rápido
            while (Mathf.Abs(_fillImage.fillAmount - _targetFillAmount) > 0.001f)
            {
                _fillImage.fillAmount = Mathf.Lerp(_fillImage.fillAmount, _targetFillAmount, Time.deltaTime * _fillSpeed);
                yield return null;
            }
            _fillImage.fillAmount = _targetFillAmount;

            // 2. Esperamos un momento para que el jugador vea el daño (la parte blanca)
            yield return new WaitForSeconds(_ghostDelay);

            // 3. La barra fantasma baja suavemente hasta alcanzar a la principal
            while (_ghostImage != null && Mathf.Abs(_ghostImage.fillAmount - _targetFillAmount) > 0.001f)
            {
                _ghostImage.fillAmount = Mathf.Lerp(_ghostImage.fillAmount, _targetFillAmount, Time.deltaTime * _ghostSpeed);
                yield return null;
            }
            if (_ghostImage != null) _ghostImage.fillAmount = _targetFillAmount;
        }
    }
}