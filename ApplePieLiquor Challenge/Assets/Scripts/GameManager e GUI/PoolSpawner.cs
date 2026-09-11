using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolSpawner : MonoBehaviour
{
    [Header("Pool")]
    [SerializeField] private GameObject prefab;
    [SerializeField] public int tamanhoInicial = 10;
    private Queue<GameObject> pool = new Queue<GameObject>();
    [Header("Posição de Spawn")]
    [SerializeField] private Transform pontoDeSpawn;
    private float tempoDecorrido = 0f;
    private void Start()
    {
        for (int i = 0; i < tamanhoInicial; i++)
        {
            CriarObjeto();
        }
    }

    private void Update()
    {
        tempoDecorrido += Time.deltaTime;
        if (tempoDecorrido > 3)
        {
            SpawnarObjeto();
            tempoDecorrido = 0;
        }
    }


    private void SpawnarObjeto()
    {
        if (pool.Count == 0)
        {
            print("Pool Acabou!");
            return;
        }

        GameObject objeto = pool.Dequeue();

        // Define a posição de nascimento.
            objeto.transform.position = pontoDeSpawn.position;
            objeto.transform.rotation = pontoDeSpawn.rotation;
            objeto.SetActive(true);
    }
    private GameObject CriarObjeto()
    {
        GameObject objeto = Instantiate(prefab);

        objeto.SetActive(false);

        // Passa a referência desta Pool para o objeto
        Zumbi pooledObject = objeto.GetComponent<Zumbi>();

        if (pooledObject != null)
        {
            pooledObject.SetPool(this);
        }

        pool.Enqueue(objeto);

        return objeto;
    }
    public void RetornarParaPool(GameObject objeto)
    {
        objeto.SetActive(false);
        pool.Enqueue(objeto);
    }
}