using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public AudioClip deathSound;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (deathSound != null)
            {
                AudioSource.PlayClipAtPoint(deathSound, Camera.main.transform.position);
            }

            Destroy(gameObject);
        }
    }
}