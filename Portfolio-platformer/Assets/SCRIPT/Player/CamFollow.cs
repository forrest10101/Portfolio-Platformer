using UnityEngine;

public class CamFollow : MonoBehaviour
{
    [Header("PLAYER")]
    public Transform player;

    public Vector3 offset;

    [Header("AXIS LOCKS")]
    public bool lockX = false;


    void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 targetPosition = player.position + offset;

        if (lockX)
            targetPosition.x = transform.position.x;


        transform.position = targetPosition;


    }
}
