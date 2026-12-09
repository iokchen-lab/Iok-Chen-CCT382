using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float distance = 2f;
    public float speed = 0.8f;

    private Vector3 startPosition;
    private float elapsed;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        transform.position = startPosition
            + Vector3.right * Mathf.Sin(elapsed * speed) * distance;
    }
}