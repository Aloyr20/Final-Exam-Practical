using UnityEngine;

public class Alien : MonoBehaviour
{
    [SerializeField] private int health = 1;
    [SerializeField] private bool bonusAlien;
    [SerializeField] private ScoreCounter scoreCounter;

    private ScoreRule scoreRule;
    private bool isDead;

    private void Start()
    {
        ScoreRuleFactory factory;

        if (bonusAlien)
        {
            factory = new BonusScoreFactory();
        }
        else
        {
            factory = new NormalScoreFactory();
        }

        scoreRule = factory.CreateRule();
    }

    public void TakeDamage(int damage)
    {
        if (isDead || (scoreCounter != null && scoreCounter.IsGameOver))
        {
            return;
        }

        health -= damage;

        if (health <= 0)
        {
            isDead = true;

            if (scoreCounter != null)
            {
                scoreCounter.AddScore(scoreRule.GetPoints());
            }

            Destroy(gameObject);
        }
    }
}