using UnityEngine;

public class VehicleSpawner : MonoBehaviour
{
    [SerializeField] private CarController[] carPrefabs;
    [SerializeField] private float[] carWeights;
    private WorldScroller worldScroller;
    [SerializeField] private float spawnDistance = 250.0f;
    [SerializeField] private float minSpawnInterval = 0.5f;
    [SerializeField] private float maxSpawnInterval = 2.0f;
    [SerializeField] private LaneConfig laneConfig;
    [SerializeField] private float distanceBetweenCars = 30.0f;

    private float timer = 0.0f;
    private float spawnInterval;
    private float[] laneBlockedTime; //Indique "l'heure" jusqu'à laquelle les lanes sont occupées


    private void Awake()
    {
        worldScroller = FindFirstObjectByType<WorldScroller>();
        laneBlockedTime = new float[laneConfig._laneCount];
        spawnInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > spawnInterval)
        {
            SpawnCar();
            timer = 0.0f;
            spawnInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
        }
    }

    CarController PickCarPrefab()
    {
        float total = 0.0f;
        for (int i = 0; i < carPrefabs.Length; i++)
            total += carWeights[i];

        float roll = Random.Range(0.0f, total);
        for (int i = 0; i < carPrefabs.Length; i++)
        {
            if (roll < carWeights[i]) return carPrefabs[i];
            roll -= carWeights[i];
        }
        return carPrefabs[carPrefabs.Length - 1];
    }

    private void SpawnCar()
    {
        int spawnLane = PickFreeLane();
        if (spawnLane == -1) return;

        if (carPrefabs.Length == 0 || carWeights.Length != carPrefabs.Length)
            return;

        CarController carPrefab = PickCarPrefab();

        float spawnXPos = laneConfig.LaneToPosition(spawnLane);
        Vector3 spawnPos = new Vector3(spawnXPos, 0.0f, spawnDistance);
        CarController vehicle = Instantiate(carPrefab, spawnPos, carPrefab.transform.rotation);
        vehicle.Initialize(worldScroller);
    }

    private int PickFreeLane()
    {
        int startLane = Random.Range(0, laneConfig._laneCount);
        for (int i = 0; i < laneConfig._laneCount; i++)
        {
            int candidateLane = (startLane + i) % laneConfig._laneCount;

            if (Time.time >= laneBlockedTime[candidateLane]) 
                return candidateLane;
        }

        return -1;
    }

    public void ReserveLane(int lane, float timer)
    {
        laneBlockedTime[lane] = Time.time + timer;
    }

    public bool IsLaneClear(float laneX, float spawnZ)
    {
        foreach(CarController car in CarController.ActivesCars)
        {
            float dx = Mathf.Abs(car.transform.position.x - laneX);
            float dz = Mathf.Abs(car.transform.position.z - spawnZ);

            if (dx < 1 && dz < distanceBetweenCars) //dx < 1 = voiture sur la même lane
                return false;
        }
        return true;
    }
}
