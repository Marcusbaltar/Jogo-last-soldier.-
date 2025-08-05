using UnityEngine;

public class BossMusicManager : MonoBehaviour
{
    [Tooltip("Arraste o arquivo de áudio da música do chefe aqui.")]
    public AudioClip musicaDoChefe;

    [Tooltip("Digite o nome EXATO do objeto que toca a música nas outras fases.")]
    public string nomeDoObjetoMusicaAntiga = "SoundManager"; // << IMPORTANTE!

    void Start()
    {
        // --- Parte 1: Encontra e Para a Música Antiga ---

        // Procura na cena por um GameObject com o nome que especificamos.
        GameObject objetoMusicaAntiga = GameObject.Find(nomeDoObjetoMusicaAntiga);

        // Se encontrou o objeto...
        if (objetoMusicaAntiga != null)
        {
            // ...pega o AudioSource dele e o desativa.
            AudioSource audioSourceAntigo = objetoMusicaAntiga.GetComponent<AudioSource>();
            if (audioSourceAntigo != null)
            {
                audioSourceAntigo.Stop(); // Para a música
                Debug.Log("Música de fundo principal (" + nomeDoObjetoMusicaAntiga + ") parada.");
            }
        }

        // --- Parte 2: Toca a Música Nova ---

        // Pega o AudioSource deste próprio objeto para tocar a música do chefe.
        AudioSource audioSourceChefe = GetComponent<AudioSource>();
        if (audioSourceChefe != null && musicaDoChefe != null)
        {
            audioSourceChefe.clip = musicaDoChefe;
            audioSourceChefe.loop = true;
            audioSourceChefe.Play();
            Debug.Log("Tocando música do chefe!");
        }
    }
}