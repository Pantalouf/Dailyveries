using System.Collections.Generic;
using UnityEngine;

public class WorldScroller : MonoBehaviour
{
    [SerializeField] private float startSpeed = 20.0f;
    [SerializeField] private float maxSpeed = 40.0f;
    public float _maxSpeed => maxSpeed;
    [SerializeField] private float accel = 0.15f;
    public float _accel => accel;

    //Segment = un bloc (route, sol, murs) qui bouge ensemble
    [SerializeField] private List<Transform> segmentsList;

    [SerializeField] private float recycleZ = -75f;
    [SerializeField] private float segmentLength = 75f;

    private float worldSpeed;
    public float _worldSpeed => worldSpeed;

    private bool worldStopped = false;

    private Queue<Transform> roads;

    void Awake()
    {
        roads = new Queue<Transform>(segmentsList);
        worldSpeed = startSpeed;
    }

    void Update()
    {
        if (!worldStopped)
            worldSpeed = Mathf.MoveTowards(worldSpeed, maxSpeed, accel * Time.deltaTime);

        //Bouge les segments selon la vitesse du jeu
        foreach (Transform road in segmentsList)
        {
            Vector3 pos = road.position;
            pos.z -= worldSpeed * Time.deltaTime;
            road.position = pos;
        }
        //Pooling des segments
        while (roads.Peek().position.z < recycleZ)
        {
            Transform road = roads.Dequeue();
            Vector3 pos = road.position;
            pos.z += segmentLength * segmentsList.Count;
            road.position = pos;

            roads.Enqueue(road);
        }
    }

    public void WorldStopped()
    {
        worldStopped = true;
        worldSpeed = 0.0f;
    }

    public void ResetSpeed()
    {
        worldStopped = false;
        worldSpeed = startSpeed;
    }
}
