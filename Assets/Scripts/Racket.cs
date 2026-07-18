using UnityEngine;

public class Racket : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private bool playerOne;

    private Rigidbody2D rb;
    private GameInput input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        input = new GameInput();
        input.Enable();
    }

    private void FixedUpdate()
    {
        float move = playerOne
            ? input.Gameplay.MoveBlue.ReadValue<float>()
            : input.Gameplay.MoveRed.ReadValue<float>();

        rb.MovePosition(rb.position + Vector2.up * move * speed * Time.fixedDeltaTime);
    }

    private void OnDestroy()
    {
        input.Dispose();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.TryGetComponent(out Ball ball))
            return;

        ContactPoint2D contact = collision.GetContact(0);

        float hit = (contact.point.y - transform.position.y)
                  / GetComponent<BoxCollider2D>().bounds.extents.y;

        Bounce(ball, hit);
    }

    private void Bounce(Ball ball, float hit)
    {
        Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();

        Vector2 direction = new Vector2(
            transform.position.x < 0 ? 1 : -1,
            hit);

        ballRb.linearVelocity = direction.normalized * ball.Speed;
    }
}