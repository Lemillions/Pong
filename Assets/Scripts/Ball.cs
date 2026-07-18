using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] private float speed = 8f;

    [SerializeField] private Rigidbody2D rb;

    public float Speed => speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ResetBall()
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = Vector3.zero;
    }

    public void Launch()
    {
        float angle = Random.Range(0, 0.3f) + 0.2f;
        Vector2 direction = Random.value < 0.5f
            ? new Vector2(-1, Random.value < 0.5f ? angle : -angle)
            : new Vector2(1, Random.value < 0.5f ? angle : -angle);

        rb.linearVelocity = direction.normalized * speed;
    }
}

