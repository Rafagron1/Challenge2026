using System.Collections;
using UnityEngine;

public class EnemyAttackTrigger : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somAtaque;
    [SerializeField] private AudioClip somGolpe;
    [SerializeField] private AudioClip somMiss;
    [Header("Ataque")]
    [SerializeField] private float coolDownAtaque = 0.5f;
    [SerializeField] private int dano = 20;

    private bool jogadorDentro = false;
    private bool atacando = false;
    private GameObject jogador;


    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        jogadorDentro = false;
        jogador = null;
        animator.Rebind();
        animator.Update(0f);
        animator.Play("ZumbiAndando", 0, 0f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Jogador"))
            return;

        jogadorDentro = true;
        jogador = other.gameObject;
            AtaqueIniciado();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Jogador"))
            return;


        if (other.gameObject == jogador)
        {
            jogadorDentro = false;
            jogador = null;
        }

    }

   
    private void AtaqueIniciado()
    {
        if (atacando)
        {  
            return; 
        }
        atacando = true;
        animator.Play("ZumbiAtaque");
        audioSource.PlayOneShot(somAtaque);

    }
    public void CausarDano()
    {
        if (jogadorDentro && jogador != null)
        {
            PlayerHealth vida = FindFirstObjectByType<PlayerHealth>();

            if (vida != null)
            {
                vida.ReceberDano(dano);
                audioSource.PlayOneShot(somGolpe);
            }
            else
            {
                Debug.LogWarning(
                    "EnemyAttackTrigger: Não foi encontrado um PlayerHealth na cena."
                );
            }
        }
        else audioSource.PlayOneShot(somMiss);
    }
    public void FinalizaAtaque()
    {
        StartCoroutine(FinalizarAtaque());
    }

    private IEnumerator FinalizarAtaque()
    {
        animator.Play("ZumbiAndando");
        yield return new WaitForSeconds(coolDownAtaque);

        atacando = false;
        if (jogadorDentro && jogador !=null)
        { 
            AtaqueIniciado();
        }
        else
        {
            animator.Play("ZumbiAndando");
        }
    }

}