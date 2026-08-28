using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DropDown : MonoBehaviour
{
    [Header("Dropdown Legacy")]
    [SerializeField] private Dropdown dropdown;

    [Header("GameObjects dos níveis")]
    [SerializeField] private GameObject nivel1;
    [SerializeField] private GameObject nivel2;
    [SerializeField] private GameObject nivel3;

    private void Start()
    {
        // Limpa as opções existentes.
        dropdown.ClearOptions();

        // Adiciona as 3 opções.
        dropdown.AddOptions(new List<string>
        {
            "Nível 1",
            "Nível 2",
            "Nível 3"
        });

        // Começa selecionado no Nível 1.
        dropdown.value = 0;
        dropdown.RefreshShownValue();

        // Atualiza os objetos.
        AtualizarNivel(0);

        // Detecta quando o jogador muda a opção.
        dropdown.onValueChanged.AddListener(AtualizarNivel);
    }

    private void AtualizarNivel(int valor)
    {
        // Primeiro desativa todos.
        nivel1.SetActive(false);
        nivel2.SetActive(false);
        nivel3.SetActive(false);

        switch (valor)
        {
            case 0:
                // Nível 1
                nivel1.SetActive(true);
                break;

            case 1:
                // Nível 2
                nivel1.SetActive(true);
                nivel2.SetActive(true);
                break;

            case 2:
                // Nível 3
                nivel1.SetActive(true);
                nivel2.SetActive(true);
                nivel3.SetActive(true);
                break;
        }
    }

    private void OnDestroy()
    {
        if (dropdown != null)
        {
            dropdown.onValueChanged.RemoveListener(AtualizarNivel);
        }
    }
}
