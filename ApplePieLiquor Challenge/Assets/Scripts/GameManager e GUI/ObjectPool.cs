using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [System.Serializable]
    public class PoolItem
    {
        public GameObject prefab;
        public int quantidade = 10;
    }

    [Header("Objetos da Pool")]
    [SerializeField] private PoolItem[] objetos;

    private Dictionary<GameObject, Queue<GameObject>> pools =
        new Dictionary<GameObject, Queue<GameObject>>();

    private void Awake()
    {
        CriarPools();
    }

    private void CriarPools()
    {
        foreach (PoolItem item in objetos)
        {
            if (item.prefab == null)
                continue;

            Queue<GameObject> novaPool = new Queue<GameObject>();

            for (int i = 0; i < item.quantidade; i++)
            {
                GameObject objeto = Instantiate(item.prefab);

                objeto.SetActive(false);

                objeto.transform.SetParent(transform);

                // Configura objetos que usam a Pool.
                Zumbi zumbi = objeto.GetComponent<Zumbi>();

                if (zumbi != null)
                {
                    zumbi.ConfigurarPool(this, item.prefab);
                }

                AtaqueProjetil ataque = objeto.GetComponent<AtaqueProjetil>();

                if (ataque != null)
                {
                    ataque.ConfigurarPool(this, item.prefab);
                }

                novaPool.Enqueue(objeto);
            }

            pools.Add(item.prefab, novaPool);
        }
    }

    public GameObject PegarObjeto(GameObject prefab)
    {
        if (!pools.ContainsKey(prefab))
        {
            Debug.LogWarning("Esse prefab não existe na Object Pool.");
            return null;
        }

        Queue<GameObject> pool = pools[prefab];

        if (pool.Count == 0)
        {
            Debug.LogWarning("A pool de " + prefab.name + " está vazia.");
            return null;
        }

        GameObject objeto = pool.Dequeue();

        objeto.SetActive(true);

        return objeto;
    }

    public void DevolverObjeto(GameObject prefab, GameObject objeto)
    {
        if (!pools.ContainsKey(prefab))
        {
            Debug.LogWarning("Esse prefab não existe na Object Pool.");
            return;
        }

        objeto.SetActive(false);

        objeto.transform.SetParent(transform);

        pools[prefab].Enqueue(objeto);
    }
}
