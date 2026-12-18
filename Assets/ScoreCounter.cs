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
        if (IsGameOver) return;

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
}
