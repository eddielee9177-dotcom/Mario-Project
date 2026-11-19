using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    #region Tunable Parameters
    public string levelScene = "SampleScene";
    #endregion

    void Start()
    {
        Checkpoint.reached = false;
        PlayerController.carriedLives = -1;
        PlayerController.carriedScore = 0;
    }

    void Update()
    {
        if (Input.GetButtonDown("Submit") || Input.GetButtonDown("Jump"))
        {
            SceneManager.LoadScene(levelScene);
        }
    }
}
