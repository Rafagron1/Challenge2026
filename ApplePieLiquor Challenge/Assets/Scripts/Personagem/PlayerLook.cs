using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Posição do mouse no mundo
        Vector3 mousePosicao = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // Direção do objeto até o mouse
        Vector2 direcao = mousePosicao - transform.position;

        // Calcula o ângulo
        float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;

        // Rotaciona o objeto no eixo Z
        transform.rotation = Quaternion.Euler(0f, 0f, angulo+270);
    }
}
