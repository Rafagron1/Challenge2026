using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int vida = 100;
    public static int Dano = 20;

    public void ReceberDano(int dano)
    {
        vida -= dano;

        Debug.Log("Jogador recebeu " + dano + " de dano.");
        Debug.Log("Vida atual: " + vida);

        if (vida <= 0)
        {
            vida = 0;
            Morrer();
        }
    }

    private void Morrer()
    {
        Debug.Log("Jogador morreu.");
    }
}