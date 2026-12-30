using UnityEngine;

public class TextureScroller : MonoBehaviour
{
    [SerializeField] private WorldScroller worldScroller;
    //Sens du défilement sur la texture
    [SerializeField] private Vector2 direction = new Vector2(0.0f, 1.0f);
    //Longueur de la répétition du motif
    [SerializeField] private float tileLength = 10.0f;

    private Material material;
    private Vector2 offset;

    private void Awake()
    {
        material = GetComponent<Renderer>().material;
        offset = material.mainTextureOffset;
    }

    private void Update()
    {
        float step = worldScroller._worldSpeed * 0.2f / tileLength * Time.deltaTime;
        offset += direction * step;
        offset.x = Mathf.Repeat(offset.x, 1.0f);
        offset.y = Mathf.Repeat(offset.y, 1.0f);
        material.mainTextureOffset = offset;
    }
}
