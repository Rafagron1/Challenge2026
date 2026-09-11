using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somDor;
    [SerializeField] private int vida = 100;
    [SerializeField] private Text textoUI;
    public static int danoJogador = 20;
    public static bool morreu= false;
    private void Awake()
    {
        vida = 100;
        morreu = false;
    }
    private void Update()
    {
        textoUI.text = "Vida: " + vida;
    }

    public void ReceberDano(int dano)
    {
        vida -= dano;
        audioSource.PlayOneShot(somDor);
        if (vida <= 0)
        {
            vida = 0;
            Morrer();
        }
    }

    private void Morrer()
    {
        morreu =  true;
    }
}