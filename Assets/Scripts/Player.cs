using UnityEngine;

public class PlayerMovement2D : MonoBehaviour
{
    public float moveSpeed = 0.8f;    // Velocidade de movimento do jogador
    public Rigidbody2D rb;          // Referência ao componente Rigidbody2D

    private Vector2 movementInput;   // Vetor para armazenar o input de movimento

    void Start()
    {
        // Pega o componente Rigidbody2D automaticamente
        rb = GetComponent<Rigidbody2D>();

        // Para movimento top-down ou livre, geralmente queremos que a gravidade não afete o jogador.
        // Se você ainda quiser gravidade por algum motivo, pode comentar a linha abaixo.
        rb.gravityScale = 0f;

        // Também é uma boa ideia congelar a rotação no eixo Z se você não quiser que o
        // jogador gire devido a colisões.
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        // --- Captura de Input ---
        // Movimentação horizontal (teclas A/D ou setas Esquerda/Direita)
        float moveX = Input.GetAxisRaw("Horizontal"); // Usar GetAxisRaw para input mais responsivo sem suavização
        // Movimentação vertical (teclas W/S ou setas Cima/Baixo)
        float moveY = Input.GetAxisRaw("Vertical");   // Usar GetAxisRaw

        // Armazena o input de movimento
        movementInput = new Vector2(moveX, moveY);

        // Opcional: Virar o sprite do jogador para a direção horizontal do movimento
        FlipSprite(moveX);
    }

    void FixedUpdate()
    {
        // --- Aplica Movimentação ---
        // Normaliza o vetor de movimento para que a velocidade seja consistente em todas as direções
        // (evita que o jogador se mova mais rápido na diagonal).
        // Multiplica pelo moveSpeed e pelo Time.fixedDeltaTime para um movimento suave e independente de frame rate.
        // Se você quer um movimento mais direto (setando a velocidade), use:
        // rb.velocity = movementInput.normalized * moveSpeed;

        // Para um movimento que se sente um pouco mais "físico" ao empurrar:
        rb.MovePosition(rb.position + movementInput.normalized * moveSpeed * Time.fixedDeltaTime);

        // Alternativa (mais comum para controle direto da velocidade):
        // rb.velocity = movementInput.normalized * moveSpeed;
        // Se estiver usando rb.velocity, certifique-se de que o "Drag" (Arrasto Linear) do Rigidbody2D
        // está configurado para um valor que faça o jogador parar quando não houver input,
        // ou defina rb.velocity = Vector2.zero quando não houver input.

        // Vamos usar a atribuição direta da velocidade por ser mais comum para este tipo de controle:
        if (movementInput.magnitude > 0.1f) // Se houver input
        {
            rb.linearVelocity = movementInput.normalized * moveSpeed;
        }
        else // Se não houver input, para o personagem
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    void FlipSprite(float horizontalInput)
    {
        // Vira o sprite do jogador horizontalmente dependendo da direção do input
        // Esta função só lida com o flip horizontal. Se você precisar de rotação
        // para cima/baixo, precisará de uma lógica diferente (ex: transform.rotation).
        if (horizontalInput > 0.01f) // Movendo para a direita
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (horizontalInput < -0.01f) // Movendo para a esquerda
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        // Se horizontalInput for próximo de 0, ele mantém a última direção.
        // Você pode querer ajustar isso se o seu personagem tiver uma direção "neutra" ou
        // se a orientação vertical também afetar o sprite.
    }
}