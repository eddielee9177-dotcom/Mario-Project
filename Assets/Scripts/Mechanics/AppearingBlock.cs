using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class AppearingBlock : MonoBehaviour
{
    #region Tunable Parameters
    public float cycleTime = 4f;
    public float visibleTime = 2f;
    public float delay = 0f;
    #endregion

    private SpriteRenderer sr;
    private BoxCollider2D bc;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        bool visible = Mathf.Repeat(Time.time - delay, cycleTime) < visibleTime;
        sr.enabled = visible;
        bc.enabled = visible;
    }
}
