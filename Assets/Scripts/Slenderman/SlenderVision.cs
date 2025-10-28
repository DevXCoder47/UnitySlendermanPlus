using Player;
using UnityEngine;

namespace Slenderman
{
    public class SlenderVision : MonoBehaviour
    {
        [SerializeField] private GameObject target;
        [SerializeField] private Camera playerCamera;

        private Health healthScript;
        private float healthChangeInterval = 0.05f;
        private float timeSinceLastChange = 0f;

        void Start()
        {
            healthScript = playerCamera.GetComponent<Health>();
        }

        void Update()
        {
            timeSinceLastChange += Time.deltaTime;

            if (timeSinceLastChange >= healthChangeInterval)
            {
                RaycastHit hit;
                Vector3 directionToTarget = target.transform.position - transform.position;

                int layerMask = LayerMask.GetMask("Default");

                if (Physics.Raycast(transform.position, directionToTarget.normalized, out hit, 1000f, layerMask))
                {
                    if (hit.collider.gameObject == target)
                    {
                        healthScript.TakeDamage(1);
                    }
                }

                timeSinceLastChange = 0f;
            }
        }
    }
}
