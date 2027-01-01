using UnityEngine;

public class BarrierAnimation : MonoBehaviour
{
    [SerializeField] private float riseDuration = 0.3f;
    [SerializeField] private float startAngle = 90.0f;

    private Quaternion upRotation;
    private Quaternion flatRotation;
    private float timer;

    private void Awake()
    {
        upRotation = transform.rotation;
        flatRotation = Quaternion.AngleAxis(startAngle, Vector3.right) * upRotation;
        transform.rotation = flatRotation;
    }

    //Animation de la barrière qui apparaît
    private void Update()
    {
        if (timer >= riseDuration) return;

        timer += Time.deltaTime;
        transform.rotation = Quaternion.Slerp(flatRotation, upRotation, timer / riseDuration);
    }
}
