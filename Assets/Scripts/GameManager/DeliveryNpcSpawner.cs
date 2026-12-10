using UnityEngine;

public class DeliveryNpcSpawner : MonoBehaviour
{
    [SerializeField] private NpcController npcPrefab;
    [SerializeField] private float roadOffset = 11.8f;
    [SerializeField] private float minSpawnDistance = 130.0f;
    [SerializeField] private float maxSpawnDistance = 80.0f;

    private WorldScroller worldScroller;
    private OrderManager orderManager;
    private NpcController clientPrefab;
    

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

    private void HandleOrderAccepted(NpcController prefab)
    {
        clientPrefab = prefab;
    }

    private void HandleOrderState(OrderManager.OrderState orderState)
    {
        if (orderState != OrderManager.OrderState.PickedUp) return;
        SpawnNPC();
    }

    void SpawnNPC()
    {
        NpcController prefab = (clientPrefab != null) ? clientPrefab : npcPrefab;

        float spawnDistance = Random.Range(minSpawnDistance, maxSpawnDistance);
        float spawnXPos = 10 - roadOffset; //Ou 10 + roadOffset
        Vector3 spawnPos = new Vector3(spawnXPos, 0.0f, spawnDistance);
        NpcController npc = Instantiate(prefab, spawnPos, prefab.transform.rotation); //Ou changer la rotation si du côté droit de la route
        npc.Initialize(worldScroller, orderManager, prefab, true);
    }
}
