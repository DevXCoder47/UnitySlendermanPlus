using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Teleportation : MonoBehaviour
{
    [SerializeField] private List<Transform> positions;
    [SerializeField] private GameObject target;
    [SerializeField] private float scanRadius;
    [SerializeField] private float timeBetweenTeleportations;
    
    private List<Transform> positionsInCircle;
    private float teleportTimer;

    public float ScanRadius { get => scanRadius;  set => scanRadius = value; }
    public float TimeBetweenTeleportations { get => timeBetweenTeleportations; set => timeBetweenTeleportations = value; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        teleportTimer = timeBetweenTeleportations;
        positionsInCircle = new List<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        ScanPositionsAroundTarget();
        HandleTeleportationTimer();
    }

    private void ScanPositionsAroundTarget()
    {
        positionsInCircle.Clear(); // обновляем список каждый кадр

        if (target == null || positions == null)
            return;

        Vector3 targetPos = target.transform.position;

        foreach (Transform pos in positions)
        {
            if (pos == null) continue;

            float distance = Vector3.Distance(targetPos, pos.position);
            if (distance <= scanRadius)
            {
                positionsInCircle.Add(pos);
            }
        }
    }

    private void HandleTeleportationTimer()
    {
        if (positionsInCircle.Count == 0) return;

        teleportTimer -= Time.deltaTime;
        if (teleportTimer <= 0f)
        {
            TeleportToRandomPosition();
            teleportTimer = timeBetweenTeleportations;
        }
    }

    private void TeleportToRandomPosition()
    {
        int randomIndex = Random.Range(0, positionsInCircle.Count);
        Transform randomPos = positionsInCircle[randomIndex];
        transform.position = randomPos.position;
    }
}
