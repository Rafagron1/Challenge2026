using System.Collections;
using UnityEngine;

public class EnemyProjectileAttack : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Animator animator;
    [SerializeField] private EnemyProjectilePool pool;

    [Tooltip("Filho do inimigo de onde o projétil será criado.")]
    [SerializeField] private Transform ancoraProjetil;

    [Header("Áudio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somAtaque;

    [Header("Ataque")]
    [SerializeField] private float coolDownAtaque = 0.5f;

    private bool jogadorDentro = false;
    private bool atacando = false;

    private GameObject jogador;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void OnEnable()
    {
        jogadorDentro = false;
        jogador = null;
        atacando = false;

        animator.Rebind();
        animator.Update(0f);

        animator.Play("InimigoIdle", 0, 0f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Jogador"))
            return;

        jogadorDentro = true;
        jogador = other.gameObject;

        AtaqueIniciado();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Jogador"))
            return;

        if (other.gameObject == jogador)
        {
            jogadorDentro = false;
            jogador = null;
        }
    }

    private void AtaqueIniciado()
    {
        if (atacando)
            return;

        atacando = true;

        animator.Play(
            "InimigoAtaque",
            0,
            0f
        );

        if (audioSource != null && somAtaque != null)
        {
            audioSource.PlayOneShot(somAtaque);
        }
    }

    // ==========================================================
    // ANIMATION EVENT
    // ==========================================================

    public void DispararProjetil()
    {
        if (pool == null)
        {
            Debug.LogWarning(
                "EnemyProjectileAttack: Pool não configurada.",
                this
            );

            return;
        }

        if (ancoraProjetil == null)
        {
            Debug.LogWarning(
                "EnemyProjectileAttack: Âncora do projétil não configurada.",
                this
            );

            return;
        }

        GameObject projetil = pool.PegarProjetil();

        if (projetil == null)
            return;


        // ======================================================
        // POSIÇÃO DA ÂNCORA
        // ======================================================

        projetil.transform.position =
            ancoraProjetil.position;


        // ======================================================
        // DIREÇÃO DO INIMIGO
        // ======================================================

        Vector2 direcao = ancoraProjetil.right;


        // ======================================================
        // ROTAÇÃO
        // ======================================================

        float angulo =
            Mathf.Atan2(
                direcao.y,
                direcao.x
            ) * Mathf.Rad2Deg;

        projetil.transform.rotation =
            Quaternion.Euler(
                0f,
                0f,
                angulo
            );


        // ======================================================
        // CONFIGURA O PROJÉTIL
        // ======================================================

        EnemyProjectile scriptProjetil =
            projetil.GetComponent<EnemyProjectile>();

        if (scriptProjetil != null)
        {
            scriptProjetil.ConfigurarDirecao(direcao);
        }


        // ======================================================
        // ATIVA
        // ======================================================

        projetil.SetActive(true);
    }

    // ==========================================================
    // ANIMATION EVENT
    // ==========================================================

    public void FinalizaAtaque()
    {
        StartCoroutine(FinalizarAtaque());
    }

    private IEnumerator FinalizarAtaque()
    {
        animator.Play(
            "InimigoIdle",
            0,
            0f
        );

        yield return new WaitForSeconds(
            coolDownAtaque
        );

        atacando = false;

        if (jogadorDentro && jogador != null)
        {
            AtaqueIniciado();
        }
        else
        {
            animator.Play(
                "InimigoIdle",
                0,
                0f
            );
        }
    }
}