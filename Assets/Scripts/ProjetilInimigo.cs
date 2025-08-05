using UnityEngine;

// Garante que o objeto sempre tenha os componentes necessários
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class ProjetilInimigo : MonoBehaviour
{
    [Header("Configurações do Projétil")]
    public float velocidade = 2f;
    public float tempoDeVida = 4f;
    public int danoCausado = 1;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Agenda a autodestruição do projétil para não poluir a cena
        Destroy(gameObject, tempoDeVida);
    }

    /// <summary>
    /// Método chamado pelo chefe para dar a direção e velocidade inicial.
    /// </summary>
    public void Inicializar(Vector2 direcao)
    {
        if (rb != null)
        {
            rb.linearVelocity = direcao.normalized * velocidade;
        }
    }

    // Chamado quando o projétil entra em um trigger de outro objeto
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Se atingimos o jogador...
        if (other.CompareTag("Player"))
        {
            // ...pegamos o script dele e causamos dano.
            Player scriptDoJogador = other.GetComponent<Player>();
            if (scriptDoJogador != null)
            {
                scriptDoJogador.TomarDano(danoCausado);
            }
            
            // Destrói o projétil após atingir o jogador
            Destroy(gameObject);
            return; // Sai da função
        }

        // Se atingimos qualquer coisa que NÃO seja outro inimigo ou o próprio chefe,
        // o projétil também se destrói (ex: uma parede).
        if (!other.CompareTag("Inimigo"))
        {
            Destroy(gameObject);
        }
    }
}