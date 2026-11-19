using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class FlyingPlatform : MonoBehaviour
{
    #region Tunable Parameters
    public float moveDistance = 4f;
    public float moveSpeed = 0.8f;
    public float phase = 0f;
    #endregion

    private Rigidbody2D rb;
    private BoxCollider2D bc;
    private Vector2 startPos;
    private Rigidbody2D rider;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        bc = GetComponent<BoxCollider2D>();
        startPos = rb.position;
    }

    void FixedUpdate()
    {
        Vector2 target = startPos + Vector2.right * Mathf.Sin(Time.time * moveSpeed + phase) * moveDistance;
        Vector2 delta = target - rb.position;
        rb.MovePosition(target);

        if (rider != null)
        {
            rider.position += delta;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        bool onTop = collision.collider.bounds.min.y >= bc.bounds.max.y - 0.1f;
        rider = onTop ? collision.rigidbody : null;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            rider = null;
        }
    }
}
