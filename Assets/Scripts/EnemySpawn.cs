using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public Transform player;
    public float spawnInterval = 3f;
    public AudioClip spawnSound;

    private float timer;

    void Update()
    {
        if (player == null)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            int index = Random.Range(0, spawnPoints.Length);
            Instantiate(enemyPrefab, spawnPoints[index].position, Quaternion.identity);

            if (spawnSound != null)
            {
                AudioSource.PlayClipAtPoint(spawnSound, Camera.main.transform.position);
            }
        }
    }
}
