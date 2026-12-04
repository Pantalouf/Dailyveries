using UnityEngine;

public class DeliverySpawner : MonoBehaviour
{
    [SerializeField] private CarController deliveryCarPrefab;
    [SerializeField] private LaneConfig laneConfig;
    [SerializeField] private float spawnDistance = 250.0f;

    private WorldScroller worldScroller;
    private OrderManager orderManager;

    private void Awake()
    {
        worldScroller = GetComponent<WorldScroller>();
        orderManager = GetComponent<OrderManager>();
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
        if (orderState != OrderManager.OrderState.Accepted) return;
        SpawnDeliveryCar();
    }

    private void SpawnDeliveryCar()
    {
        int lane = Random.Range(0, laneConfig._laneCount);
        float x = laneConfig.LaneToPosition(lane);
        Vector3 pos = new Vector3(x, 0.0f, spawnDistance);
        CarController car = Instantiate(deliveryCarPrefab, pos, deliveryCarPrefab.transform.rotation);
        car.Initialize(worldScroller);

        Package package = car.GetComponentInChildren<Package>();
        package.Initialize(orderManager);
    }
}
