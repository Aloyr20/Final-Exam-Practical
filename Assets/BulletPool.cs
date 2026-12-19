using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [SerializeField] private int maxPoolSize = 64;

    private List<Bullet> enemies = new List<Bullet>();

    public void CreatePool(Bullet bulletPrefab)
    {
        if (enemies.Count > 0)
        {
            return;
        }

        for (int i = 0; i < maxPoolSize; i++)
        {
            Bullet bullet = Instantiate(bulletPrefab, transform);
            bullet.SetPool(this);
            bullet.gameObject.SetActive(false);
            enemies.Add(bullet);
        }
    }

    public Bullet GetBullet(Vector3 position, float lifetime)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (!enemies[i].gameObject.activeSelf)
            {
                enemies[i].transform.position = position;
                enemies[i].transform.rotation = Quaternion.identity;
                enemies[i].gameObject.SetActive(true);
                enemies[i].SetLifetime(lifetime);
                return enemies[i];
            }
        }

        return null;
    }

    public void ReturnToPool(Bullet enemy)
    {
        enemy.gameObject.SetActive(false);
    }
}