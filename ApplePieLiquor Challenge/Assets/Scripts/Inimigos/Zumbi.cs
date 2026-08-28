using UnityEngine;

public class Zumbi : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int vida = 60;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica se o objeto que entrou é o objeto B.
        if (!other.CompareTag("AtaqueJogador"))
            return;

        // Pega o dano do script Globais.
        int danoRecebido = PlayerHealth.Dano;

        // Subtrai o dano da vida.
        vida -= danoRecebido;

        Debug.Log(
            gameObject.name +
            " recebeu " +
            danoRecebido +
            " de dano. Vida atual: " +
            vida
        );

        // Verifica se morreu.
        if (vida <= 0)
        {
            vida = 0;
            Morrer();
        }
    }

    private void Morrer()
    {
        Debug.Log(gameObject.name + " morreu!");

        gameObject.SetActive(false);
    }
}
