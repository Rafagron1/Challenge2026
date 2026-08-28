using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [Header("Interface")]
    [SerializeField] private GameObject painelPause;
    [SerializeField] private GameObject levelUpMenu;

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
        if (levelUpMenu != null)
        {
            levelUpMenu.SetActive(true);
        }
    }
    public void PausarJogo()
    {
        jogoPausado = true;

        Time.timeScale = 0f;

        if (painelPause != null)
        {
            painelPause.SetActive(true);
        }
    }

    public void VoltarAoJogo()
    {
        jogoPausado = false;

        Time.timeScale = 1f;

        if (painelPause != null)
        {
            painelPause.SetActive(false);
        }
        if (levelUpMenu != null)
        {
            levelUpMenu.SetActive(false);
        }
    }

    public void SairDoJogo()
    {
        Debug.Log("Saindo do jogo...");

        // Em uma build:
        Application.Quit();
    }
}
