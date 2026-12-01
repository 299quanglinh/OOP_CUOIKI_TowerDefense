using System.Collections;
using UnityEngine;

namespace TowerDefense.Presentation
{
    // Đặt trên Visual có tâm ở chân tháp. Chỉ phần hình thay đổi kích thước.
    public class TowerBuildBounce : MonoBehaviour
    {
        private const float RiseTime = 0.12f;
        private const float SettleTime = 0.08f;
        private Vector3 restingScale;

        private void Awake()
        {
            restingScale = transform.localScale;
            transform.localScale = restingScale * 0.85f;
        }

        private IEnumerator Start()
        {
            float elapsed = 0f;
            while (elapsed < RiseTime + SettleTime)
            {
                float scale = elapsed < RiseTime
                    ? Mathf.SmoothStep(0.85f, 1.05f, elapsed / RiseTime)
                    : Mathf.SmoothStep(1.05f, 1f, (elapsed - RiseTime) / SettleTime);
                transform.localScale = restingScale * scale;
                yield return null;
                elapsed += Time.deltaTime;
            }

            transform.localScale = restingScale;
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            transform.localScale = restingScale;
        }
    }
}
