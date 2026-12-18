using UnityEngine;

public class RoomGizmos : MonoBehaviour
{
    [SerializeField] private int roomWidth = 24;
    [SerializeField] private int roomHeight = 36;

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, 1, 0, .125f);
        Gizmos.DrawCube(transform.position, new(roomWidth, roomHeight, 1));
    }
}
