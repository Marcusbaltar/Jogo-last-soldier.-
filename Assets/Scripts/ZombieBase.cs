using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Garante que este objeto sempre tenha os componentes necess�rios para um zumbi b�sico
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(SpriteRenderer))]
// [RequireComponent(typeof(Animator))] // Opcional, se nem todos os zumbis ter�o Animator imediatamente
// [RequireComponent(typeof(AudioSource))] // Opcional, se nem todos os zumbis ter�o AudioSource imediatamente
public class ZombieBase : MonoBehaviour
{
    [Header("Configura��es de Vida do Zumbi")]
    [Tooltip("A quantidade m�xima de vida que este zumbi possui.")]
    public int vidaMaxima = 3;
    protected int vidaAtual; // 'protected' para que as classes filhas possam acessar e modificar

    [Tooltip("O dano que este zumbi causa ao jogador em um ataque corpo a corpo.")]
    public int danoAoJogador = 1;

    [Header("Configura��es de Movimento")]
    [Tooltip("A velocidade de movimento base deste zumbi.")]
    public float velocidadeMovimento = 2f;

    [Header("Componentes Comuns")]
    protected Rigidbody2D rb2d;
    protected Animator anim;
    protected SpriteRenderer spriteRenderer;
    protected AudioSource audioSource; // Para sons de morte, etc.

    [Header("Efeitos")]
    [Tooltip("Prefab de part�culas ou objeto visual a ser instanciado na morte do zumbi.")]
    public GameObject efeitoMortePrefab;
    [Tooltip("Som a ser reproduzido quando este zumbi morre.")]
    public AudioClip somMorteZumbi;

    // A classe base inicializa componentes comuns e a vida do zumbi.
    protected virtual void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>(); // Pode ser null se n�o houver um AudioSource anexado

        // Garante que o Rigidbody2D n�o gire por f�sica e n�o seja afetado pela gravidade
        if (rb2d != null)
        {
            rb2d.freezeRotation = true;
            rb2d.gravityScale = 0f;
        }

        vidaAtual = vidaMaxima; // Inicializa a vida do zumbi com a vida m�xima
    }

    // M�todo para o zumbi tomar dano de proj�teis ou outras fontes.
    public virtual void TomarDano(int quantidadeDano)
    {
        if (vidaAtual <= 0) return; // J� morto, n�o toma mais dano

        vidaAtual -= quantidadeDano;
        Debug.Log(gameObject.name + " tomou " + quantidadeDano + " de dano. Vida atual: " + vidaAtual);

        // Inicia uma Coroutine para um efeito visual de dano (ex: piscar vermelho)
        StartCoroutine(EfeitoDanoVisual());

        if (vidaAtual <= 0)
        {
            Morrer(); // Chama o m�todo de morte se a vida chegou a zero ou menos
        }
    }

    // L�gica de morte do zumbi.
    protected virtual void Morrer()
    {
        Debug.Log(gameObject.name + " Morreu!");

        // Toca o som de morte do zumbi
        if (audioSource != null && somMorteZumbi != null)
        {
            audioSource.PlayOneShot(somMorteZumbi);
        }

        // Instancia o efeito de morte (part�culas, sangue, etc.) na posi��o do zumbi
        if (efeitoMortePrefab != null)
        {
            Instantiate(efeitoMortePrefab, transform.position, Quaternion.identity);
        }

        // Avisa ao MenuSystem que um zumbi foi eliminado, para que a contagem seja atualizada.
        // Isso � crucial para a l�gica de jogo que depende do n�mero de zumbis restantes.
        if (MenuSystem.instance != null)
        {
            MenuSystem.instance.ZumbiFoiEliminado();
        }

        // Desativa o colisor para que o zumbi morto n�o interaja mais
        if (GetComponent<Collider2D>() != null) GetComponent<Collider2D>().enabled = false;

        // Desativa o renderizador de sprite para que o zumbi desapare�a visualmente
        if (spriteRenderer != null) spriteRenderer.enabled = false;

        // Para qualquer movimento residual do Rigidbody
        if (rb2d != null) rb2d.linearVelocity = Vector2.zero;

        // Para qualquer anima��o de "Andando" ou outras anima��es ativas
        if (anim != null) anim.SetBool("Andando", false);

        // Desativa este script (e quaisquer scripts de IA que herdem dele)
        // Isso impede que o zumbi continue executando l�gica ap�s a morte
        this.enabled = false;

        // Destr�i o GameObject do zumbi ap�s um pequeno atraso.
        // Isso permite que o som de morte e o efeito visual tenham tempo para serem reproduzidos antes do objeto desaparecer completamente.
        Destroy(gameObject, 0.5f);
    }

    // Coroutine para criar um efeito visual tempor�rio (ex: piscar vermelho) quando o zumbi toma dano.
    protected IEnumerator EfeitoDanoVisual()
    {
        if (spriteRenderer != null)
        {
            Color corOriginal = spriteRenderer.color; // Guarda a cor original do sprite
            spriteRenderer.color = Color.red; // Muda a cor para vermelho
            yield return new WaitForSeconds(0.1f); // Espera por um curto per�odo
            spriteRenderer.color = corOriginal; // Retorna � cor original
        }
    }

    // Este m�todo � chamado quando este zumbi colide fisicamente com outro objeto.
    // Usado aqui para detectar proj�teis do jogador e fazer o zumbi tomar dano.
    // � virtual para que classes filhas possam sobrescrev�-lo se necess�rio.
    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        // Verifica se o objeto com o qual colidiu tem a tag "ProjetilDoJogador".
        // Certifique-se de que seus prefabs de proj�til do jogador tenham essa tag.
        if (collision.gameObject.CompareTag("ProjetilDoJogador"))
        {
            // Tenta obter o script 'Projetil' do objeto colidido.
            Projetil proj = collision.gameObject.GetComponent<Projetil>();
            if (proj != null)
            {
                TomarDano(proj.danoCausado); // Chama o m�todo para o zumbi tomar dano do proj�til
                Destroy(collision.gameObject); // Destr�i o proj�til ap�s o impacto
            }
        }
    }
}