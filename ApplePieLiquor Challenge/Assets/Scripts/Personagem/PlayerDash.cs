using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public class PlayerDash : MonoBehaviour
{
    [Header("Dash")]
    [SerializeField] private float velocidadeDash = 20f;
    [SerializeField] private float duracaoDash = 0.2f;
    [SerializeField] private float cooldownDash = 1f;

    [Header("Massa")]
    [SerializeField] private float massaDuranteDash = 100f;

    [Header("Empurrão")]
    [SerializeField] private float forcaEmpurrao = 20f;

    [Header("UI do Dash")]
    [SerializeField] private GameObject indicadorDash;

    [SerializeField, Range(0f, 1f)]
    private float opacidadePronto = 0.8f;

    [SerializeField, Range(0f, 1f)]
    private float opacidadeCooldown = 0.4f;

    private Rigidbody2D rb;
    private Camera cameraPrincipal;

    private bool podeDash = true;
    private bool dashing = false;

    private float massaOriginal;

    public bool EstaDashing => dashing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        cameraPrincipal = Camera.main;

        massaOriginal = rb.mass;

        AtualizarUI();
    }

    private void Update()
    {
        if ((Input.GetKeyDown(KeyCode.LeftShift) ||
             Input.GetKeyDown(KeyCode.RightShift)) &&
            podeDash &&
            !dashing)
        {
            StartCoroutine(ExecutarDash());
        }
    }

    private IEnumerator ExecutarDash()
    {
        dashing = true;
        podeDash = false;

        // UI entra em cooldown
        AtualizarUI();

        // ==========================================
        // DIREÇÃO DO MOUSE
        // ==========================================

        Vector3 mouseWorldPosition =
            cameraPrincipal.ScreenToWorldPoint(Input.mousePosition);

        mouseWorldPosition.z = transform.position.z;

        Vector2 direcao =
            mouseWorldPosition - transform.position;

        if (direcao.sqrMagnitude < 0.001f)
        {
            dashing = false;
            podeDash = true;

            AtualizarUI();

            yield break;
        }

        direcao.Normalize();


        // ==========================================
        // MASSA
        // ==========================================

        massaOriginal = rb.mass;
        rb.mass = massaDuranteDash;


        // ==========================================
        // DASH
        // ==========================================

        rb.linearVelocity = direcao * velocidadeDash;


        // Aguarda o fim do dash
        yield return new WaitForSeconds(duracaoDash);


        // ==========================================
        // FINALIZA DASH
        // ==========================================

        rb.linearVelocity = Vector2.zero;

        rb.mass = massaOriginal;

        dashing = false;


        // ==========================================
        // COOLDOWN
        // ==========================================

        yield return new WaitForSeconds(cooldownDash);

        podeDash = true;

        // UI volta a indicar que o dash está pronto
        AtualizarUI();
    }

    private void AtualizarUI()
    {
        if (indicadorDash == null)
            return;

        float opacidade;

        if (podeDash)
        {
            opacidade = opacidadePronto;
        }
        else
        {
            opacidade = opacidadeCooldown;
        }

        // Pega o Image do Panel e de todos os filhos
        Image[] imagens = indicadorDash.GetComponentsInChildren<Image>(true);

        foreach (Image imagem in imagens)
        {
            Color cor = imagem.color;
            cor.a = opacidade;
            imagem.color = cor;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!dashing)
            return;

        if (!collision.gameObject.CompareTag("Inimigo"))
            return;

        Rigidbody2D inimigoRb =
            collision.gameObject.GetComponent<Rigidbody2D>();

        if (inimigoRb == null)
            return;

        Vector2 direcao =
            (collision.transform.position - transform.position).normalized;

        inimigoRb.AddForce(
            direcao * forcaEmpurrao,
            ForceMode2D.Impulse
        );
    }
}
