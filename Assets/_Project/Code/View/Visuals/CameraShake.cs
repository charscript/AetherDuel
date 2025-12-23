using UnityEngine;
using System.Collections;

namespace AetherDuel.View.Visuals
{
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        private Vector3 _originalPos;

        private void Awake()
        {
            Instance = this;
            _originalPos = transform.localPosition;
        }

        public void Shake(float duration, float magnitude)
        {
            StartCoroutine(ShakeRoutine(duration, magnitude));
        }

        private IEnumerator ShakeRoutine(float duration, float magnitude)
        {
            float elapsed = 0.0f;

            while (elapsed < duration)
            {
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;

                transform.localPosition = new Vector3(_originalPos.x + x, _originalPos.y + y, _originalPos.z);

                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = _originalPos;
        }
    }
}