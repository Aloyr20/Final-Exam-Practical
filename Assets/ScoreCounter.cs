using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreCounter : MonoBehaviour
{
    private int score;
    private string result;

    public bool IsGameOver { get; private set; }

    public void AddScore(int points)
    {
        if (IsGameOver)
        {
            return;
        }

        score += points;
    }

    public void EndRound(bool won)
    {
        if (IsGameOver)
        {
            return;
        }

        IsGameOver = true;

        if (won)
        {
            result = "You win!";
        }
        else
        {
            result = "Game over!";
        }
    }

    private void Update()
    {
        if (IsGameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(20, 20, 200, 30), "Score: " + score);

        if (IsGameOver)
        {
            GUI.Label(new Rect(20, 55, 300, 30), result + " Press R to restart.");
        }
    }
}
