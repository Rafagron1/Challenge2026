using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movimento")]
    [SerializeField] private float velocidade = 5f;

    [Header("Animação")]
    [SerializeField] private Animator animator;

    [Header("Ataque")]
    [SerializeField] private float intervaloAtaque = 1.5f;

    private Rigidbody2D rb;
    private Vector2 movimento;

    private bool atacando = false;
    private Coroutine rotinaAtaque;

    private float tempoInicioAtaque;

    private static readonly int IdleHash =
        Animator.StringToHash("IdleVampiro");

    private static readonly int AndandoHash =
        Animator.StringToHash("Andando");

    private static readonly int AtaqueHash =
        Animator.StringToHash("Ataque");

    private PlayerDash playerDash;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerDash = GetComponent<PlayerDash>();
        // Pega o Animator do primeiro filho
        if (transform.childCount > 0)
        {
            animator = transform.GetChild(0).GetComponent<Animator>();
        }

        if (animator == null)
        {
            Debug.LogError(
                "Player: Não foi encontrado um Animator no primeiro filho.",
                this
            );
        }
    }


    private void Start()
    {
        animator.Play(IdleHash, 0, 0f);
    }


    private void Update()
    {
        // =========================
        // MOVIMENTO
        // =========================

        movimento.x = Input.GetAxisRaw("Horizontal");
        movimento.y = Input.GetAxisRaw("Vertical");

        movimento = movimento.normalized;


        // =========================
        // ATAQUE
        // =========================

        if (Input.GetMouseButtonDown(0))
        {
            if (!atacando)
            {
                rotinaAtaque = StartCoroutine(RotinaAtaque());
            }
        }


        // =========================
        // ANIMAÇÃO NORMAL
        // =========================

        if (!atacando)
        {
            AtualizarAnimacaoMovimento();
        }
    }


    private void FixedUpdate()
    {
        if (playerDash != null && playerDash.EstaDashing)
        {
            return;
        }

        rb.MovePosition(
            rb.position +
            movimento * velocidade * Time.fixedDeltaTime
        );
    }


    private void AtualizarAnimacaoMovimento()
    {
        if (atacando)
            return;
        if (movimento != Vector2.zero)
        {
            animator.Play(AndandoHash, 0);
        }
        else
        {
            animator.Play(IdleHash, 0);
        }
    }


    private IEnumerator RotinaAtaque()
    {
        atacando = true;

        while (Input.GetMouseButton(0))
        {
            tempoInicioAtaque = Time.time;

            // Inicia ataque no Animator do filho
            animator.Play(AtaqueHash, 0, 0f);

            // Descobre a duração da animação
            float duracaoAnimacao =
                animator.GetCurrentAnimatorStateInfo(0).length;

            yield return new WaitForSeconds(duracaoAnimacao);


            // Volta para Idle/Andando enquanto espera
            if (Input.GetMouseButton(0))
            {
                AtualizarAnimacaoMovimento();
            }


            // Calcula quanto falta para completar 1,5 segundos
            float tempoDecorrido =
                Time.time - tempoInicioAtaque;

            float tempoRestante =
                intervaloAtaque - tempoDecorrido;

            if (tempoRestante > 0)
            {
                yield return new WaitForSeconds(tempoRestante);
            }
        }


        atacando = false;

        AtualizarAnimacaoMovimento();

        rotinaAtaque = null;
    }
}