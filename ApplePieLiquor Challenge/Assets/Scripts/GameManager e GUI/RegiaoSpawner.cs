using UnityEngine;

public class RegiaoSpawner : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Jogador"))
            return;

        // Desativa todos os filhos.
        foreach (Transform filho in transform)
        {
            filho.gameObject.SetActive(false);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Jogador"))
            return;

        // Ativa todos os filhos novamente.
        foreach (Transform filho in transform)
        {
            filho.gameObject.SetActive(true);
        }
    }
}
