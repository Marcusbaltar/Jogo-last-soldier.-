using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI; // Importante para usar o componente Button

public class MenuSystem : MonoBehaviour
{
    // --- SINGLETON ---
    public static MenuSystem instance;

    [Header("Estado do Jogo")]
    public bool gameOver = false;

    [Header("UI de Jogo")]
    public GameObject painelGameOver;
    public GameObject painelVitoria;
    public TextMeshProUGUI textoContagemZumbis;

    [Header("UI de Menu")] 
    public GameObject painelMenuPrincipal; // O Canvas do Menu (renomeado para PainelMenuPrincipal)
    public Button playButton; // <--- NOVO: Referência ao botão de Play. Este campo aparecerá no Inspector!

    [Header("Configuração de Fases")]
    public string tagDosInimigos = "Inimigo";
    public string nomeCenaMenu = "Menu"; // Confirme o nome da sua cena de menu.
    public string nomePrimeiraFase = "Wave 1"; // Confirme o nome da sua primeira fase.

    // Variáveis privadas
    private int totalZumbisNaCena;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("MenuSystem: Instância criada e DontDestroyOnLoad aplicado.");
        }
        else
        {
            Debug.LogWarning("MenuSystem: Tentativa de criar nova instância, destruindo duplicata.");
            Destroy(gameObject);
            return;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        Debug.Log("MenuSystem: Assinando evento OnSceneLoaded.");
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Debug.Log("MenuSystem: Desassinando evento OnSceneLoaded.");
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f; // Garante que o tempo do jogo não esteja pausado
        Debug.Log("MenuSystem: Cena carregada, DESPAUSANDO JOGO! Time.timeScale = " + Time.timeScale);

        Debug.Log($"MenuSystem: Cena '{scene.name}' carregada. Modo: {mode}.");

        if (scene.name == nomeCenaMenu) // Se a cena carregada é a cena do menu
        {
            Debug.Log("MenuSystem: Entrou na lógica de menu.");
            ResetGameAndActivateMenu();
        }
        else // Se é uma cena de jogo (Wave 1, 2, 3...)
        {
            Debug.Log("MenuSystem: Entrou na lógica de fase de jogo.");
            StartCoroutine(ConfigurarNovaFase());
        }
    }

    private IEnumerator ConfigurarNovaFase()
    {
        gameOver = false; // Reseta o estado de game over para a nova fase
        Debug.Log("MenuSystem: Configurando nova fase. gameOver = false.");

        painelGameOver = FindInactiveObjectByName("PainelGameOver");
        painelVitoria = FindInactiveObjectByName("PainelVitoria");

        // Verificação do Contador de Zumbis para a cena do boss
        string currentSceneName = SceneManager.GetActiveScene().name;
        // ATENÇÃO: Substitua "NomeDaSuaCenaDoBoss" pelo NOME EXATO da sua cena da última wave/boss!
        // Se não tiver cena de boss especial, pode apagar o 'if/else' e deixar só a busca.
        if (currentSceneName != "NomeDaSuaCenaDoBoss") 
        {
            GameObject textoObj = FindInactiveObjectByName("TextoContagemInimigos"); 
            if (textoObj != null)
            {
                textoContagemZumbis = textoObj.GetComponent<TextMeshProUGUI>();
                Debug.Log("MenuSystem: TextoContagemInimigos encontrado.");
            }
            else
            {
                Debug.LogError("MenuSystem: NÃO FOI POSSÍVEL ENCONTRAR O 'TextoContagemInimigos' na cena: " + currentSceneName + ". Verifique o nome do objeto na Hierarquia!");
            }
        }
        else // É a cena do boss, não esperamos o contador de zumbis
        {
            textoContagemZumbis = null; // Garante que a referência esteja nula
            Debug.LogWarning("MenuSystem: Cena do Boss (" + currentSceneName + "): Contador de zumbis não é esperado nesta fase.");
        }


        // Logs de erro para ajudar a depurar se os painéis de UI não forem encontrados.
        if (painelGameOver == null) Debug.LogError("MenuSystem: NÃO FOI POSSÍVEL ENCONTRAR O 'PainelGameOver' NA CENA. Verifique se o nome do objeto na Hierarquia está correto!");
        if (painelVitoria == null) Debug.LogError("MenuSystem: NÃO FOI POSSÍVEL ENCONTRAR O 'PainelVitoria' NA CENA. Verifique se o nome do objeto na Hierarquia está correto!");

        // Garante que os painéis de Game Over e Vitória estejam desativados no início de uma fase.
        if (painelGameOver != null) painelGameOver.SetActive(false);
        if (painelVitoria != null) painelVitoria.SetActive(false);
        // Garante que o painel principal do menu esteja desativado se estamos numa cena de jogo.
        if (painelMenuPrincipal != null) painelMenuPrincipal.SetActive(false);


        yield return new WaitForEndOfFrame(); // Espera um frame para garantir que todos os objetos estejam inicializados.

        // Conta o número total de inimigos na cena atual.
        totalZumbisNaCena = GameObject.FindGameObjectsWithTag(tagDosInimigos).Length;
        Debug.Log("MenuSystem: FASE CONFIGURADA. Inimigos para eliminar: " + totalZumbisNaCena);
        AtualizarTextoContagem(); // Atualiza o texto de contagem na UI.

        // Se a fase começar sem inimigos (ou com 0), avança para a próxima.
        if (totalZumbisNaCena <= 0 && SceneManager.GetActiveScene().name != nomeCenaMenu)
        {
            Debug.LogWarning("MenuSystem: A fase começou sem inimigos. Indo para a próxima fase.");
            StartCoroutine(VitoriaSequencia());
        }
    }

    public void ResetGameAndActivateMenu()
    {
        gameOver = false; // Garante que o estado de game over seja resetado
        Debug.Log("MenuSystem: ResetGameAndActivateMenu chamado. gameOver = false.");

        // Desativa quaisquer painéis de Game Over ou Vitória que possam estar ativos.
        if (painelGameOver != null) painelGameOver.SetActive(false);
        if (painelVitoria != null) painelVitoria.SetActive(false);

        // Re-encontra e ativa o painel principal do menu.
        painelMenuPrincipal = FindInactiveObjectByName("PainelMenuPrincipal"); 
        if (painelMenuPrincipal != null)
        {
            painelMenuPrincipal.SetActive(true);
            Debug.Log("MenuSystem: Painel Menu Principal Ativado.");
        }
        else
        {
            Debug.LogError("MenuSystem: NÃO FOI POSSÍVEL ENCONTRAR O 'PainelMenuPrincipal' na cena do Menu. Verifique o nome do objeto na Hierarquia!");
        }

        // Encontra e atribui o listener ao botão de Play via código.
        if (playButton == null)
        {
            GameObject playButtonObj = FindInactiveObjectByName("PlayButton"); 
            if (playButtonObj != null)
            {
                playButton = playButtonObj.GetComponent<Button>();
            }
            else
            {
                Debug.LogError("MenuSystem: NÃO FOI POSSÍVEL ENCONTRAR O 'PlayButton' na cena do Menu. Verifique o nome do objeto na Hierarquia está correto E se está atribuído no Inspector!");
            }
        }

        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners(); // Limpa todos os listeners anteriores (VITAL para evitar duplicação)
            playButton.onClick.AddListener(IniciarJogo); // Adiciona o método IniciarJogo como listener do clique.
            Debug.Log("MenuSystem: Listener do botão Play atribuído.");
        }

        ResetGameStats(); 
    }

    private void ResetGameStats()
    {
        Debug.Log("MenuSystem: Resetando estatísticas do jogo...");
        gameOver = false; 
        totalZumbisNaCena = 0; 
    }


    // --- MÉTODOS DE CONTROLE DE JOGO ---

    public void ZumbiFoiEliminado()
    {
        if (gameOver) return; 

        totalZumbisNaCena--; 
        AtualizarTextoContagem(); 

        if (totalZumbisNaCena <= 0) 
        {
            StartCoroutine(VitoriaSequencia()); 
        }
    }

    public void AtivarGameOver()
    {
        if (gameOver) return; 

        gameOver = true; 

        if (painelMenuPrincipal != null) painelMenuPrincipal.SetActive(false); 

        if (painelGameOver != null)
        {
            painelGameOver.SetActive(true); 
            Time.timeScale = 0f; // Pausa o jogo.
            Debug.Log("MenuSystem: Jogo PAUSADO! Time.timeScale = " + Time.timeScale);
        }
    }

    private void AtualizarTextoContagem()
    {
        if (textoContagemZumbis != null) 
        {
            textoContagemZumbis.text = "Inimigos: " + totalZumbisNaCena; 
        }
    }

    // --- COROUTINES PARA TRANSIÇÕES ---

    private IEnumerator VitoriaSequencia()
    {
        if (painelVitoria != null)
        {
            painelVitoria.SetActive(true); 
        }

        yield return new WaitForSeconds(2.5f); 

        int proximaCenaIndex = SceneManager.GetActiveScene().buildIndex + 1; 

        if (proximaCenaIndex < SceneManager.sceneCountInBuildSettings) 
        {
            SceneManager.LoadScene(proximaCenaIndex); 
        }
        else
        {
            VoltarAoMenu(); 
        }
    }

    // --- MÉTODOS PARA SEREM CHAMADOS POR BOTÕES DA UI ---

    public void IniciarJogo()
    {
        Debug.Log("MenuSystem: Botão Iniciar Jogo Clicado!"); 
        SceneManager.LoadScene(nomePrimeiraFase); 
    }

    public void ReiniciarFase()
    {
        Debug.Log("MenuSystem: Botão Reiniciar Fase Clicado!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); 
    }

    public void VoltarAoMenu()
    {
        Debug.Log("MenuSystem: Botão Voltar ao Menu Clicado!"); 
        SceneManager.LoadScene(nomeCenaMenu); 
    }

    public void SairDoJogo()
    {
        Debug.Log("MenuSystem: Saindo do Jogo..."); 
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; 
        #endif
    }

    // --- MÉTODO AUXILIAR PARA ENCONTRAR OBJETOS INATIVOS ---
    private GameObject FindInactiveObjectByName(string name)
    {
        Transform[] objs = Resources.FindObjectsOfTypeAll<Transform>() as Transform[];
        for (int i = 0; i < objs.Length; i++)
        {
            if (objs[i].hideFlags == HideFlags.None)
            {
                if (objs[i].name == name)
                {
                    return objs[i].gameObject; 
                }
            }
        }
        return null; 
    }
}