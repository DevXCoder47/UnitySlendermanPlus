using Management;
using System.Collections;
using TMPro;
using UnityEngine;

namespace Player
{
    public class PageManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera playerCamera;
        [SerializeField] private GameObject slender;
        [SerializeField] private TMP_Text pageInfo;
        [SerializeField] private int maxPages;

        [Header("Raycast Settings")]
        [SerializeField] private float pickupDistance;

        private GameObject nearestPage;
        private int currentPages = 0;
        private bool canPickup = false;
        private Teleportation teleportationScript;

        void Start()
        {
            teleportationScript = slender.GetComponent<Teleportation>();
        }

        void Update()
        {
            if (Input.GetMouseButtonDown(0)) 
            {
                TryPickupPage();
            }
        }

        private void TryPickupPage()
        {
            // Проверяем, можно ли подбирать
            if (!canPickup) return;

            // Луч из центра камеры
            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, pickupDistance))
            {
                if (hit.collider.CompareTag("Page"))
                {
                    currentPages++;
                    // Подобрали страницу
                    if (!slender.activeSelf) slender.SetActive(true);
                    switch (currentPages)
                    {
                        case 1: teleportationScript.ScanRadius = 100; teleportationScript.TimeBetweenTeleportations = 10; break;
                        case 2: teleportationScript.ScanRadius = 90; teleportationScript.TimeBetweenTeleportations = 9; break;
                        case 3: teleportationScript.ScanRadius = 80; teleportationScript.TimeBetweenTeleportations = 8; break;
                        case 4: teleportationScript.ScanRadius = 70; teleportationScript.TimeBetweenTeleportations = 7; break;
                        case 5: teleportationScript.ScanRadius = 60; teleportationScript.TimeBetweenTeleportations = 6; break;
                        case 6: teleportationScript.ScanRadius = 50; teleportationScript.TimeBetweenTeleportations = 5; break;
                        case 7: teleportationScript.ScanRadius = 30; teleportationScript.TimeBetweenTeleportations = 3; break;
                    }
                    StartCoroutine(ShowText());
                    // Удаляем страницу из мира
                    Destroy(nearestPage);
                    canPickup = false;
                    nearestPage = null;

                    if (currentPages == maxPages)
                    {
                        GameManager.FinishGame();
                    }
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("PageZone"))
            {
                canPickup = true;
                nearestPage = other.gameObject;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("PageZone"))
            {
                canPickup = false;
                nearestPage = null;
            }
        }

        private IEnumerator ShowText()
        {
            pageInfo.text = $"{currentPages}/{maxPages}";
            yield return new WaitForSeconds(3f);
            pageInfo.text = "";
        }
    }
}
