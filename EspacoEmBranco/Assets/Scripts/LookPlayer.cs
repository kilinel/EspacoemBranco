using UnityEngine;

public class LookPlayer : MonoBehaviour
{
    public Transform player;

    void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;

        // Ignora diferença de altura
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
