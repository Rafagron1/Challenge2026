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
        direcao =
            novaDirecao.normalized;
    }


    private void OnEnable()
    {
        atingiuJogador = false;

        if (rotinaVida != null)
        {
            StopCoroutine(rotinaVida);
            rotinaVida = null;
        }

        rb.linearVelocity =
            Vector2.zero;


        // ======================================================
        // REINICIA A ANIMAÇÃO
        // ======================================================

        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);

            animator.Play(
                "BolaDeFogo",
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
        // TEMPO DE VIDA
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
        animator.Play("Projetil");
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

        rb.linearVelocity =
            Vector2.zero;


        PlayerHealth vida =
            other.GetComponent<PlayerHealth>();

        if (vida != null)
        {
            vida.ReceberDano(dano);
        }


        // Som de acerto
        if (audioSource != null &&
            somAtingiu != null)
        {
            audioSource.PlayOneShot(
                somAtingiu
            );
        }


        DevolverParaPool();
    }


    // ==========================================================
    // DESAPARECE APÓS 4 SEGUNDOS
    // ==========================================================

    private void DesaparecerSozinho()
    {
        if (!gameObject.activeInHierarchy)
            return;

        rb.linearVelocity =
            Vector2.zero;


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
    // POOL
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
