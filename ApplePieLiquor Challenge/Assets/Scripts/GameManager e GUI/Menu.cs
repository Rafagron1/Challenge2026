using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
public void Iniciar()
    {
        SceneManager.LoadScene("SampleScene");
    }
    public void Sair()
    {
        Application.Quit();
    }
}
