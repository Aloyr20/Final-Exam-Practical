using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        body.MovePosition(body.position + Vector2.up * speed * Time.fixedDeltaTime);

        if (body.position.y > 6f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Alien alien = other.GetComponent<Alien>();

        if (alien == null)
        {
            return;
        }

        alien.TakeDamage(1);
        Destroy(gameObject);
    }
}