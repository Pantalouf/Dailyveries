using UnityEngine;

public class CarController : MonoBehaviour
{
    [SerializeField] private float carSpeed = 20.0f;
    private WorldScroller worldScroller;

    public void Initialize(WorldScroller scroller)
    {
        worldScroller = scroller;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = transform.position;
        pos.z -= (worldScroller._worldSpeed +  carSpeed) * Time.deltaTime;
        transform.position = pos;

        if (transform.position.z < -20) Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth health))
        {
            health.TakeHit();
        }
    }
}
