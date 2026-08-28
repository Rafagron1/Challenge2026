using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;


public class AtaqueVamp : MonoBehaviour
{
    [Header("Pool")]
    [SerializeField] private ObjectPool objectPool;
    [SerializeField] private GameObject ataquePrefab;

    [Header("Ataque")]
    [SerializeField] private float cooldown = 1.5f;

    [Tooltip("Tempo entre detectar o clique e puxar o ataque da pool.")]
    [SerializeField] private float atrasoParaPuxar = 0f;

    private bool podeAtacar = true;

    private Camera cameraPrincipal;

    private void OnEnable()
    {
        podeAtacar = true;
    }
    private void Awake()
    {
        cameraPrincipal = Camera.main;
    }

    private void Update()
    {
        // Detecta se o botão esquerdo está sendo segurado.
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // Botão esquerdo do mouse está sendo segurado?
        if (Input.GetMouseButton(0) && podeAtacar)
        {
            IniciarAtaque();
        }
    }

    private void IniciarAtaque()
    {
        // O cooldown começa IMEDIATAMENTE.
        podeAtacar = false;

        // O atraso acontece depois que o cooldown já começou.
        StartCoroutine(PrepararAtaque());
    }

    private IEnumerator PrepararAtaque()
    {
        // Espera o atraso configurado.
        if (atrasoParaPuxar > 0f)
        {
            yield return new WaitForSeconds(atrasoParaPuxar);
        }

        // Puxa o ataque da Object Pool.
        CriarAtaque();

        // O restante do cooldown continua contando.
        float tempoRestante = cooldown - atrasoParaPuxar;

        if (tempoRestante > 0f)
        {
            yield return new WaitForSeconds(tempoRestante);
        }

        // O cooldown terminou.
        podeAtacar = true;
    }

    private void CriarAtaque()
    {
        if (objectPool == null)
        {
            Debug.LogWarning("PlayerAttackAnchor: ObjectPool não foi configurado.");
            return;
        }

        if (ataquePrefab == null)
        {
            Debug.LogWarning("PlayerAttackAnchor: Ataque Prefab não foi configurado.");
            return;
        }

        // Pega o objeto da pool.
        GameObject ataque = objectPool.PegarObjeto(ataquePrefab);

        if (ataque == null)
            return;

        // Coloca o ataque na posição da âncora.
        ataque.transform.position = transform.position;

        // Calcula a direção do mouse.
        Vector3 mouseWorldPosition = cameraPrincipal.ScreenToWorldPoint(
            Input.mousePosition
        );

        mouseWorldPosition.z = transform.position.z;

        Vector2 direcao = mouseWorldPosition - transform.position;

        // Evita problemas caso mouse e âncora estejam exatamente no mesmo ponto.
        if (direcao.sqrMagnitude > 0.001f)
        {
            float angulo = Mathf.Atan2(
                direcao.y,
                direcao.x
            ) * Mathf.Rad2Deg;

            // Rotação do ataque para apontar para o mouse.
            ataque.transform.rotation = Quaternion.Euler(
                0f,
                0f,
                angulo+270
            );
        }

        // Ativa o ataque.
        ataque.SetActive(true);
    }
}
