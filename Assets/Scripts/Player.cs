using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Importante para Image
using TMPro; // Importante para TextMeshProUGUI
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    // --- SINGLETON ---
    public static Player instance;

    // --- COMPONENTES ---
    private Rigidbody2D rb2d;
    private Animator anim;
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;

    [Header("Configurações de Vida")]
    public int vidaMaxima = 3;
    private int vidaAtual;
    private bool estaInvencivel = false;
    public float tempoDeInvencibilidade = 1.5f;

    [Header("Configurações de Movimento")]
    public float velocidade = 10;

    [Header("Configurações de Tiro")]
    public GameObject projetilPrefab;
    public Transform pontoDeDisparo;
    public float anguloDeTiroPermitido = 90f;
    public float taxaDeDisparo = 0.5f;
    private float proximoTiro = 0f;

    [Header("Áudio")]
    public AudioClip somDoTiro;
    public AudioClip somDeMorte;
    public AudioSource fonteAudioPassos;

    [Header("UI")]
    public Image painelDano; 
    public TextMeshProUGUI textoVidaUI; 

    [Header("Configurações de Cena")] 
    public string nomeCenaMenuPrincipal = "Menu"; // Confirme o nome da sua cena de menu.

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("Player: Instância criada e DontDestroyOnLoad aplicado.");
        }
        else
        {
            Debug.LogWarning("Player: Tentativa de criar nova instância, destruindo duplicata.");
            Destroy(gameObject);
            return;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        Debug.Log("Player: Assinando evento OnSceneLoaded.");
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Debug.Log("Player: Desassinando evento OnSceneLoaded.");
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"Player: Cena '{scene.name}' carregada. Modo: {mode}.");

        // Se a cena carregada for a cena do menu
        if (scene.name == nomeCenaMenuPrincipal) 
        {
            painelDano = null; 
            textoVidaUI = null; 

            if (MenuSystem.instance != null)
            {
                MenuSystem.instance.gameOver = false; 
            }
            this.enabled = false; // Desativar o script na cena de menu
            if(GetComponent<Collider2D>() != null) GetComponent<Collider2D>().enabled = false; 
            if(spriteRenderer != null) spriteRenderer.enabled = false; // Desativar renderização

            Debug.Log("Player: Em cena de Menu. Componentes desativados.");
            return; 
        }

        // --- PARA CENAS DE JOGO (Qualquer cena que não seja o menu) ---
        Debug.Log("Player: Em cena de Jogo. Ativando componentes e resetando estado.");

        // 1. Ativa componentes do jogador
        this.enabled = true; // Reativar o script
        if(GetComponent<Collider2D>() != null) 
        {
            GetComponent<Collider2D>().enabled = true; 
            Debug.Log("Player: Collider2D ativado.");
        }
        if(spriteRenderer != null) 
        {
            spriteRenderer.enabled = true; 
            Debug.Log("Player: SpriteRenderer ativado. Cor: " + spriteRenderer.color);
        } else {
            Debug.LogWarning("Player: SpriteRenderer não encontrado!");
        }

        // 2. IMPORTANTE: Resetar a posição do jogador para o ponto de spawn da CENA ATUAL
        GameObject spawnPoint = GameObject.FindWithTag("PlayerSpawnPoint"); 
        if (spawnPoint != null)
        {
            this.transform.position = spawnPoint.transform.position;
            Debug.Log("Player: Posicionado no PlayerSpawnPoint: " + spawnPoint.name + " em " + this.transform.position);
        }
        else
        {
            this.transform.position = Vector3.zero; 
            Debug.LogWarning("Player: PlayerSpawnPoint (com tag 'PlayerSpawnPoint') NÃO ENCONTRADO na cena: " + scene.name + ". Jogador posicionado em (0,0,0).");
        }

        // 3. Resetar vida e estado (AQUI vidaAtual é resetada)
        vidaAtual = vidaMaxima;
        estaInvencivel = false;
        // AtualizarUIdeVida(); // <<< ESTA LINHA FOI MOVIDA PARA DEPOIS DE ENCONTRAR A UI

        if (MenuSystem.instance != null)
        {
            MenuSystem.instance.gameOver = false; 
            Debug.Log("Player: MenuSystem.gameOver definido como FALSE.");
        }

        // --- REMOVIDA: A lógica do Cinemachine foi removida daqui. ---
        // --- FIM DA REMOÇÃO DO CINEMACHINE ---


        // 4. Re-encontrar referências da UI de Jogo
        GameObject painelDanoObj = GameObject.Find("PainelDano"); // Nomes ajustados para o que você tinha nas cenas
        if (painelDanoObj != null)
        {
            painelDano = painelDanoObj.GetComponent<Image>();
            if (painelDano != null) painelDano.color = new Color(1f, 0f, 0f, 0f); 
            Debug.Log("Player: PainelDano encontrado e cor resetada.");
        }
        else
        {
             Debug.LogWarning("Player: PainelDano NÃO ENCONTRADO na cena: " + scene.name);
        }

        GameObject textoVidaUIObj = GameObject.Find("TextoVida"); // Nomes ajustados para o que você tinha nas cenas
        if (textoVidaUIObj != null)
        {
            textoVidaUI = textoVidaUIObj.GetComponent<TextMeshProUGUI>();
            Debug.Log("Player: TextoVida encontrado.");
        }
        else
        {
             Debug.LogWarning("Player: TextoVida NÃO ENCONTRADO na cena: " + scene.name);
        }

        // <<< AGORA SIM: AtualizarUIdeVida() é chamada DEPOIS que textoVidaUI foi encontrado!
        AtualizarUIdeVida(); 
        Debug.Log("Player: UI de Vida atualizada após encontrar o texto.");


    }

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        Debug.Log("Player: Start chamado. Componentes iniciais obtidos.");
    }

    void Update()
    {
        if (MenuSystem.instance != null && MenuSystem.instance.gameOver)
        {
            if (rb2d != null) rb2d.linearVelocity = Vector2.zero;
            if (anim != null) anim.SetBool("Andando", false);
            if (fonteAudioPassos != null && fonteAudioPassos.isPlaying)
            {
                fonteAudioPassos.Stop();
            }
            return; 
        }

        HandleMovementAndRotation();
        HandleShooting();
    }

    void HandleMovementAndRotation()
    {
        float eixox = Input.GetAxis("Horizontal");
        float eixoy = Input.GetAxis("Vertical");
        if (rb2d != null) 
        {
            rb2d.linearVelocity = new Vector2(eixox, eixoy).normalized * velocidade;
        }

        if (eixox != 0 || eixoy != 0)
        {
            if (fonteAudioPassos != null && !fonteAudioPassos.isPlaying) fonteAudioPassos.Play();
            Vector2 direcao = new Vector2(eixox, eixoy);
            float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angulo - 90f);
            if (anim != null) anim.SetBool("Andando", true); 
        }
        else
        {
            if (fonteAudioPassos != null && fonteAudioPassos.isPlaying) fonteAudioPassos.Stop();
            if (anim != null) anim.SetBool("Andando", false); 
        }
    }

    void HandleShooting()
    {
        if (Input.GetMouseButton(0) && Time.time > proximoTiro)
        {
            proximoTiro = Time.time + taxaDeDisparo;
            Atirar();
        }
    }

    void Atirar()
    {
        if (projetilPrefab == null || pontoDeDisparo == null) return;
        if (Camera.main == null) { Debug.LogWarning("Player: Câmera principal não encontrada para Atirar."); return; } 

        Vector2 posicaoMouseNoMundo = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direcaoDoTiro = (posicaoMouseNoMundo - (Vector2)pontoDeDisparo.position).normalized;
        Vector2 direcaoFrenteJogador = transform.up;
        float anguloEntreFrenteETiro = Vector2.Angle(direcaoFrenteJogador, direcaoDoTiro);
        if (anguloEntreFrenteETiro > anguloDeTiroPermitido) return; 
        float angulo = Mathf.Atan2(direcaoDoTiro.y, direcaoDoTiro.x) * Mathf.Rad2Deg;
        Quaternion rotacaoDoTiro = Quaternion.Euler(0f, 0f, angulo - 90f);
        GameObject bala = Instantiate(projetilPrefab, pontoDeDisparo.position, rotacaoDoTiro);
        Projetil scriptDaBala = bala.GetComponent<Projetil>();
        if (scriptDaBala != null)
        {
            scriptDaBala.Inicializar(direcaoDoTiro);
        }
        if (audioSource != null && somDoTiro != null)
        {
            audioSource.PlayOneShot(somDoTiro);
        }
    }

    public void TomarDano(int quantidade)
    {
        if (estaInvencivel) return;

        vidaAtual -= quantidade;
        AtualizarUIdeVida(); 

        StartCoroutine(EfeitoPiscar());
        StartCoroutine(EfeitoTelaVermelha()); 

        if (vidaAtual <= 0)
        {
            Morrer();
        }
    }

    private void Morrer()
    {
        Debug.Log("Player: Jogador morreu! Retornando ao menu...");
        TocarSomDeMorte();

        if (MenuSystem.instance != null)
        {
            MenuSystem.instance.gameOver = true; 
            MenuSystem.instance.AtivarGameOver(); 
        }

        if (fonteAudioPassos != null && fonteAudioPassos.isPlaying) 
        {
            fonteAudioPassos.Stop(); 
            Debug.Log("Som de passos parado ao morrer.");
        }

        // --- AS LINHAS ABAIXO CONTINUAM COMENTADAS! ---
        // this.enabled = false;
        // if(GetComponent<Collider2D>() != null) GetComponent<Collider2D>().enabled = false; 
        // if(spriteRenderer != null) spriteRenderer.enabled = false; 

        SceneManager.LoadScene(nomeCenaMenuPrincipal); 
    }

    public void TocarSomDeMorte()
    {
        if (audioSource != null && somDeMorte != null)
        {
            AudioSource.PlayClipAtPoint(somDeMorte, transform.position);
        }
    }

    void AtualizarUIdeVida()
    {
        if (textoVidaUI != null) 
        {
            textoVidaUI.text = "Vidas: " + vidaAtual;
        }
    }

    IEnumerator EfeitoPiscar()
    {
        estaInvencivel = true;
        float duracaoPisca = tempoDeInvencibilidade / 10f;
        for (int i = 0; i < 5; i++)
        {
            if (spriteRenderer == null) break; 
            spriteRenderer.color = new Color(1f, 1f, 1f, 0.5f);
            yield return new WaitForSeconds(duracaoPisca);
            if (spriteRenderer == null) break; 
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(duracaoPisca);
        }
        estaInvencivel = false;
    }

    IEnumerator EfeitoTelaVermelha()
    {
        if (painelDano == null) yield break; 
        painelDano.color = new Color(1f, 0f, 0f, 0.4f);
        yield return new WaitForSeconds(0.15f);
        if (painelDano == null) yield break; 
        painelDano.color = new Color(1f, 0f, 0f, 0f);
    }
}