using System.Collections;
using UnityEngine;

public class ZumbiIA : InimigoBase // Continua herdando de InimigoBase
{
    [Header("Comportamento do Zumbi")]
    public float velocidade = 2.5f;
    public float raioDeDeteccao = 12f;
    public float raioDeAtaque = 1.5f;
    public float forcaRecuada = 5f;
    public float tempoDeCooldown = 1.5f;
    
    // --- VARIÁVEIS DE PATRULHA ---
    [Header("Comportamento de Patrulha")]
    public float raioDePatrulha = 5f;
    public float tempoParaNovaPatrulha = 4f;

    private bool estaEmCooldown = false;
    private Vector2 pontoInicial;
    private Vector2 pontoDePatrulha;
    private float contadorDeTempoPatrulha;

    // Usamos override para adicionar ao Awake do pai
    protected override void Awake()
    {
        base.Awake(); // Chama o Awake do InimigoBase
        
        // Inicializa a patrulha
        pontoInicial = transform.position;
        EscolherNovoPontoDePatrulha();
    }

    void FixedUpdate()
    {
        if (estaEmCooldown || (MenuSystem.instance != null && MenuSystem.instance.gameOver))
        {
            rb.linearVelocity = Vector2.zero;
            if (anim != null) anim.SetBool("IsWalking", false);
            return;
        }

        if (alvo != null && Vector2.Distance(alvo.position, transform.position) <= raioDeDeteccao)
        {
            // Se o jogador está perto, persegue
            Perseguir();
        }
        else
        {
            // Se o jogador está longe, patrulha
            Patrulhar();
        }
        
        if(anim != null)
        {
            anim.SetBool("IsWalking", rb.linearVelocity.magnitude > 0.1f);
        }
    }

    void Perseguir()
    {
        if (Vector2.Distance(alvo.position, transform.position) > raioDeAtaque)
        {
            MoverEmDirecao(alvo.position);
            GirarEmDirecao(alvo.position);
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    // --- MÉTODO DE PATRULHA ADICIONADO ---
    void Patrulhar()
    {
        MoverEmDirecao(pontoDePatrulha);
        GirarEmDirecao(pontoDePatrulha);

        contadorDeTempoPatrulha -= Time.fixedDeltaTime;

        // Se o zumbi chegou perto do seu destino OU o tempo acabou, escolhe um novo ponto.
        if (Vector2.Distance(transform.position, pontoDePatrulha) < 0.5f || contadorDeTempoPatrulha <= 0)
        {
            EscolherNovoPontoDePatrulha();
        }
    }

    // --- MÉTODO PARA ESCOLHER PONTO ADICIONADO ---
    void EscolherNovoPontoDePatrulha()
    {
        Vector2 pontoAleatorio = Random.insideUnitCircle * raioDePatrulha;
        pontoDePatrulha = pontoInicial + pontoAleatorio;
        contadorDeTempoPatrulha = tempoParaNovaPatrulha; // Reinicia o contador
    }
    
    // --- Funções Auxiliares e de Colisão (sem alterações) ---

    void MoverEmDirecao(Vector2 target)
    {
        rb.linearVelocity = (target - (Vector2)transform.position).normalized * velocidade;
    }

    void GirarEmDirecao(Vector2 target)
    {
        Vector2 direcao = (target - (Vector2)transform.position).normalized;
        if (direcao != Vector2.zero)
        {
            float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angulo + 90f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (estaEmCooldown) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Player scriptDoJogador = collision.gameObject.GetComponent<Player>();
            if (scriptDoJogador != null)
            {
                scriptDoJogador.TomarDano(1);
            }
            StartCoroutine(CooldownDoAtaque(collision.transform));
        }
    }

    IEnumerator CooldownDoAtaque(Transform player)
    {
        estaEmCooldown = true;
        Vector2 direcaoOposta = (transform.position - player.position).normalized;
        rb.AddForce(direcaoOposta * forcaRecuada, ForceMode2D.Impulse);
        yield return new WaitForSeconds(tempoDeCooldown);
        estaEmCooldown = false;
    }
}