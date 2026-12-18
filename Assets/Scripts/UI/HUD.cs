using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    #region UI References
    public RectTransform healthBar;
    public TMP_Text scoreText;
    public TMP_Text livesText;
    #endregion

    private PlayerController player;

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
    }

    void Update()
    {
        if (player == null) return;

        healthBar.localScale = new Vector3(1f, (float)player.health / player.maxHealth, 1f);
        scoreText.text = GameManager.Instance.score.ToString("D7");
        livesText.text = "x" + GameManager.Instance.lives;
    }
}