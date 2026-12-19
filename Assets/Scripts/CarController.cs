using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    public static readonly List<CarController> ActivesCars = new List<CarController>();

    [SerializeField] private float carSpeed = 20.0f;
    public float _carSpeed => carSpeed;
    [SerializeField] private float destroyZ = -20.0f;
    private WorldScroller worldScroller;

    private void OnEnable()
    {
        ActivesCars.Add(this);
    }

    private void OnDisable()
    {
        ActivesCars.Remove(this);
    }

    public void Initialize(WorldScroller scroller)
    {
        worldScroller = scroller;
    }

    void Update()
    {
        Vector3 pos = transform.position;
        pos.z -= (worldScroller._worldSpeed + carSpeed) * Time.deltaTime;
        transform.position = pos;

        if (transform.position.z < destroyZ) Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth health))
        {
            health.TakeHit();
        }
    }
}
