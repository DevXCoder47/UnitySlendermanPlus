using Player;
using UnityEngine;

namespace Player
{
    public class PlayerVision : MonoBehaviour
    {
        [SerializeField] private GameObject target;
        [SerializeField] private float minDamage;   // минимальный урон за тик
        [SerializeField] private float maxDamage;  // максимальный урон (в упор)
        [SerializeField] private float maxDistance; // на каком расстоянии урон минимален

        private Camera cam;
        private Health healthScript;
        private float healthChangeInterval = 0.05f;
        private float timeSinceLastChange = 0f;

        void Start()
        {
            cam = GetComponent<Camera>();
            healthScript = cam.GetComponent<Health>();
        }

        void Update()
        {
            timeSinceLastChange += Time.deltaTime;

            if (timeSinceLastChange >= healthChangeInterval)
            {
                if (IsTargetVisible(out float distance))
                {
                    // Чем ближе Слендермен, тем больше урон
                    float t = Mathf.Clamp01(distance / maxDistance); // 0 — рядом, 1 — далеко
                    float damage = Mathf.Lerp(maxDamage, minDamage, t); // линейная интерполяция
                    healthScript.TakeDamage(damage * Time.deltaTime * (1f / healthChangeInterval));
                }
                else
                {
                    // Медленное восстановление
                    healthScript.ReplenishHealth(0.5f);
                }

                timeSinceLastChange = 0f;
            }
        }

        bool IsTargetVisible(out float distance)
        {
            distance = Mathf.Infinity;
            if (!target) return false;

            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(cam);
            Collider targetCollider = target.GetComponent<Collider>();
            if (!targetCollider) return false;

            bool isInView = GeometryUtility.TestPlanesAABB(planes, targetCollider.bounds);
            if (!isInView) return false;

            RaycastHit hit;
            Vector3 directionToTarget = target.transform.position - cam.transform.position;
            distance = directionToTarget.magnitude;

            int layerMask = LayerMask.GetMask("Default");

            if (Physics.Raycast(cam.transform.position, directionToTarget.normalized, out hit, 1000f, layerMask))
            {
                if (hit.collider.gameObject == target)
                {
                    return true; // виден напрямую
                }
            }
            return false;
        }
    }
}
