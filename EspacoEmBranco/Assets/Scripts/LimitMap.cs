using UnityEngine;

public class LimitMap : MonoBehaviour
{
   
    
       public Transform worldCenter;

    public float halfSizeX = 100f;
    public float halfSizeZ = 100f;

    private CharacterController controller;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void LateUpdate()
    {
        if (worldCenter == null)
            return;

        Vector3 p = transform.position;

        float centerX = worldCenter.position.x;
        float centerZ = worldCenter.position.z;

        float minX = centerX - halfSizeX;
        float maxX = centerX + halfSizeX;

        float minZ = centerZ - halfSizeZ;
        float maxZ = centerZ + halfSizeZ;

        bool teleportou = false;

        // SOMENTE X
        if (p.x > maxX)
        {
            float excesso = p.x - maxX;

            p.x = minX + excesso;

            teleportou = true;
        }
        else if (p.x < minX)
        {
            float excesso = minX - p.x;

            p.x = maxX - excesso;

            teleportou = true;
        }

        // SOMENTE Z
        if (p.z > maxZ)
        {
            float excesso = p.z - maxZ;

            p.z = minZ + excesso;

            teleportou = true;
        }
        else if (p.z < minZ)
        {
            float excesso = minZ - p.z;

            p.z = maxZ - excesso;

            teleportou = true;
        }

        if (teleportou)
        {
            if (controller != null)
                controller.enabled = false;

            transform.position = p;

            if (controller != null)
                controller.enabled = true;

            Debug.Log("Teleportado para: " + p);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (worldCenter == null)
            return;

        Gizmos.DrawWireCube(
            worldCenter.position,
            new Vector3(
                halfSizeX * 2f,
                3f,
                halfSizeZ * 2f
            )
        );
    }
}
