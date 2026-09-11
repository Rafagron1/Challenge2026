using System.Collections;
using UnityEngine;
public class MusicaInicio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somInicio;
    [SerializeField] private AudioClip somLoop;

    private void Start()
    {
        StartCoroutine(TocarMusicas());
    }

    private IEnumerator TocarMusicas()
    {
        // Toca o som inicial
        audioSource.PlayOneShot(somInicio);

        // Espera o som inicial terminar
        yield return new WaitForSeconds(23f);

        // Define a música que ficará em loop
        audioSource.clip = somLoop;
        audioSource.loop = true;

        // Começa o loop
        audioSource.Play();
    }
}
