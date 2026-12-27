using System.Collections.Generic;
using UnityEngine;

public class NpcController : MonoBehaviour
{
    public static readonly List<NpcController> ActivesNPC = new List<NpcController>();
    public static event System.Action<NpcController, bool> OnOrderAccepted;

    private WorldScroller worldScroller;
    private OrderManager orderManager;
    private NpcController sourcePrefab;
    private bool isClient;
    private bool isRightSide;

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

    public void Initialize(WorldScroller scroller, OrderManager manager, NpcController prefab, bool rightSide, bool client = false)
    {
        worldScroller = scroller;
        orderManager = manager;
        sourcePrefab = prefab;
        isRightSide = rightSide;
        isClient = client;
    }

    void Update()
    {
        Vector3 pos = transform.position;
        pos.z -= (worldScroller._worldSpeed) * Time.deltaTime;
        transform.position = pos;

        if (transform.position.z < -20)
        {
            //Client raté : la livraison échoue
            if (isClient && !used && orderManager._currentState == OrderManager.OrderState.PickedUp)
                orderManager.Fail();

            Destroy(gameObject);
        }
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
            OnOrderAccepted?.Invoke(sourcePrefab, isRightSide);
    }
}
