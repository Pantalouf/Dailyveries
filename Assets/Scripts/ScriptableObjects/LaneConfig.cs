using UnityEngine;

[CreateAssetMenu(fileName = "LaneConfig", menuName = "Game/LaneConfig")]
public class LaneConfig : ScriptableObject
{
    [SerializeField] private float laneWidth;
    [SerializeField] private int laneCount;
    public int _laneCount => laneCount;
    [SerializeField] private float laneOffset;

    public float LaneToPosition(int lane)
    {
        float xPos = lane * laneWidth + (laneWidth / 2) + laneOffset;
        return xPos;
    }
}
