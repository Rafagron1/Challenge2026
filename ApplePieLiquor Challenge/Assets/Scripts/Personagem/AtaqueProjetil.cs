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

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private AtaqueVamp pool;
    private AudioSource audioSource;
    private Coroutine rotina;

    public void SetPool(AtaqueVamp pool)
    {
        this.pool = pool;
    }
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        // Garante que a rotina anterior não exista.
        if (rotina != null)
        {
            StopCoroutine(rotina);
        }

        rotina = StartCoroutine(RotinaAtaque());
    }

    private IEnumerator RotinaAtaque()
    {
        // Começa invisível.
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

        // Garante que o objeto esteja se movendo
        // na direção do seu eixo X.
        rb.linearVelocity = transform.up * velocidade;

        // Espera durante o tempo de vida.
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
       
        // Para imediatamente.
        

        // Interrompe a rotina de movimento/tempo.
        if (rotina != null)
        {
            StopCoroutine(rotina);
            rotina = null;
        }

        // Começa o desaparecimento.
        StartCoroutine(DesaparecerEDesativar());
    }

    private IEnumerator DesaparecerEDesativar()
    {
        yield return StartCoroutine(Desaparecer());
        DevolverParaPool();
    }

    private IEnumerator Desaparecer()
    {
        float opacidadeInicial = spriteRenderer.color.a;
        float tempo = 0f;

        while (tempo < tempoDesaparecer)
        {
            tempo += Time.deltaTime;

            float progresso = tempo / tempoDesaparecer;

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
   void DevolverParaPool()
    {
        if (pool != null)
        {
            pool.RetornarParaPool(gameObject);
        }
    }
    public void ConfigurarAudioSource(AudioSource source)
    {
        audioSource = source;
    }
    public void TocarSom(AudioClip som)
    {
        if (audioSource == null || som == null)
            return;

        audioSource.PlayOneShot(som);
    }
}