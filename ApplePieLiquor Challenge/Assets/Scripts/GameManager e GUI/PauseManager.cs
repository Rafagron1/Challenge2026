using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("Interface")]
    [SerializeField] private GameObject painelPause;
    [SerializeField] private GameObject levelUpMenu;
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private AudioSource musica;
    [SerializeField] private AudioSource uiSound;
    [SerializeField] private AudioClip somMouse;

    private bool jogoPausado = false;

    private void Start()
    {
        // Garante que o jogo comece rodando.
        Time.timeScale = 1f;

        if (painelPause != null)
        {
            painelPause.SetActive(false);
        }
        if (levelUpMenu != null)
        {
            levelUpMenu.SetActive(false);
        }
        if (deathScreen != null)
        {
            deathScreen.SetActive(false);
        }
        if (musica != null)
        {
            musica.UnPause();
        }
    }
    private void Update()
    {
        if (PlayerHealth.morreu == true)
        {
            jogoPausado = true;
            Time.timeScale = 0f;

            if (musica != null)
            {
                musica.Pause();
            }
            if (deathScreen != null)
            {
               deathScreen.SetActive(true); 
            }
        }
    }
    public void AlternarPause()
    {
        if (jogoPausado)
        {
            VoltarAoJogo();
        }
        else
        {
            PausarJogo();
        }
    }
    public void AbrirLevelUp()
    {
        jogoPausado = true;

        Time.timeScale = 0f;

        if (musica != null)
        {
            musica.Pause();
        }
        if (levelUpMenu != null)
        {
            levelUpMenu.SetActive(true);
        }
        uiSound.PlayOneShot(somMouse);
    }
    public void PausarJogo()
    {
        jogoPausado = true;

        Time.timeScale = 0f;

        if (musica != null)
        {
            musica.Pause();
        }
        if (painelPause != null)
        {
            painelPause.SetActive(true);
        }
        uiSound.PlayOneShot(somMouse);
    }

    public void VoltarAoJogo()
    {
        jogoPausado = false;

        Time.timeScale = 1f;

        if (musica != null)
        {
            musica.UnPause();
        }
        if (painelPause != null)
        {
            painelPause.SetActive(false);
        }
        if (levelUpMenu != null)
        {
            levelUpMenu.SetActive(false);
        }
        uiSound.PlayOneShot(somMouse);
    }
    public void Reiniciar()
    {
        uiSound.PlayOneShot(somMouse);
        SceneManager.LoadScene("SampleScene");

        
    }
    public void SairDoJogo()
    {
        uiSound.PlayOneShot(somMouse);
        SceneManager.LoadScene("Menu");
    }
}
