using System.Collections;
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [Header("Movimento")]
    [SerializeField] private float velocidade = 8f;
    [SerializeField] private float tempoDeVida = 4f;

    [Header("Dano")]
    [SerializeField] private int dano = 20;

    [Header("Animação")]
    [SerializeField] private Animator animator;

    [Header("Sons")]
    [SerializeField] private AudioClip somCriado;
    [SerializeField] private AudioClip somAtingiu;
    [SerializeField] private AudioClip somDesapareceu;

    private Rigidbody2D rb;

    private EnemyProjectilePool pool;

    private AudioSource audioSource;

    private Vector2 direcao;

    private Coroutine rotinaVida;

    private bool atingiuJogador;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    public void ConfigurarPool(
        EnemyProjectilePool novaPool
    )
    {
        pool = novaPool;
    }

    public void ConfigurarAudioSource(
        AudioSource novoAudioSource
    )
    {
        audioSource = novoAudioSource;
    }

    public void ConfigurarDirecao(
        Vector2 novaDirecao
    )
    {
        direcao = novaDirecao.normalized;
    }

    // ==========================================================
    // ATIVAÇÃO PELA POOL
    // ==========================================================

    private void OnEnable()
    {
        atingiuJogador = false;

        // Para qualquer rotina anterior
        if (rotinaVida != null)
        {
            StopCoroutine(rotinaVida);
            rotinaVida = null;
        }

        // Para o Rigidbody
        rb.linearVelocity = Vector2.zero;


        // ======================================================
        // REINICIA A ANIMAÇÃO
        // ======================================================

        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);

            animator.Play(
                "Projetil",
                0,
                0f
            );
        }


        // ======================================================
        // SOM DE CRIAÇÃO
        // ======================================================

        if (audioSource != null &&
            somCriado != null)
        {
            audioSource.PlayOneShot(
                somCriado
            );
        }


        // ======================================================
        // COMEÇA CONTADOR DE VIDA
        // ======================================================

        rotinaVida =
            StartCoroutine(
                ControlarVida()
            );
    }

    private IEnumerator ControlarVida()
    {
        yield return new WaitForSeconds(
            tempoDeVida
        );

        DesaparecerSozinho();
    }

    // ==========================================================
    // ANIMATION EVENT
    // ==========================================================

    public void Disparar()
    {
        if (!gameObject.activeInHierarchy)
            return;

        rb.linearVelocity =
            direcao * velocidade;
    }

    // ==========================================================
    // COLISÃO
    // ==========================================================

    private void OnTriggerEnter2D(
        Collider2D other
    )
    {
        if (atingiuJogador)
            return;

        if (!other.CompareTag("Jogador"))
            return;

        atingiuJogador = true;


        // Para o movimento
        rb.linearVelocity =
            Vector2.zero;


        // ======================================================
        // DANO
        // ======================================================

        PlayerHealth vida =
            other.GetComponent<PlayerHealth>();

        if (vida != null)
        {
            vida.ReceberDano(dano);
        }


        // ======================================================
        // SOM DE ACERTO
        // ======================================================

        if (audioSource != null &&
            somAtingiu != null)
        {
            audioSource.PlayOneShot(
                somAtingiu
            );
        }


        // Retorna imediatamente
        DevolverParaPool();
    }

    // ==========================================================
    // TEMPO DE VIDA TERMINOU
    // ==========================================================

    private void DesaparecerSozinho()
    {
        if (!gameObject.activeInHierarchy)
            return;

        rb.linearVelocity =
            Vector2.zero;


        // ======================================================
        // SOM DE DESAPARECIMENTO
        // ======================================================

        if (audioSource != null &&
            somDesapareceu != null)
        {
            audioSource.PlayOneShot(
                somDesapareceu
            );
        }


        DevolverParaPool();
    }

    // ==========================================================
    // RETORNO PARA POOL
    // ==========================================================

    private void DevolverParaPool()
    {
        if (rotinaVida != null)
        {
            StopCoroutine(rotinaVida);
            rotinaVida = null;
        }

        if (pool != null)
        {
            pool.RetornarParaPool(
                gameObject
            );
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}