using Chapter.Singleton;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private GameObject bulletPrefab;

    private void Update()
    {
        if (FormationController.Instance != null && FormationController.Instance.IsGameOver)
        {
            return;
        }

        MovePlayer();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    private void MovePlayer()
    {
        float input = Input.GetAxisRaw("Horizontal");

        Vector3 position = transform.position;
        position.x += input * moveSpeed * Time.deltaTime;
        position.x = Mathf.Clamp(position.x, -7.5f, 7.5f);

        transform.position = position;
    }

    private void Shoot()
    {
        if (bulletPrefab == null)
        {
            return;
        }

        Vector3 spawnPosition = transform.position + Vector3.up * 0.5f;
        Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
    }
}