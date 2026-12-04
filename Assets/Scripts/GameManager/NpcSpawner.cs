using UnityEngine;

public class NpcSpawner : MonoBehaviour
{
    [SerializeField] private NpcController npcPrefab;
    [SerializeField] private OrderManager orderManager;
    [SerializeField] private float roadOffset = 11.8f;

    private WorldScroller worldScroller;
    [SerializeField] private float spawnDistance = 60.0f;
    [SerializeField] private float spawnInterval = 10.0f;

    private float timer = 0.0f;

    void Awake()
    {
        worldScroller = FindFirstObjectByType<WorldScroller>();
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
