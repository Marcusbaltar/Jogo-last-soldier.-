using UnityEngine;

public class AuraDeFogo : MonoBehaviour
{
    // Este método é chamado automaticamente quando algo entra no trigger desta aura
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica se o que entrou foi o jogador
        if (other.CompareTag("Player"))
        {
            // Pega o script do jogador e chama o método de tomar dano
            Player scriptDoJogador = other.GetComponent<Player>();
            if (scriptDoJogador != null)
            {
                scriptDoJogador.TomarDano(1);
            }
        }
    }
}