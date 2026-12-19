using UnityEngine;

public class VehicleSpawner : MonoBehaviour
{
    [SerializeField] private CarController[] carPrefabs;
    [SerializeField] private float[] carWeights;
    private WorldScroller worldScroller;
    [SerializeField] private float spawnDistance = 250.0f;
    [SerializeField] private float minSpawnGap = 20.0f;
    [SerializeField] private float maxSpawnGap = 80.0f;
    [SerializeField] private LaneConfig laneConfig;
    [SerializeField] private float distanceBetweenCars = 30.0f;

    private float gapTravelled = 0.0f; //Distance parcourue par une voiture depuis le dernier spawn
    private float nextGap; //Écart à atteindre avant le prochain spawn
    private float[] laneBlockedTime; //Indique "l'heure" jusqu'à laquelle les lanes sont occupées


    private void Awake()
    {
        worldScroller = FindFirstObjectByType<WorldScroller>();
        laneBlockedTime = new float[laneConfig._laneCount];
        nextGap = Random.Range(minSpawnGap, maxSpawnGap);
    }

    private void Update()
    {
        float carsSpeed = worldScroller._worldSpeed + carPrefabs[0]._carSpeed;
        gapTravelled += carsSpeed * Time.deltaTime;

        if (gapTravelled > nextGap)
        {
            SpawnCar();
            gapTravelled = 0.0f;
            nextGap = Random.Range(minSpawnGap, maxSpawnGap);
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
