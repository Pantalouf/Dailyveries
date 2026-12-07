using UnityEngine;

public class NpcController : MonoBehaviour
{
    private WorldScroller worldScroller;
    private OrderManager orderManager;
    private bool used = false;

    public void Initialize(WorldScroller scroller, OrderManager manager)
    {
        worldScroller = scroller;
        orderManager = manager;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = transform.position;
        pos.z -= (worldScroller._worldSpeed) * Time.deltaTime;
        transform.position = pos;

        if (transform.position.z < -20) Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (used) return;
        if (!other.CompareTag("Player")) return;

        used = true;
        if (orderManager._currentState == OrderManager.OrderState.PickedUp)
            orderManager.Deliver();
        else
            orderManager.AcceptOrder();
    }
}
