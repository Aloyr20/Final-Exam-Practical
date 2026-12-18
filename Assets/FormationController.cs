using UnityEngine;
namespace Chapter.Singleton
{
    public class FormationController : Singleton<FormationController>
    {
        [SerializeField] private float moveSpeed = 1.5f;
        [SerializeField] private float dropDistance = 0.4f;
        [SerializeField] private float horizontalLimit = 5f;
        [SerializeField] private float loseHeight = -3.5f;
        [SerializeField] private ScoreCounter scoreCounter;

        private float direction = 1f;

        public bool IsGameOver
        {
            get
            {
                return scoreCounter != null && scoreCounter.IsGameOver;
            }
        }

        private void Update()
        {
            if (scoreCounter == null || IsGameOver)
            {
                return;
            }

            MoveFormation();
            CheckRound();
        }

        private void MoveFormation()
        {
            Vector3 position = transform.position;
            position.x += direction * moveSpeed * Time.deltaTime;

            if (position.x >= horizontalLimit || position.x <= -horizontalLimit)
            {
                position.x = Mathf.Clamp(position.x, -horizontalLimit, horizontalLimit);

                direction *= -1f;
                position.y -= dropDistance;
            }

            transform.position = position;
        }

        private void CheckRound()
        {
            if (transform.childCount == 0)
            {
                scoreCounter.EndRound(true);
                return;
            }

            foreach (Transform alien in transform)
            {
                if (alien.position.y <= loseHeight)
                {
                    scoreCounter.EndRound(false);
                    return;
                }
            }
        }
    }
}