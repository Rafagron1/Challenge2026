using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Menu : MonoBehaviour
{
    [SerializeField] private AudioSource audioSorce;
    [SerializeField] private AudioClip mouseClick;
    public void Iniciar()
    {
        audioSorce.PlayOneShot(mouseClick);
        SceneManager.LoadScene("SampleScene");
    }
    public void Sair()
    {
        audioSorce.PlayOneShot(mouseClick);
        Application.Quit();
    }
}
