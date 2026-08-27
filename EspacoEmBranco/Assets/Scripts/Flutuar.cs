using UnityEngine;

public class Flutuar : MonoBehaviour
{
    public float rotationSpeed = 20f;
    public float floatSpeed = 1f;
    public float floatAmount = 0.3f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);

        float y = Mathf.Sin(Time.time * floatSpeed) * floatAmount;

        transform.position =
            startPosition + Vector3.up * y;
    }
}
