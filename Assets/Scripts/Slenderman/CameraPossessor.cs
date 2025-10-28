using UnityEngine;

public class CameraPossessor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private GameObject slender;

    private FirstPersonLook lookingScript;
    private Teleportation teleportationScript;
    private bool isPossessing = false;

    void Start()
    {
        lookingScript = playerCamera.GetComponent<FirstPersonLook>();
        teleportationScript = slender.GetComponent<Teleportation>();
    }
    void OnEnable()
    {
        EventBus.OnPlayerIsDead += StartPossessing;
    }

    void OnDisable()
    {
        EventBus.OnPlayerIsDead -= StartPossessing;
    }

    private void StartPossessing()
    {
        isPossessing = true;
        lookingScript.enabled = false;
        teleportationScript.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (isPossessing) 
        {
            // Поворачиваем камеру мгновенно, чтобы она смотрела на объект
            playerCamera.transform.LookAt(transform);
        }
    }
}
