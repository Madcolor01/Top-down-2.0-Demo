using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 2f;
    public AudioClip enemyDeathSound;
    public AudioClip wallHitSound;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector2 direction)
    {
        GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (enemyDeathSound != null)
            {
                AudioSource.PlayClipAtPoint(enemyDeathSound, Camera.main.transform.position);
            }

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Wall"))
        {
            if (wallHitSound != null)
            {
                AudioSource.PlayClipAtPoint(wallHitSound, Camera.main.transform.position);
            }

            Destroy(gameObject);
        }
    }
}