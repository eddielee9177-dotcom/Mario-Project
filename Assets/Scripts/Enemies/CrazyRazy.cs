using UnityEngine;

public class CrazyRazy : Enemy
{
    #region Tunable Parameters
    public float moveSpeed = 2f;
    public float checkDistance = 0.7f;
    public LayerMask groundLayer;
    #endregion

    private int direction = -1;

    void FixedUpdate()
    {
        Vector2 frontPos = new Vector2(rb.position.x + direction * checkDistance, rb.position.y);

        bool wallAhead = Physics2D.OverlapCircle(frontPos, 0.1f, groundLayer);
        bool groundAhead = Physics2D.Raycast(frontPos, Vector2.down, 1.5f, groundLayer);

        if (wallAhead || !groundAhead)
        {
            direction *= -1;
        }

        rb.linearVelocityX = direction * moveSpeed;

        sr.flipX = (direction > 0);
    }
}
