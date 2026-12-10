using UnityEngine;

public class DeliverySpawner : MonoBehaviour
{
    [SerializeField] private CarController deliveryCarPrefab;
    [SerializeField] private LaneConfig laneConfig;
    [SerializeField] private float spawnDistance = 250.0f;
    [SerializeField] private float reserveSeconds = 10.0f;

    private bool waitingForSpawn;

    private WorldScroller worldScroller;
    private OrderManager orderManager;
    private VehicleSpawner vehicleSpawner;

    private void Awake()
    {
        worldScroller = GetComponent<WorldScroller>();
        orderManager = GetComponent<OrderManager>();
        vehicleSpawner = GetComponent<VehicleSpawner>();
    }

    private void OnEnable()
    {
        orderManager.OnOrderStateChanged += HandleOrderState;
    }

    private void OnDisable()
    {
        orderManager.OnOrderStateChanged -= HandleOrderState;
    }

    private void HandleOrderState(OrderManager.OrderState orderState)
    {
        waitingForSpawn = (orderState == OrderManager.OrderState.Accepted);
    }

    private void Update()
    {
        if (!waitingForSpawn) return;

        int lane = PickFreeLane();
        if (lane == -1) return;

        waitingForSpawn = false;
        SpawnDeliveryCar(lane);
        vehicleSpawner.ReserveLane(lane, reserveSeconds);
    }

    private int PickFreeLane()
    {
        int startLane = Random.Range(0, laneConfig._laneCount);
        for (int i = 0; i < laneConfig._laneCount; i++)
        {
            int candidateLane = (startLane + i) % laneConfig._laneCount;
            float x = laneConfig.LaneToPosition(candidateLane);

            if (vehicleSpawner.IsLaneClear(x, spawnDistance))
                return candidateLane;
        }

        return -1;
    }

    private void SpawnDeliveryCar(int lane)
    {
        float x = laneConfig.LaneToPosition(lane);
        Vector3 pos = new Vector3(x, 0.0f, spawnDistance);
        CarController car = Instantiate(deliveryCarPrefab, pos, deliveryCarPrefab.transform.rotation);
        car.Initialize(worldScroller);

        Package package = car.GetComponentInChildren<Package>();
        package.Initialize(orderManager);
    }
}
