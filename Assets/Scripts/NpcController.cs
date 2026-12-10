using System.Collections.Generic;
using UnityEngine;

public class NpcController : MonoBehaviour
{
    public static readonly List<NpcController> ActivesNPC = new List<NpcController>();
    public static event System.Action<NpcController> OnOrderAccepted;

    private WorldScroller worldScroller;
    private OrderManager orderManager;
    private NpcController sourcePrefab;
    private bool isClient;

    private bool used = false;
    public bool _used => used;

    private void OnEnable()
    {
        ActivesNPC.Add(this);
    }

    private void OnDisable()
    {
        ActivesNPC.Remove(this);
    }

    public void Initialize(WorldScroller scroller, OrderManager manager, NpcController prefab, bool client = false)
    {
        worldScroller = scroller;
        orderManager = manager;
        sourcePrefab = prefab;
        isClient = client;
    }

    void Update()
    {
        Vector3 pos = transform.position;
        pos.z -= (worldScroller._worldSpeed) * Time.deltaTime;
        transform.position = pos;

        if (transform.position.z < -20) 
            Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (used) return;
        if (!other.CompareTag("Player")) return;

        used = true;
        if (isClient)
        {
            orderManager.Deliver();
            return;
        }

        bool orderAvailable = (orderManager._currentState == OrderManager.OrderState.None);
        orderManager.AcceptOrder();
        if (orderAvailable)
            OnOrderAccepted?.Invoke(sourcePrefab);
    }
}
