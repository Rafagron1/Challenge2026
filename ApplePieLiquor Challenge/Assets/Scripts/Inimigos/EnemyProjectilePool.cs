using System.Collections.Generic;
using UnityEngine;

public class EnemyProjectilePool : MonoBehaviour
{
    [Header("Pool")]
    [SerializeField] private GameObject prefabProjetil;
    [SerializeField] private int tamanhoInicial = 10;

    [Header("Áudio dos Projéteis")]
    [SerializeField] private AudioSource audioSource;

    private Queue<GameObject> pool =
        new Queue<GameObject>();

    private void Awake()
    {
        for (int i = 0; i < tamanhoInicial; i++)
        {
            CriarObjeto();
        }
    }

    private GameObject CriarObjeto()
    {
        GameObject objeto =
            Instantiate(
                prefabProjetil,
                transform
            );

        EnemyProjectile projetil =
            objeto.GetComponent<EnemyProjectile>();

        if (projetil != null)
        {
            projetil.ConfigurarPool(this);
            projetil.ConfigurarAudioSource(
                audioSource
            );
        }

        objeto.SetActive(false);

        pool.Enqueue(objeto);

        return objeto;
    }

    public GameObject PegarProjetil()
    {
        if (pool.Count == 0)
        {
            CriarObjeto();
        }

        GameObject projetil =
            pool.Dequeue();

        if (projetil == null)
        {
            return PegarProjetil();
        }

        return projetil;
    }

    public void RetornarParaPool(
        GameObject objeto
    )
    {
        if (objeto == null)
            return;

        objeto.SetActive(false);

        pool.Enqueue(objeto);
    }
}
