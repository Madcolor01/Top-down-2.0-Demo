using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public GameObject projectilePrefab;
    public AudioClip shootSound;

    private PlayerMovement movement;
    private InputAction attackAction;

    void Start()
    {
        movement = GetComponent<PlayerMovement>();
        attackAction = InputSystem.actions.FindAction("Attack");
    }

    void Update()
    {
        if (attackAction.WasPressedThisFrame())
        {
            GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            projectile.GetComponent<Projectile>().Launch(movement.facingDirection);

            if (shootSound != null)
            {
                AudioSource.PlayClipAtPoint(shootSound, Camera.main.transform.position);
            }
        }
    }
}
