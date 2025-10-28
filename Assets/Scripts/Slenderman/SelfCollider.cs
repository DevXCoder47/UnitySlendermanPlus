using Player;
using UnityEngine;

namespace Slenderman
{
    public class SelfCollider : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;

        private Health healthScript;

        void Start() 
        {
            healthScript = playerCamera.GetComponent<Health>();
        }

        void OnTriggerEnter(UnityEngine.Collider other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                healthScript.TakeDamage(100);
            }
        }
    }
}
