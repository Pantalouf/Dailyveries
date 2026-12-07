using UnityEngine;

public class NpcSpawner : MonoBehaviour
{
    [SerializeField] private NpcController npcPrefab;
    [SerializeField] private float roadOffset = 11.8f;
    [SerializeField] private float spawnDistance = 60.0f;
    [SerializeField] private float spawnInterval = 10.0f;

    private float timer = 0.0f;

    private WorldScroller worldScroller;
    private OrderManager orderManager;

    void Awake()
    {
        worldScroller = GetComponent<WorldScroller>();
        orderManager = GetComponent<OrderManager>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > spawnInterval)
        {
            SpawnNPC();
            timer = 0.0f;
        }
    }

    void SpawnNPC()
    {
        float spawnXPos = 10 - roadOffset; //Ou 10 + roadOffset
        Vector3 spawnPos = new Vector3(spawnXPos, 0.0f, spawnDistance);
        NpcController npc = Instantiate(npcPrefab, spawnPos, npcPrefab.transform.rotation); //Ou changer la rotation si du côté droit de la route
        npc.Initialize(worldScroller, orderManager);
    }
}
