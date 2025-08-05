using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Projetil : MonoBehaviour
{
    [Header("Configurações do Projétil")]
    public float velocidade = 20f;
    public float tempoDeVida = 2f;
    public int danoCausado = 1;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, tempoDeVida);
    }

    public void Inicializar(Vector2 direcao)
    {
        if (rb != null)
        {
            rb.linearVelocity = direcao * velocidade;
        }
    }

    // Usaremos OnTriggerEnter2D para que a bala não tenha um impacto físico, apenas detecte
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Tenta pegar o componente InimigoBase do objeto que atingimos
        InimigoBase inimigo = other.GetComponent<InimigoBase>();

        // Se o objeto atingido tiver o script InimigoBase (ou um de seus filhos)...
        if (inimigo != null)
        {
            // ...manda ele tomar dano.
            inimigo.TomarDano(danoCausado);
            // E a bala se destrói.
            Destroy(gameObject);
            return; // Sai da função para não colidir com outras coisas
        }

        // Se o que atingimos não for o jogador nem outro projétil, a bala também se destrói (ex: uma parede).
        if (!other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}