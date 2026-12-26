using UnityEngine;

public class CarController : MonoBehaviour
{
    [SerializeField] private float carSpeed = 20.0f;
    public float _carSpeed => carSpeed;
    [SerializeField] private float destroyZ = -20.0f;
    private WorldScroller worldScroller;

    [SerializeField] private float length = 5.7f;
    [SerializeField] private float height = 3.0f;
    [SerializeField] private float minSpeed = 10.0f;
    [SerializeField] private float maxSpeed = 30.0f;
    [SerializeField] private float spawnWeight = 1.0f;

    public float _length => length;
    public float _height => height;
    public float _minSpeed => minSpeed;
    public float _maxSpeed => maxSpeed;
    public float _spawnWeight => spawnWeight;

    public void Initialize(WorldScroller scroller, float speed = -1.0f)
    {
        worldScroller = scroller;
        if (speed >= 0.0f) 
            carSpeed = speed;
    }

    void Update()
    {
        Vector3 pos = transform.position;
        pos.z -= (worldScroller._worldSpeed + carSpeed) * Time.deltaTime;
        transform.position = pos;

        if (transform.position.z < destroyZ) Destroy(gameObject);
    }
}
