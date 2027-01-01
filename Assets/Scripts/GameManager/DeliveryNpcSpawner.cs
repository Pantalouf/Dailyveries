using UnityEngine;

public class DeliveryNpcSpawner : MonoBehaviour
{
    [SerializeField] private NpcController npcPrefab;
    [SerializeField] private float minSpawnDistance = 130.0f;
    [SerializeField] private float maxSpawnDistance = 80.0f;
    [SerializeField] private LaneConfig laneConfig;

    private WorldScroller worldScroller;
    private OrderManager orderManager;
    private NpcController clientPrefab;
    private bool isClientRightSide;

    void Awake()
    {
        worldScroller = GetComponent<WorldScroller>();
        orderManager = GetComponent<OrderManager>();
    }

    private void OnEnable()
    {
        orderManager.OnOrderStateChanged += HandleOrderState;
        NpcController.OnOrderAccepted += HandleOrderAccepted;
    }

    private void OnDisable()
    {
        orderManager.OnOrderStateChanged -= HandleOrderState;
        NpcController.OnOrderAccepted -= HandleOrderAccepted;
    }

    //Mémorise le prefab et le côté de la route du NPC qui a accepté la commande
    private void HandleOrderAccepted(NpcController prefab, bool rightSide)
    {
        clientPrefab = prefab;
        isClientRightSide = rightSide;
    }

    //Spawn à nouveau le NPC une fois le colis récupéré
    private void HandleOrderState(OrderManager.OrderState orderState)
    {
        if (orderState != OrderManager.OrderState.PickedUp) return;
        SpawnNPC();
    }

    void SpawnNPC()
    {
        NpcController prefab = (clientPrefab != null) ? clientPrefab : npcPrefab;

        float spawnDistance = Random.Range(minSpawnDistance, maxSpawnDistance);
        float spawnXPos = laneConfig.GetSideX(isClientRightSide);
        Vector3 spawnPos = new Vector3(spawnXPos, 0.0f, spawnDistance);
        Quaternion rotation = laneConfig.GetSideRotation(isClientRightSide, prefab.transform.rotation);
        NpcController npc = Instantiate(prefab, spawnPos, rotation);
        npc.Initialize(worldScroller, orderManager, prefab, isClientRightSide, true);
    }
}
