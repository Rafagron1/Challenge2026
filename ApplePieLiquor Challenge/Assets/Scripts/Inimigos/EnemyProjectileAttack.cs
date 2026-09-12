using System.Collections;
using UnityEngine;

public class EnemyProjectileAttack : MonoBehaviour
{
    [Header("Referências do Inimigo")]
    [SerializeField] private Animator animator;

    [Tooltip("Filho do inimigo de onde o projétil será disparado.")]
    [SerializeField] private Transform ancoraProjetil;

    [Header("Áudio do Inimigo")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somAtaque;

    [Header("Ataque")]
    [SerializeField] private float coolDownAtaque = 0.5f;

    private EnemyProjectilePool pool;

    private bool jogadorDentro = false;
    private bool atacando = false;

    private GameObject jogador;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        // Procura a Pool criada pelo objeto Globais.
        pool = FindFirstObjectByType<EnemyProjectilePool>();

        if (pool == null)
        {
            Debug.LogError(
                "EnemyProjectileAttack: Não foi encontrada uma EnemyProjectilePool na cena.",
                gameObject
            );
        }

        if (ancoraProjetil == null)
        {
            Debug.LogWarning(
                "EnemyProjectileAttack: A âncora do projétil não foi configurada.",
                gameObject
            );
        }
    }

    private void OnEnable()
    {
        jogadorDentro = false;
        jogador = null;
        atacando = false;

        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);

            animator.Play(
                "MumiaIdle",
                0,
                0f
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Jogador"))
            return;

        jogadorDentro = true;
        jogador = other.gameObject;

        AtaqueIniciado();
        print("trigou");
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

        if (animator != null)
        {
            animator.Play("MumiaCasting");
            print("atacando");
        }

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
            // Tenta encontrar novamente caso a referência tenha sido perdida.
            pool = FindFirstObjectByType<EnemyProjectilePool>();

            if (pool == null)
            {
                Debug.LogError(
                    "EnemyProjectileAttack: EnemyProjectilePool não encontrada.",
                    gameObject
                );

                return;
            }
        }

        if (ancoraProjetil == null)
        {
            Debug.LogError(
                "EnemyProjectileAttack: Âncora do projétil não configurada.",
                gameObject
            );

            return;
        }

        // Pega um projétil da Pool.
        print("tenta pegar projetil");
        GameObject projetil = pool.PegarProjetil();

        if (projetil == null)
            print("não tem projetil");
            return;

        print("achou projetil");


        // ======================================================
        // POSIÇÃO
        // ======================================================

        projetil.transform.position =
            ancoraProjetil.position;


        // ======================================================
        // DIREÇÃO
        // ======================================================

        Vector2 direcao =
            ancoraProjetil.right.normalized;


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
        // ATIVA O PROJÉTIL
        // ======================================================

        projetil.SetActive(true);
        print("lançou projetil");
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
        if (animator != null)
        {
            animator.Play(
                "MumiaIdle",
                0,
                0f
            );
        }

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
            if (animator != null)
            {
                animator.Play(
                    "MumiaIdle",
                    0,
                    0f
                );
            }
        }
    }
}
