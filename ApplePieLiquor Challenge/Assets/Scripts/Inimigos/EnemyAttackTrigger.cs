using System.Collections;
using UnityEngine;

public class EnemyAttackTrigger : MonoBehaviour
{
    private enum AttackState
    {
        Neutral,
        Attacking,
        Cooldown
    }

    [Header("Ataque")]
    [SerializeField] private float tempoAteDano = 1f;
    [SerializeField] private float tempoCooldown = 1f;
    [SerializeField] private int dano = 20;

    [Header("Cores")]
    [SerializeField] private Color corNeutra = Color.white;
    [SerializeField] private Color corAtaque = Color.yellow;
    [SerializeField] private Color corGolpe = Color.red;

    private AttackState estado = AttackState.Neutral;

    private bool jogadorDentro = false;
    private GameObject jogador;

    private SpriteRenderer spriteRenderer;

    private Coroutine rotinaAtaque;

    private void OnEnable()
    {
        estado = AttackState.Neutral;
        jogadorDentro = false;
        jogador = null;
        rotinaAtaque = null;
        MudarCor(corNeutra);
    }
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            spriteRenderer.color = corNeutra;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Jogador"))
            return;

        jogadorDentro = true;
        jogador = other.gameObject;


        if (estado == AttackState.Neutral)
        {
            IniciarAtaque();
        }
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

    private void IniciarAtaque()
    {
        if (rotinaAtaque != null)
            return;

        rotinaAtaque = StartCoroutine(RotinaAtaque());
    }

    private IEnumerator RotinaAtaque()
    {

        // ESTADO: ATACANDO


        estado = AttackState.Attacking;

        // Começa a "animação" do ataque.
        MudarCor(corAtaque);

        // Espera 1 segundo até o momento do impacto.
        yield return new WaitForSeconds(tempoAteDano);


        // MOMENTO DO GOLPE


        MudarCor(corGolpe);

        // Só causa dano se o jogador ainda estiver dentro.
        if (jogadorDentro && jogador != null)
        {
            CausarDano();
        }


        // ESTADO: COOLDOWN

        estado = AttackState.Cooldown;

        float tempo = 0f;

        while (tempo < tempoCooldown)
        {
            tempo += Time.deltaTime;

            // De vermelho para amarelo progressivamente.
            float progresso = tempo / tempoCooldown;

            Color novaCor = Color.Lerp(
                corGolpe,
                corAtaque,
                progresso
            );

            MudarCor(novaCor);

            yield return null;
        }

        // FIM DO COOLDOWN

        if (jogadorDentro)
        {
            // Começa outro ataque.
            estado = AttackState.Attacking;

            MudarCor(corAtaque);

            // Continua a mesma rotina para o próximo golpe.
            rotinaAtaque = null;

            IniciarAtaque();
        }
        else
        {
            // Volta ao estado neutro.
            estado = AttackState.Neutral;

            MudarCor(corNeutra);

            rotinaAtaque = null;
        }
    }

    private void CausarDano()
    {
        PlayerHealth vida = FindFirstObjectByType<PlayerHealth>();

        if (vida != null)
        {
            vida.ReceberDano(dano);
        }
        else
        {
            Debug.LogWarning(
                "EnemyAttackTrigger: Não foi encontrado um PlayerHealth na cena."
            );
        }
    }

    private void MudarCor(Color novaCor)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = novaCor;
        }
    }
}