using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [Header("Objeto seguido")]
    public Transform alvo;

    [Header("Dead Zone")]
    public float deadzone = 0.5f;

    [Header("Centralização")]
    public float tempoParaCentralizar = 3f;
    public float velocidadeCentralizacao = 2f;

    private float tempoParado;
    private Vector3 ultimaPosicaoAlvo;

    void Start()
    {
        if (alvo != null)
        {
            ultimaPosicaoAlvo = alvo.position;
        }
    }

    void LateUpdate()
    {
        if (alvo == null)
            return;

        DetectarMovimento();

        Vector3 posicaoCamera = transform.position;
        Vector3 posicaoAlvo = alvo.position;

        // Mantém a altura/distância Z da câmera
        posicaoAlvo.z = posicaoCamera.z;

        // ==================================================
        // OBJETO PARADO POR 3 SEGUNDOS
        // ==================================================

        if (tempoParado >= tempoParaCentralizar)
        {
            Vector3 novaPosicao = Vector3.MoveTowards(
                transform.position,
                posicaoAlvo,
                velocidadeCentralizacao * Time.deltaTime
            );

            transform.position = novaPosicao;

            return;
        }

        // ==================================================
        // DEAD ZONE DE 0.5
        // ==================================================

        Vector3 diferenca = posicaoAlvo - posicaoCamera;

        // Movimento no eixo X
        if (Mathf.Abs(diferenca.x) > deadzone)
        {
            transform.position += new Vector3(
                diferenca.x - Mathf.Sign(diferenca.x) * deadzone,
                0f,
                0f
            );
        }

        // Movimento no eixo Y
        if (Mathf.Abs(diferenca.y) > deadzone)
        {
            transform.position += new Vector3(
                0f,
                diferenca.y - Mathf.Sign(diferenca.y) * deadzone,
                0f
            );
        }
    }

    void DetectarMovimento()
    {
        Vector3 posicaoAtual = alvo.position;

        if (Vector3.Distance(posicaoAtual, ultimaPosicaoAlvo) < 0.001f)
        {
            tempoParado += Time.deltaTime;
        }
        else
        {
            tempoParado = 0f;
        }

        ultimaPosicaoAlvo = posicaoAtual;
    }
}
