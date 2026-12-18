using UnityEngine;
using TMPro;

public class GameOverScreen : MonoBehaviour
{
    public TMP_Text scoreText;

    void Start()
    {
        scoreText.text = GameManager.Instance.score.ToString("D7");
    }
}