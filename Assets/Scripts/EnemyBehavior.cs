using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public int health = 3;
    public int damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // When touching the player
        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }

        // When hit by player's attack
        if (other.CompareTag("PlayerAttack"))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log("Enemy hit! Remaining HP: " + health);

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}