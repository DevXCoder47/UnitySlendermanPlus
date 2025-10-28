using Management;
using System.Collections;
using TMPro;
using UnityEngine;

namespace Player
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private float maxHealth;
        [SerializeField] private TMP_Text info;
        [SerializeField] GameObject player;
        [SerializeField] Camera playerCamera;

        private FirstPersonMovement movementScript;
        private PlayerVision visionScript;
        private float currentHealth;

        void Start()
        {
            movementScript = player.GetComponent<FirstPersonMovement>();
            visionScript = playerCamera.GetComponent<PlayerVision>();
            currentHealth = maxHealth;
            info.text = $"{currentHealth}/{maxHealth} hp";
        }

        void Update()
        {
            if (currentHealth > 0) { info.text = $"{currentHealth}/{maxHealth} hp"; }
        }
        public void TakeDamage(float damage)
        {
            currentHealth -= damage;
            if (currentHealth < 0) currentHealth = 0;
            if (currentHealth == 0) 
            {
                info.text = "You lost";
                movementScript.enabled = false;
                visionScript.enabled = false;
                EventBus.RaisePlayerIsDead();
                StartCoroutine(GameOver());
            } 
        }

        public void ReplenishHealth(float amount) 
        {
            currentHealth += amount;
            if (currentHealth > maxHealth) currentHealth = maxHealth;
        }

        private IEnumerator GameOver()
        {
            yield return new WaitForSeconds(2f);
            GameManager.RestartScene();
        }
    }
}
