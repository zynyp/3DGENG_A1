using UnityEngine;

[CreateAssetMenu(fileName = "DataMovement", menuName = "Data/Movement")]
public class DataMovement : ScriptableObject
{
    public float speedMove;
    public float heightJump;
    
    public float yGravity;
}
