using UnityEngine;

//Scriptable Object qui permet de récupérer les informations sur la taille de la route pour les utiliser à différents endroits
[CreateAssetMenu(fileName = "LaneConfig", menuName = "Game/LaneConfig")]
public class LaneConfig : ScriptableObject
{
    [SerializeField] private float laneWidth;
    public float _laneWidth => laneWidth;
    [SerializeField] private int laneCount;
    public int _laneCount => laneCount;
    [SerializeField] private float laneOffset;
    [SerializeField] private float npcSideOffset;

    public float LaneToPosition(int lane)
    {
        float xPos = lane * laneWidth + (laneWidth / 2) + laneOffset;
        return xPos;
    }

    public float GetSideX(bool rightSide)
    {
        return rightSide ? laneWidth*2 + npcSideOffset : laneWidth*2 - npcSideOffset;
    }

    public Quaternion GetSideRotation(bool rightSide, Quaternion baseRotation)
    {
        return rightSide ? Quaternion.Euler(0.0f, 180.0f, 0.0f) * baseRotation : baseRotation;
    }
}
