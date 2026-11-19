using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(BoxCollider2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    #region Tunable Parameters
    public float moveSpeed = 5f;
    public float jumpForce = 5f;

    private Vector2 CalculateGroundCheckPos()
    {
        Bounds bounds = bc.bounds;
        return new Vector2(bounds.center.x, bounds.min.y);
    }
    #endregion

    #region Ground Check Parameters
    public LayerMask groundLayer;
    public float groundCheckRadius = 0.2f;
    private bool isGrounded;
    private bool onIce;
    #endregion

    #region Ice
    public float iceAcceleration = 8f;
    #endregion

    #region Taking Damage
    public int maxHealth = 3;
    public int health { get; private set; }
    public float invincibleTime = 1f;
    public float knockbackForce = 5f;
    private float hitTimer = 0f;
    #endregion

    #region Component References
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private BoxCollider2D bc;
    private Animator anim;
    private Shoot shoot;
    #endregion

    #region Lives and Score
    public static int carriedLives = -1;
    public static int carriedScore = 0;

    private int _lives = 3;
    public int lives
    {
        get { return _lives; }
        set { _lives = Mathf.Max(0, value); }
    }

    private int _score = 0;
    public int score
    {
        get { return _score; }
        set { _score = Mathf.Max(0, value); }
    }
    #endregion

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        shoot = GetComponent<Shoot>();

        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        health = maxHealth;

        if (Checkpoint.reached)
        {
            transform.position = Checkpoint.respawnPos;
        }

        if (carriedLives > 0)
        {
            _lives = carriedLives;
        }
        _score = carriedScore;
    }

    void Update()
    {
        if (rb.linearVelocityY <= 0f)
        {
            Collider2D groundHit = Physics2D.OverlapCircle(CalculateGroundCheckPos(), groundCheckRadius, groundLayer);
            isGrounded = groundHit != null;
            onIce = isGrounded && groundHit.GetComponent<AppearingBlock>() == null && groundHit.GetComponent<FlyingPlatform>() == null;
        }

        float moveX = Input.GetAxisRaw("Horizontal");
        bool jumpPresssed = Input.GetButtonDown("Jump");
        bool fireInput = Input.GetButtonDown("Fire1");

        if (hitTimer > 0f)
        {
            hitTimer -= Time.deltaTime;
            sr.enabled = Mathf.Repeat(hitTimer, 0.2f) > 0.1f;
        }
        else
        {
            sr.enabled = true;
        }

        bool knockedBack = hitTimer > invincibleTime - 0.3f;

        if (!knockedBack)
        {
            if (onIce)
            {
                rb.linearVelocityX = Mathf.MoveTowards(rb.linearVelocityX, moveX * moveSpeed, iceAcceleration * Time.deltaTime);
            }
            else
            {
                rb.linearVelocityX = moveX * moveSpeed;
            }
        }

        if (jumpPresssed && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }

        if (Input.GetButtonUp("Jump") && rb.linearVelocityY > 0f)
        {
            rb.linearVelocityY *= 0.5f;
        }

        if (moveX != 0f) SpriteFlip(moveX);

        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat("moveX", Mathf.Abs(moveX));
        if (fireInput)
        {
            anim.SetTrigger("attack");

            if (shoot != null)
            {
                shoot.Fire();
            }
        }
    }

    public void TakeHit(float enemyX)
    {
        if (hitTimer > 0f) return;

        health--;
        hitTimer = invincibleTime;

        float knockbackDir = (transform.position.x < enemyX) ? -1f : 1f;
        rb.linearVelocity = new Vector2(knockbackDir * knockbackForce, knockbackForce);

        if (health <= 0)
        {
            LoseLife();
        }
    }

    public void Heal(int amount)
    {
        health = Mathf.Min(health + amount, maxHealth);
    }

    public void LoseLife()
    {
        lives--;

        if (lives <= 0)
        {
            GameOver();
            return;
        }

        carriedLives = lives;
        carriedScore = score;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void GameOver()
    {
        carriedLives = -1;
        carriedScore = 0;
        Checkpoint.reached = false;
        SceneManager.LoadScene("TitleScreen");
    }

    void SpriteFlip(float moveX) => sr.flipX = (moveX > 0f);
}
