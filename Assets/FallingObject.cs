using UnityEngine;

public class FallingObject : MonoBehaviour
{
    // Speed is set by the Spawner before the object starts falling
    public float fallSpeed = 5f;

    float destroyY = -6f;

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}