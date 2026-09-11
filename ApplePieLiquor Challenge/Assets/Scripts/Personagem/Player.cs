using UnityEngine;
using UnityEngine.Audio;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float velocidade = 5f;

    private Rigidbody2D rb;
    private Vector2 movimento;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somAndar;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movimento.x = Input.GetAxisRaw("Horizontal");
        movimento.y = Input.GetAxisRaw("Vertical");

        movimento = movimento.normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movimento * velocidade * Time.fixedDeltaTime);

    }
}
