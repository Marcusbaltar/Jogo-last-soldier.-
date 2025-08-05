using UnityEngine;
using System.Collections; // Adicionado para Coroutines

public abstract class InimigoBase : MonoBehaviour
{
    [Header("Status Base do Inimigo")]
    public int vidaMaxima = 1;
    protected int vidaAtual;

    // --- VARIÁVEIS COMUNS PARA TODOS OS INIMIGOS ---
    // 'protected' significa que esta classe e seus filhos podem acessá-las
    protected Rigidbody2D rb;
    protected Animator anim;
    protected SpriteRenderer spriteRenderer;
    public Transform alvo; // O jogador

    // Awake é chamado antes do Start
    protected virtual void Awake()
    {
        // O script Pai pega todos os componentes comuns
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        vidaAtual = vidaMaxima;

        // Encontra o jogador
        GameObject jogador = GameObject.FindWithTag("Player");
        if (jogador != null)
        {
            alvo = jogador.transform;
        }
    }

    // Método para tomar dano (continua o mesmo)
    public virtual void TomarDano(int quantidade)
    {
        vidaAtual -= quantidade;
        if (vidaAtual <= 0)
        {
            Morrer();
        }
    }

    // Método para morrer
    protected virtual void Morrer()
    {
        Debug.Log(gameObject.name + " foi derrotado!");
        if (MenuSystem.instance != null)
        {
            MenuSystem.instance.ZumbiFoiEliminado(); // <--- CORREÇÃO AQUI!
        }
        Destroy(gameObject);
    }
}