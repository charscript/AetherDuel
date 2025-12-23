using UnityEngine;
using TMPro;

namespace AetherDuel.View.Visuals
{
    public class DamagePopup : MonoBehaviour
    {
        private TextMeshPro _textMesh;
        private float _disappearTimer;
        private Color _textColor;
        private Vector3 _moveVector;

        private const float DISAPPEAR_TIMER_MAX = 1f;

        private void Awake()
        {
            _textMesh = GetComponent<TextMeshPro>();
        }

        public void Setup(int damageAmount)
        {
            _textMesh.text = damageAmount.ToString();
            _textColor = _textMesh.color;
            _disappearTimer = DISAPPEAR_TIMER_MAX;
            
            // Movimiento: Salto hacia un lado aleatorio
            float moveX = Random.Range(-1.5f, 1.5f);
            _moveVector = new Vector3(moveX, 3f, 0) * 1.5f; 

            // Escala inicial (Efecto POP)
            transform.localScale = Vector3.one * 1.5f;

            // Asegurar que se vea por encima de todo (Sorting)
            _textMesh.sortingOrder = 500;
        }

        private void Update()
        {
            // Moverse
            transform.position += _moveVector * Time.deltaTime;
            _moveVector -= _moveVector * 5f * Time.deltaTime; // Fricción

            // Efecto de escala: vuelve a su tamaño normal suavemente
            if (transform.localScale.x > 1f)
            {
                transform.localScale -= Vector3.one * 2f * Time.deltaTime;
            }

            // Desvanecerse... (resto del código igual)
            _disappearTimer -= Time.deltaTime;
            if (_disappearTimer < 0)
            {
                // Velocidad de desvanecimiento
                float disappearSpeed = 3f;
                _textColor.a -= disappearSpeed * Time.deltaTime;
                _textMesh.color = _textColor;

                if (_textColor.a < 0)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}