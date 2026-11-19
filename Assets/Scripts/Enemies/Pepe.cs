using UnityEngine;

public class Pepe : Enemy
{
    #region Tunable Parameters
    public float moveSpeed = 3f;
    public float flyDistance = 6f;
    public float waveHeight = 1f;
    public float waveSpeed = 4f;
    #endregion

    private Vector2 startPos;
    private int direction = -1;

    protected override void Start()
    {
        base.Start();
        startPos = transform.position;
    }

    void FixedUpdate()
    {
        float newX = rb.position.x + direction * moveSpeed * Time.fixedDeltaTime;

        if (newX < startPos.x - flyDistance)
        {
            direction = 1;
        }
        else if (newX > startPos.x + flyDistance)
        {
            direction = -1;
        }

        float newY = startPos.y + Mathf.Sin(Time.time * waveSpeed) * waveHeight;
        rb.MovePosition(new Vector2(newX, newY));

        sr.flipX = (direction > 0);
    }
}
