using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AtaqueVamp : MonoBehaviour
{
    [Header("Pool")]
    [SerializeField] private GameObject prefab;
    [SerializeField] private int tamanhoInicial = 10;

    [Header("Ataque")]
    [SerializeField] private float cooldown = 1.5f;

    [Tooltip("Tempo entre detectar o clique e puxar o ataque da pool.")]
    [SerializeField] private float atrasoParaPuxar = 0f;

    [Header("Áudio")]
    [SerializeField] private AudioSource audioSourceExterno;

    private Queue<GameObject> pool = new Queue<GameObject>();
    private bool podeAtacar = true;

    private Camera cameraPrincipal;

    private void Awake()
    {
        cameraPrincipal = Camera.main;
    }

    private void Start()
    {
        for (int i = 0; i < tamanhoInicial; i++)
        {
            CriarObjeto();
        }
    }

    private void OnEnable()
    {
        podeAtacar = true;
    }

    private void Update()
    {
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (Input.GetMouseButton(0) && podeAtacar)
        {
            IniciarAtaque();
        }
    }

    private void IniciarAtaque()
    {
        podeAtacar = false;

        StartCoroutine(PrepararAtaque());
    }

    private IEnumerator PrepararAtaque()
    {
        if (atrasoParaPuxar > 0f)
        {
            yield return new WaitForSeconds(atrasoParaPuxar);
        }

        CriarAtaque();

        float tempoRestante = cooldown - atrasoParaPuxar;

        if (tempoRestante > 0f)
        {
            yield return new WaitForSeconds(tempoRestante);
        }

        podeAtacar = true;
    }

    private void CriarAtaque()
    {
        if (pool.Count == 0)
        {
            CriarObjeto();
        }

        GameObject ataque = pool.Dequeue();

        if (ataque == null)
            return;

        ataque.transform.position = transform.position;

        Vector3 mouseWorldPosition =
            cameraPrincipal.ScreenToWorldPoint(Input.mousePosition);

        mouseWorldPosition.z = transform.position.z;

        Vector2 direcao =
            mouseWorldPosition - transform.position;

        if (direcao.sqrMagnitude > 0.001f)
        {
            float angulo = Mathf.Atan2(
                direcao.y,
                direcao.x
            ) * Mathf.Rad2Deg;

            ataque.transform.rotation =
                Quaternion.Euler(0f, 0f, angulo + 270f);
        }

        ataque.SetActive(true);
    }

    private GameObject CriarObjeto()
    {
        GameObject objeto = Instantiate(prefab);

        AtaqueProjetil projetil =
            objeto.GetComponent<AtaqueProjetil>();

        if (projetil != null)
        {
            // Passa o AudioSource externo
            projetil.ConfigurarAudioSource(audioSourceExterno);

            // Passa a referência da Pool
            projetil.SetPool(this);
        }

        objeto.SetActive(false);

        pool.Enqueue(objeto);

        return objeto;
    }

    public void RetornarParaPool(GameObject objeto)
    {
        objeto.SetActive(false);

        pool.Enqueue(objeto);
    }
}
