using UnityEngine;
using AetherDuel.Core.Combat;
using AetherDuel.View.Visuals;
using AetherDuel.View.UI;
using System.Collections;

namespace AetherDuel.View.Battle
{
    public class UnitView : MonoBehaviour
    {
        private Unit _linkedUnit;
        private GameObject _damagePopupPrefab;
        private HealthBarView _healthBar;
        private Vector3 _originalPosition;

        public Unit Unit => _linkedUnit;

        public void Initialize(Unit unit)
        {
            _linkedUnit = unit;
            gameObject.name = $"UnitView_{unit.Name}";
            _originalPosition = transform.position;
            _damagePopupPrefab = Resources.Load<GameObject>("Prefabs/DamagePopup");

            CreateHealthBar();
        }

        private void CreateHealthBar()
        {
            var prefab = Resources.Load<GameObject>("Prefabs/UI/AAA_HealthBar");
            if (prefab == null) return;

            GameObject canvasObj = new GameObject("UnitCanvas");
            canvasObj.transform.SetParent(transform);
            canvasObj.transform.localPosition = new Vector3(0, 1.4f, 0); 
            
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            canvas.sortingOrder = 100;
            
            RectTransform canvasRT = canvasObj.GetComponent<RectTransform>();
            canvasRT.sizeDelta = new Vector2(2, 1);
            canvasObj.transform.localScale = Vector3.one * 0.02f;

            canvasObj.AddComponent<Billboard>();

            GameObject barObj = Instantiate(prefab, canvasObj.transform);
            _healthBar = barObj.GetComponent<HealthBarView>();
            _healthBar.Initialize(_linkedUnit.CurrentHP, _linkedUnit.MaxHP);
        }

        public IEnumerator PlayAttackSequence(UnitView target, System.Action onHit)
        {
            Vector3 targetPos = target.transform.position;
            Vector3 dashDirection = (targetPos - transform.position).normalized;
            Vector3 attackPos = targetPos - dashDirection * 0.8f;

            yield return MoveTowards(attackPos, 0.15f);

            onHit?.Invoke();
            
            yield return new WaitForSeconds(0.05f);

            yield return MoveTowards(_originalPosition, 0.25f);
        }

        private IEnumerator MoveTowards(Vector3 target, float duration)
        {
            Vector3 startPos = transform.position;
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float percent = elapsed / duration;
                transform.position = Vector3.Lerp(startPos, target, percent);
                yield return null;
            }
            transform.position = target;
        }

        public void ShowDamage(int amount)
        {
            if (_healthBar != null)
            {
                _healthBar.SetHealth(_linkedUnit.CurrentHP, _linkedUnit.MaxHP);
            }

            if (_damagePopupPrefab == null) return;
            
            Vector3 spawnPos = transform.position + Vector3.up * 0.8f;
            GameObject popupObj = Instantiate(_damagePopupPrefab, spawnPos, Quaternion.identity);
            var popupScript = popupObj.GetComponent<DamagePopup>();
            if (popupScript != null) popupScript.Setup(amount);
        }
    }
}