using UnityEngine;
using System.Collections;

public class PoolSpawner : MonoBehaviour
{
    [Header("Object Pool")]
    [SerializeField] private ObjectPool objectPool;

    [Header("Prefab que será puxado")]
    [SerializeField] private GameObject prefab;

    [Header("Posição de Spawn")]
    [SerializeField] private Transform pontoDeSpawn;

    [Header("Intervalos")]
    [SerializeField] private float intervaloInicial = 2f;
    [SerializeField] private float intervaloApos30Segundos = 1f;
    [SerializeField] private float intervaloApos60Segundos = 0.5f;

    private float tempoDecorrido = 0f;

    private void Start()
    {
        //StartCoroutine(SpawnarObjetos());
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

   /*private IEnumerator SpawnarObjetos()
    {
        while (true)
        {
            // Escolhe o intervalo baseado no tempo de jogo.
            float intervaloAtual;

            if (tempoDecorrido < 30f)
            {
                intervaloAtual = intervaloInicial;
            }
            else if (tempoDecorrido < 60f)
            {
                intervaloAtual = intervaloApos30Segundos;
            }
            else
            {
                intervaloAtual = intervaloApos60Segundos;
            }

            // Espera o intervalo.
            yield return new WaitForSeconds(intervaloAtual);

            // Puxa o objeto da Pool.
            SpawnarObjeto();
        }
    }*/

    private void SpawnarObjeto()
    {
        if (objectPool == null)
        {
            Debug.LogWarning("PoolSpawner: ObjectPool não configurado.");
            return;
        }

        if (prefab == null)
        {
            Debug.LogWarning("PoolSpawner: Prefab não configurado.");
            return;
        }

        GameObject objeto = objectPool.PegarObjeto(prefab);

        if (objeto == null)
            return;

        // Define a posição de nascimento.
        if (pontoDeSpawn != null)
        {
            objeto.transform.position = pontoDeSpawn.position;
            objeto.transform.rotation = pontoDeSpawn.rotation;
        }
        else
        {
            objeto.transform.position = transform.position;
            objeto.transform.rotation = transform.rotation;
        }
    }
}