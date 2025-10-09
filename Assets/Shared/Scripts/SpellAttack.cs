using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpellAttack : MonoBehaviour
{
    public string Name = "Spell Name";
    public float Damage = 1;
    public float Cooldown = 0;
    public float Speed = 10;

    public GameObject HitEffectPrefab;

    public void SetDirection(Vector2 direction)
    {
        GetComponent<Rigidbody2D>().velocity = direction * Speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Wall") || collision.gameObject.CompareTag("Breakable") || collision.gameObject.CompareTag("Death"))
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("flyingEnemy"))
        {
            flyingEnemy f = collision.gameObject.GetComponent<flyingEnemy>();
            f.enemyHealth = f.enemyHealth - Damage;
            f.chase = true;
            Destroy(gameObject);

        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            groundEnemy e = collision.gameObject.GetComponent<groundEnemy>();
            e.enemyHealth = e.enemyHealth - Damage;
            e.chase = true;
            Destroy(gameObject);

        }
    }
}
