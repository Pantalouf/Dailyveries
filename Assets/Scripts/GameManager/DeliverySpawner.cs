using UnityEngine;

public class DeliverySpawner : MonoBehaviour
{
    [SerializeField] private CarController deliveryCarPrefab;
    [SerializeField] private LaneConfig laneConfig;
    [SerializeField] private float spawnDistance = 250.0f;

    private bool waitingForSpawn;

    private WorldScroller worldScroller;
    private OrderManager orderManager;
    private TrafficGenerator trafficGenerator;

    private void Awake()
    {
        worldScroller = GetComponent<WorldScroller>();
        orderManager = GetComponent<OrderManager>();
        trafficGenerator = GetComponent<TrafficGenerator>();
    }

    private void OnEnable()
    {
        orderManager.OnOrderStateChanged += HandleOrderState;
        Package.OnPackageMissed += HandlePackageMissed;
    }

    private void OnDisable()
    {
        orderManager.OnOrderStateChanged -= HandleOrderState;
        Package.OnPackageMissed -= HandlePackageMissed;
    }

    private void HandleOrderState(OrderManager.OrderState orderState)
    {
        waitingForSpawn = (orderState == OrderManager.OrderState.Accepted);
    }

    //Spawn de la voiture de livraison dans un emplacement disponible
    private void Update()
    {
        if (!waitingForSpawn) return;

        int lane = PickFreeLane();
        if (lane == -1) return;

        waitingForSpawn = false;
        SpawnDeliveryCar(lane);
    }

    //Vérifie les lanes disponibles
    private int PickFreeLane()
    {
        int startLane = Random.Range(0, laneConfig._laneCount);
        for (int i = 0; i < laneConfig._laneCount; i++)
        {
            int candidateLane = (startLane + i) % laneConfig._laneCount;

            if (trafficGenerator.TryAddDeliveryCar(deliveryCarPrefab, candidateLane))
                return candidateLane;
        }
        return -1;
    }

    //Créé la voiture de livraison
    private void SpawnDeliveryCar(int lane)
    {
        float x = laneConfig.LaneToPosition(lane);
        Vector3 pos = new Vector3(x, 0.0f, spawnDistance);
        CarController car = Instantiate(deliveryCarPrefab, pos, deliveryCarPrefab.transform.rotation);
        car.Initialize(worldScroller, deliveryCarPrefab._minSpeed);

        Package package = car.GetComponentInChildren<Package>();
        package.Initialize(orderManager);
    }

    //Colis raté : nouvelle voiture de livraison
    private void HandlePackageMissed()
    {
        waitingForSpawn = true;
    }
}