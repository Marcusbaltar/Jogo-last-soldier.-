using System.Collections;
using UnityEngine;

public class ZombieTank : InimigoBase // Herda de InimigoBase
{
    [Header("Comportamento do Zumbi Tanque")]
    public float velocidade = 1.5f; // Tanques são mais lentos
    public float raioDeAtaque = 1.8f;
    public float forcaRecuada = 2f;   // Recuada menor
    public float tempoDeCooldown = 2f;
    private bool estaEmCooldown = false;

    // FixedUpdate controla o movimento
    void FixedUpdate()
    {
        if (estaEmCooldown || (MenuSystem.instance != null && MenuSystem.instance.gameOver))
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (alvo != null)
        {
            if (Vector2.Distance(alvo.position, transform.position) > raioDeAtaque)
            {
                // Move usando a velocidade
                rb.linearVelocity = (alvo.position - transform.position).normalized * velocidade;
                GirarEmDirecao(alvo.position);
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
        
        if(anim != null)
        {
            anim.SetBool("IsWalking", rb.linearVelocity.magnitude > 0.1f);
        }
    }

    // Lógica de colisão
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (estaEmCooldown) return;
        if (collision.gameObject.CompareTag("Player"))
        {
            Player scriptDoJogador = collision.gameObject.GetComponent<Player>();
            if (scriptDoJogador != null)
            {
                scriptDoJogador.TomarDano(1); // Poderia causar mais dano: TomarDano(2)
            }
            StartCoroutine(CooldownDoAtaque(collision.transform));
        }
    }

    // Coroutine de recuada
    IEnumerator CooldownDoAtaque(Transform player)
    {
        estaEmCooldown = true;
        Vector2 direcaoOposta = (transform.position - player.position).normalized;
        rb.AddForce(direcaoOposta * forcaRecuada, ForceMode2D.Impulse);
        yield return new WaitForSeconds(tempoDeCooldown);
        estaEmCooldown = false;
    }

    // Função para girar
    void GirarEmDirecao(Vector2 target)
    {
        Vector2 direcao = (target - (Vector2)transform.position).normalized;
        if (direcao != Vector2.zero)
        {
            float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angulo - 90f);
        }
    }
}