using UnityEngine;
using UnityEngine.InputSystem; // libera o uso do Input System novo

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public Vector2 facingDirection = Vector2.down; // NOVO

    private Rigidbody2D rb;          // Guarda a referencia do Rigid boddy que eu coloquei , assim o player se move
    private InputAction moveAction;  // Permite que o sistema leia as teclas de especificas de movimento
    private Vector2 moveInput;       // o "move input" serve para guardar o valor recebido pelo "move action"

    //Vai rodar apenas 1 vez 
    void Start()
    {
        // Busca o rigidbody 
        rb = GetComponent<Rigidbody2D>();

        // No inicio o programa o " fiend action" vai atras  da ação move "move" dentro do "input stytem" que após e guardada "move action" para depois poder ser usada no update.

        moveAction = InputSystem.actions.FindAction("Move");
    }

    // o "update" recebe o papel de uma função dentro do script o qual continua rodando a cada quadro até que o script é desativado
    void Update()
    {
        // O ReadValue lê, naquele momento, a direção que está sendo apertada na ação , e a entrega como um Vector2 para ser guardada no moveInput.
        moveInput = moveAction.ReadValue<Vector2>();

        if (moveInput != Vector2.zero)   // NOVO
        {                                // NOVO
            facingDirection = moveInput; // NOVO
        }                                // NOVO
    }

    // o FixedUpdate é quase como uma variante do Update; a diferença é que ele tem um ritmo fixo, e por isso se coloca o código do Rigidbody dentro dele, pois ambos funcionam no mesmo ritmo
    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * speed;
    }
}
//O linearVelocity define a velocidade do Rigidbody; multiplicando a direção do teclado pela rapidez, o personagem anda para aquele lado, e a física cuida de mover e de parar nas paredes.
