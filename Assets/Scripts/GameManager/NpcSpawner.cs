using UnityEngine;

public class NpcSpawner : MonoBehaviour
{
    [SerializeField] private NpcController[] npcPrefabs;
    [SerializeField] private float spawnDistance = 250.0f;
    [SerializeField] private float spawnInterval = 10.0f;
    [SerializeField] private LaneConfig laneConfig;

    private float timer = 0.0f;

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

    //Retire les autres NPCs sur la route lorsqu'une commande est acceptée
    private void HandleOrderState(OrderManager.OrderState orderState)
    {
        if (orderState != OrderManager.OrderState.Accepted) return;
        RemoveNPCs();
    }

    private void RemoveNPCs()
    {
        for (int i = NpcController.ActivesNPC.Count -1; i >= 0; i--)
        {
            NpcController npc = NpcController.ActivesNPC[i];
            if (npc._used) continue; //NPC qui a passé la commande
            npc.Leave();
        }
    }

    void Update()
    {
        //Pas d'apparition de NPC pendant une commande
        if (orderManager._currentState == OrderManager.OrderState.Accepted)
        {
            return;
        }

        //Apparition de NPCs à intervalle régulier
        timer += Time.deltaTime;
        if (timer > spawnInterval)
        {
            SpawnNPC();
            timer = 0.0f;
        }
    }

    void SpawnNPC()
    {
        if (npcPrefabs.Length == 0)
            return;

        //Choisit le prefab du NPC
        int index = Random.Range(0, npcPrefabs.Length);
        NpcController npcPrefab = npcPrefabs[Random.Range(0, npcPrefabs.Length)];

        //Choisit le côté d'apparition
        bool rightSide = Random.value < 0.5f;
        float spawnXPos = laneConfig.GetSideX(rightSide);
        Vector3 spawnPos = new Vector3(spawnXPos, 0.0f, spawnDistance);
        Quaternion rotation = laneConfig.GetSideRotation(rightSide, npcPrefab.transform.rotation);
        NpcController npc = Instantiate(npcPrefab, spawnPos, rotation);
        npc.Initialize(worldScroller, orderManager, npcPrefab, rightSide);
    }
}
