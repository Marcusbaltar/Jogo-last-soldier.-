using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossIA : InimigoBase
{
    [Header("UI do Chefe")]
    public Slider barraDeVidaUI;

    [Header("Comportamento Geral")]
    public float velocidade = 2f;
    public float raioDeAtaque = 12f;
    public float cooldownEntreAtaques = 4f;
    [Header("Comportamento de Perseguição")] // <-- NOVO HEADER
    public float perseguirOffsetDistancia = 1f; // Distância máxima do ponto de perseguição em relação ao player
    public float perseguirOffsetFrequencia = 1f; // Com que frequência o ponto de perseguição é atualizado (em segundos)
    private float proximoOffsetChangeTime = 0f;
    private Vector2 currentPerseguirOffset = Vector2.zero; // O offset atual para onde o boss está indo

    [Header("Habilidade 1: Barreira de Fogo")]
    public GameObject auraDeFogoObjeto; // Objeto da aura de dano
    public float duracaoBarreira = 2f;
    public float velocidadeRotacaoBarreira = 180f; // Graus por segundo para rotação
    public float tempoDeAvisoBarreira = 0.5f; // Tempo de aviso antes da aura de dano se ativar
    public float cooldownEspecificoBarreiraDeFogo = 5f; // Cooldown apenas para esta habilidade
    private float proximoUsoBarreiraDeFogo = 0f; // Tempo em que a Barreira de Fogo poderá ser usada novamente
    public float chanceBarreiraDeFogo = 33f; // Porcentagem de chance para esta habilidade

    [Header("Habilidade 2: Fragmentos (Leque)")]
    public GameObject projetilFragmentoPrefab;
    public Transform pontoDeDisparo;
    public int numeroDeFragmentos = 5;
    public float anguloDoLeque = 60f;
    public float chanceFragmentos = 33f;

    [Header("Habilidade 3: Bola de Fogo")]
    public GameObject projetilBolaDeFogoPrefab;
    public float chanceBolaDeFogo = 34f;
    
    private bool podeAgir = true; 

    protected override void Awake()
    {
        base.Awake();
        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.gameObject.SetActive(true);
            barraDeVidaUI.maxValue = vidaMaxima;
            AtualizarBarraDeVida();
        }

        if (auraDeFogoObjeto != null)
        {
            auraDeFogoObjeto.SetActive(false);
        }

        proximoUsoBarreiraDeFogo = Time.time;
        proximoOffsetChangeTime = Time.time; // Inicializa o tempo para o primeiro offset
    }

    void FixedUpdate()
    {
        if (alvo == null || (MenuSystem.instance != null && MenuSystem.instance.gameOver))
        {
            if (rb != null) rb.linearVelocity = Vector2.zero;
            if (anim != null) anim.SetBool("IsWalking", false);
            return;
        }

        float distanciaDoAlvo = Vector2.Distance(alvo.position, transform.position);

        if (podeAgir)
        {
            Perseguir(); // Agora Perseguir() tem uma lógica de offset
        }
        else 
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (podeAgir && distanciaDoAlvo <= raioDeAtaque)
        {
            EscolherAtaqueAleatorio();
        }

        if (anim != null)
        {
            anim.SetBool("IsWalking", rb.linearVelocity.magnitude > 0.1f);
        }
    }

    // --- MÉTODO PERSEGUIR MODIFICADO ---
    void Perseguir()
    {
        // Só calcula um novo offset a cada 'perseguirOffsetFrequencia' segundos
        if (Time.time >= proximoOffsetChangeTime)
        {
            // Gera um ponto aleatório dentro de um círculo e o normaliza, depois multiplica pela distância
            // Isso cria um vetor de offset aleatório.
            currentPerseguirOffset = Random.insideUnitCircle.normalized * perseguirOffsetDistancia;
            proximoOffsetChangeTime = Time.time + perseguirOffsetFrequencia;
        }

        // O ponto alvo para onde o boss vai se mover é a posição do player + o offset atual
        Vector2 targetPos = (Vector2)alvo.position + currentPerseguirOffset;

        // Move o boss em direção a este ponto de offset
        MoverEmDirecao(targetPos);
        
        // O boss ainda gira para olhar diretamente para o player, mesmo que se mova para o lado
        GirarEmDirecao(alvo.position); 
    }

    // --- ESCOLHER ATAQUE ALEATÓRIO E HABILIDADES (CÓDIGO ANTERIOR, SEM ALTERAÇÕES) ---
    void EscolherAtaqueAleatorio()
    {
        if (!podeAgir) return; 

        List<(int id, float chance)> habilidadesCandidatas = new List<(int id, float chance)>();
        float totalChanceDisponivel = 0f; 

        if (Time.time >= proximoUsoBarreiraDeFogo)
        {
            habilidadesCandidatas.Add((1, chanceBarreiraDeFogo)); 
            totalChanceDisponivel += chanceBarreiraDeFogo;
        }

        habilidadesCandidatas.Add((2, chanceFragmentos));
        totalChanceDisponivel += chanceFragmentos;

        habilidadesCandidatas.Add((3, chanceBolaDeFogo));
        totalChanceDisponivel += chanceBolaDeFogo;
        
        if (habilidadesCandidatas.Count == 0 || totalChanceDisponivel <= 0.001f)
        {
            StartCoroutine(CooldownGeral());
            return; 
        }

        podeAgir = false; 

        float randomValue = Random.Range(0f, totalChanceDisponivel); 
        int ataqueEscolhido = -1; 

        foreach (var habilidade in habilidadesCandidatas)
        {
            randomValue -= habilidade.chance; 
            if (randomValue <= 0) 
            {
                ataqueEscolhido = habilidade.id;
                break; 
            }
        }

        if (ataqueEscolhido == -1 && habilidadesCandidatas.Count > 0)
        {
             ataqueEscolhido = habilidadesCandidatas[0].id;
        }
        else if (ataqueEscolhido == -1)
        {
            StartCoroutine(CooldownGeral()); 
            return;
        }

        switch (ataqueEscolhido)
        {
            case 1:
                StartCoroutine(HabilidadeBarreira());
                proximoUsoBarreiraDeFogo = Time.time + cooldownEspecificoBarreiraDeFogo; 
                break;
            case 2:
                StartCoroutine(HabilidadeFragmentos());
                break;
            case 3:
                StartCoroutine(HabilidadeBolaDeFogo());
                break;
        }
    }

    IEnumerator HabilidadeBarreira()
    {
        if (anim != null) anim.SetTrigger("ConjurarBarreira");
        yield return new WaitForSeconds(tempoDeAvisoBarreira); 

        if (auraDeFogoObjeto != null)
        {
            auraDeFogoObjeto.SetActive(true);
        }

        float tempoDecorrido = 0f;
        while (tempoDecorrido < duracaoBarreira)
        {
            float anguloParaGirar = velocidadeRotacaoBarreira * Time.deltaTime;
            transform.Rotate(0, 0, anguloParaGirar);
            tempoDecorrido += Time.deltaTime;
            yield return null; 
        }

        if (auraDeFogoObjeto != null)
        {
            auraDeFogoObjeto.SetActive(false);
        }
        StartCoroutine(CooldownGeral());
    }

    IEnumerator HabilidadeFragmentos()
    {
        if (projetilFragmentoPrefab == null || pontoDeDisparo == null || alvo == null)
        {
            StartCoroutine(CooldownGeral());
            yield break;
        }
        if (anim != null) anim.SetTrigger("LancarFragmentos");
        yield return new WaitForSeconds(0.5f); 
        GirarEmDirecao(alvo.position); 
        Vector2 direcaoParaJogador = (alvo.position - pontoDeDisparo.position).normalized;
        float anguloBase = Mathf.Atan2(direcaoParaJogador.y, direcaoParaJogador.x) * Mathf.Rad2Deg - 90f; 
        float anguloInicial = -anguloDoLeque / 2;
        float anguloPorFragmento = numeroDeFragmentos > 1 ? anguloDoLeque / (numeroDeFragmentos - 1) : 0; 
        for (int i = 0; i < numeroDeFragmentos; i++)
        {
            float anguloAtual = anguloInicial + (i * anguloPorFragmento);
            Quaternion rotacaoDoFragmento = Quaternion.Euler(0, 0, anguloBase + anguloAtual);
            GameObject frag = Instantiate(projetilFragmentoPrefab, pontoDeDisparo.position, rotacaoDoFragmento);
            ProjetilInimigo scriptFrag = frag.GetComponent<ProjetilInimigo>();
            if(scriptFrag != null) scriptFrag.Inicializar(frag.transform.up); 
        }
        StartCoroutine(CooldownGeral());
    }

    IEnumerator HabilidadeBolaDeFogo()
    {
        if (projetilBolaDeFogoPrefab == null || pontoDeDisparo == null || alvo == null)
        {
            StartCoroutine(CooldownGeral());
            yield break;
        }
        if (anim != null) anim.SetTrigger("LancarBolaDeFogo");
        yield return new WaitForSeconds(0.75f); 
        GirarEmDirecao(alvo.position); 
        Vector2 direcaoDoTiro = (alvo.position - pontoDeDisparo.position).normalized;
        float angulo = Mathf.Atan2(direcaoDoTiro.y, direcaoDoTiro.x) * Mathf.Rad2Deg;
        Quaternion rotacaoDoTiro = Quaternion.Euler(0f, 0f, angulo - 90f); 
        GameObject bola = Instantiate(projetilBolaDeFogoPrefab, pontoDeDisparo.position, rotacaoDoTiro);
        ProjetilInimigo scriptBola = bola.GetComponent<ProjetilInimigo>();
        if(scriptBola != null) scriptBola.Inicializar(direcaoDoTiro); 
        StartCoroutine(CooldownGeral());
    }

    IEnumerator CooldownGeral()
    {
        yield return new WaitForSeconds(cooldownEntreAtaques);
        podeAgir = true; 
    }
    
    public override void TomarDano(int dano)
    {
        base.TomarDano(dano); 
        AtualizarBarraDeVida();
    }

    protected override void Morrer()
    {
        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.gameObject.SetActive(false);
        }
        base.Morrer();
    }

    void AtualizarBarraDeVida()
    {
        if (barraDeVidaUI != null)
        {
            barraDeVidaUI.value = vidaAtual;
        }
    }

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
}