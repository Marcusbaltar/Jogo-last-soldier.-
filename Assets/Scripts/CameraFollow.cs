using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // Variável para armazenar a referência ao transform do jogador.
    // Não precisa ser pública, pois vamos encontrá-la via código.
    private Transform playerTransform;

    [Header("Configurações da Câmera")]
    [Tooltip("A 'suavidade' com que a câmera segue o jogador. Menor valor = mais suave.")]
    [SerializeField] private float smoothSpeed = 0.125f;
    
    [Tooltip("O deslocamento da câmera em relação ao jogador.")]
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10);

    [Tooltip("A tag que identifica o objeto do jogador. Padrão é 'Player'.")]
    [SerializeField] private string playerTag = "Player";

    // O método Start é chamado uma vez quando a cena carrega.
    // Ideal para encontrar o jogador.
    void Start()
    {
        FindPlayer();
    }

    // LateUpdate é chamado depois de todos os Updates.
    // É a melhor prática para lógicas de câmera, pois garante que o jogador
    // já se moveu naquele frame.
    void LateUpdate()
    {
        // Se, por algum motivo, a referência ao jogador for perdida,
        // tentamos encontrá-lo novamente. Isso torna o script mais robusto.
        if (playerTransform == null)
        {
            FindPlayer();
            // Se ainda assim não encontrar, sai do método para evitar erros.
            if (playerTransform == null)
            {
                return;
            }
        }

        // Posição desejada para a câmera (posição do jogador + deslocamento).
        Vector3 desiredPosition = playerTransform.position + offset;

        // Interpola suavemente da posição atual da câmera para a posição desejada.
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Atualiza a posição da câmera.
        transform.position = smoothedPosition;
    }

    /// <summary>
    /// Procura pelo objeto do jogador na cena usando a tag definida e armazena seu transform.
    /// </summary>
    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag(playerTag);

        if (playerObject != null)
        {
            // Se encontrou, armazena a referência ao transform.
            playerTransform = playerObject.transform;
            Debug.Log("Câmera encontrou o jogador: " + playerObject.name);
        }
        else
        {
            // Se não encontrou, avisa no console.
            Debug.LogWarning("A câmera não conseguiu encontrar um objeto com a tag: " + playerTag);
        }
    }
}
