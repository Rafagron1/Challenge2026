using System.Collections;
using UnityEngine;

public class AtaqueProjetil : MonoBehaviour
{
    [Header("Movimento")]
    [SerializeField] private float velocidade = 8f;
    [SerializeField] private float tempoDeVida = 4f;

    [Header("Aparência")]
    [SerializeField] private float tempoAparecer = 0.25f;
    [SerializeField] private float tempoDesaparecer = 0.1f;

    [Header("Sons")]
    [SerializeField] private AudioClip somAtivar;
    [SerializeField] private AudioClip somDesativar;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    private AtaqueVamp pool;
    private AudioSource audioSource;

    private Coroutine rotina;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetPool(AtaqueVamp pool)
    {
        this.pool = pool;
    }

    public void ConfigurarAudioSource(AudioSource source)
    {
        audioSource = source;
    }

    private void OnEnable()
    {
        // Toca o som de ativação usando
        // o AudioSource externo.
        TocarSom(somAtivar);

        if (rotina != null)
        {
            StopCoroutine(rotina);
        }

        rotina = StartCoroutine(RotinaAtaque());
    }

    private IEnumerator RotinaAtaque()
    {
        DefinirOpacidade(0f);

        // ==========================================
        // APARECER
        // ==========================================

        float tempo = 0f;

        while (tempo < tempoAparecer)
        {
            tempo += Time.deltaTime;

            float progresso = tempo / tempoAparecer;

            DefinirOpacidade(progresso);

            yield return null;
        }

        DefinirOpacidade(1f);

        // ==========================================
        // MOVIMENTO
        // ==========================================

        rb.linearVelocity = transform.up * velocidade;

        yield return new WaitForSeconds(tempoDeVida);

        // ==========================================
        // FIM DO ATAQUE
        // ==========================================

        rb.linearVelocity = Vector2.zero;

        yield return StartCoroutine(Desaparecer());

        DevolverParaPool();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Inimigo"))
            return;

        rb.linearVelocity = Vector2.zero;

        if (rotina != null)
        {
            StopCoroutine(rotina);
            rotina = null;
        }

        TocarSom(somDesativar);
        StartCoroutine(DesaparecerEDesativar());
    }

    private IEnumerator DesaparecerEDesativar()
    {
        yield return StartCoroutine(Desaparecer());

        DevolverParaPool();
    }

    private IEnumerator Desaparecer()
    {
        float opacidadeInicial =
            spriteRenderer.color.a;

        float tempo = 0f;

        while (tempo < tempoDesaparecer)
        {
            tempo += Time.deltaTime;

            float progresso =
                tempo / tempoDesaparecer;

            float opacidade = Mathf.Lerp(
                opacidadeInicial,
                0f,
                progresso
            );

            DefinirOpacidade(opacidade);

            yield return null;
        }

        DefinirOpacidade(0f);
    }

    private void DefinirOpacidade(float opacidade)
    {
        Color cor = spriteRenderer.color;
        cor.a = opacidade;
        spriteRenderer.color = cor;
    }

    private void TocarSom(AudioClip som)
    {
        if (audioSource == null || som == null)
            return;

        audioSource.PlayOneShot(som);
    }

    private void DevolverParaPool()
    {
        // Toca ANTES de desativar o objeto.
        // O AudioSource é externo, então o som
        // continuará mesmo depois do SetActive(false).

        if (pool != null)
        {
            pool.RetornarParaPool(gameObject);
        }
    }
}