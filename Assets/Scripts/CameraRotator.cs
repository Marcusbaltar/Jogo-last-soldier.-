using UnityEngine;

public class CameraRotator : MonoBehaviour
{
    // O LateUpdate é chamado depois que todos os Updates e movimentos aconteceram.
    // É o lugar ideal para lógicas de câmera.
    void LateUpdate()
    {
        // Reseta a rotação da câmera para não girar com o pai (Player).
        // Quaternion.identity significa 'sem rotação', ou rotação padrão.
        transform.rotation = Quaternion.identity; 
    }
}