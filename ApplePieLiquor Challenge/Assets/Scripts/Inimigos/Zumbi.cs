using System.Collections.Generic;
using UnityEngine;

public class Zumbi : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int vidaMaxima = 60;

    private int vida;

    private ObjectPool objectPool;
    private GameObject prefabOriginal;

    // Guarda os ataques que já causaram dano neste inimigo.
    private HashSet<GameObject> ataquesQueJaCausaramDano =
        new HashSet<GameObject>();

    private void OnEnable()
    {
        vida = vidaMaxima;

        // Limpa os ataques antigos quando o zumbi volta da Pool.
        ataquesQueJaCausaramDano.Clear();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("AtaqueJogador"))
            return;

        // Impede que o mesmo ataque cause dano duas vezes.
        if (ataquesQueJaCausaramDano.Contains(other.gameObject))
            return;

        ataquesQueJaCausaramDano.Add(other.gameObject);

        // Pega o dano do jogador.
        int danoRecebido = PlayerHealth.danoJogador;

        // Subtrai o dano.
        vida -= danoRecebido;

        Debug.Log(
            gameObject.name +
            " recebeu " +
            danoRecebido +
            " de dano. Vida atual: " +
            vida
        );

        if (vida <= 0)
        {
            vida = 0;

            DevolverParaPool();
        }
    }

    public void ConfigurarPool(ObjectPool pool, GameObject prefab)
    {
        objectPool = pool;
        prefabOriginal = prefab;
    }

    private void DevolverParaPool()
    {
        if (objectPool == null || prefabOriginal == null)
        {
            Debug.LogWarning(
                gameObject.name +
                ": Pool ou prefab não configurado."
            );

            gameObject.SetActive(false);
            return;
        }

        objectPool.DevolverObjeto(
            prefabOriginal,
            gameObject
        );
    }
}
