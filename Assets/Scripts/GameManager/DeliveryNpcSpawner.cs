using UnityEngine;

public class DeliveryNpcSpawner : MonoBehaviour
{
    [SerializeField] private NpcController npcPrefab;
    [SerializeField] private float roadOffset = 11.8f;
    [SerializeField] private float spawnDistance = 60.0f;

    private WorldScroller worldScroller;
    private OrderManager orderManager;
    

    void Awake()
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
        if (orderState != OrderManager.OrderState.PickedUp) return;
        SpawnNPC();
    }

    void SpawnNPC()
    {
        float spawnXPos = 10 - roadOffset; //Ou 10 + roadOffset
        Vector3 spawnPos = new Vector3(spawnXPos, 0.0f, spawnDistance);
        NpcController npc = Instantiate(npcPrefab, spawnPos, npcPrefab.transform.rotation); //Ou changer la rotation si du côté droit de la route
        npc.Initialize(worldScroller, orderManager);
    }
}
