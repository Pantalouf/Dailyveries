using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WorldScroller : MonoBehaviour
{
    [SerializeField] public float worldSpeed = 20.0f;
    public float _worldSpeed => worldSpeed;
    [SerializeField] private List<Transform> segmentsList;

    [SerializeField] private float recycleZ = -75f;
    [SerializeField] private float segmentLength = 75f;

    private Queue<Transform> roads;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        roads = new Queue<Transform>(segmentsList);
    }

    // Update is called once per frame
    void Update()
    {
        foreach (Transform road in segmentsList)
        {
            Vector3 pos = road.position;
            pos.z -= worldSpeed * Time.deltaTime;
            road.position = pos;
        }
        while (roads.Peek().position.z < recycleZ)
        {
            Transform road = roads.Dequeue();
            Vector3 pos = road.position;
            pos.z += segmentLength * segmentsList.Count;
            road.position = pos;

            roads.Enqueue(road);
        }
    }
}
