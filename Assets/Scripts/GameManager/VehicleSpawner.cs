using UnityEngine;

public class VehicleSpawner : MonoBehaviour
{
    [SerializeField] private CarController carPrefab;
    private WorldScroller worldScroller;
    [SerializeField] private float spawnDistance = 250.0f;
    [SerializeField] private float spawnInterval = 2.0f;
    [SerializeField] private LaneConfig laneConfig;
    private float timer = 0.0f;


    void Awake()
    {
        worldScroller = FindFirstObjectByType<WorldScroller>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > spawnInterval)
        {
            SpawnCar();
            timer = 0.0f;
        }
    }

    void SpawnCar()
    {
        int spawnLane = Random.Range(0, laneConfig._laneCount);
        float spawnXPos = laneConfig.LaneToPosition(spawnLane);
        Vector3 spawnPos = new Vector3(spawnXPos, 0.0f, spawnDistance);
        CarController vehicle = Instantiate(carPrefab, spawnPos, carPrefab.transform.rotation);
        vehicle.Initialize(worldScroller);
    }
}
