using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Jugador : MonoBehaviour
{
    [Header("Movimiento")]
    private float movimientoX;
    public float velocidad = 3f;
    private Rigidbody2D rb2d;

    [Header("Salto")]
    public float fuerzaSalto = 5f;

    [Header("Comprueba Suelo")]
    private bool estaEnSuelo;
    public LayerMask layerSuelo;
    public Transform compruebaSuelo;
    private float radioEsferaTocaSuelo = 0.1f;

    [Header("Sonido")]
    public AudioSource audioSource;
    public AudioClip clipZanahoria;

    private Vector3 posicionInicio;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        posicionInicio = transform.position;
    }

    void Update()
    {
        rb2d.linearVelocity = new Vector2(movimientoX * velocidad, rb2d.linearVelocity.y);
    }

    void FixedUpdate()
    {
        estaEnSuelo = Physics2D.OverlapCircle(
            compruebaSuelo.position,
            radioEsferaTocaSuelo, layerSuelo);
    }

    private void OnMove(InputValue inputMovimiento)
    {
        movimientoX = inputMovimiento.Get<Vector2>().x;

        if (movimientoX != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(movimientoX), 1, 1);
        }
    }

    private void OnJump(InputValue inputSalto)
    {
        if (estaEnSuelo)
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, fuerzaSalto);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zanahoria"))
        {
            GameManager gm = Object.FindFirstObjectByType<GameManager>();
            if (gm != null) gm.SumarZanahoria();

            Destroy(collision.gameObject);
            return;
        }
        if (collision.CompareTag("Estrella"))
        {
            GameManager gm = Object.FindFirstObjectByType<GameManager>();
            if (gm != null) gm.SumarVida();

            Destroy(collision.gameObject);
            return;
        }


        if (collision.CompareTag("Enemigo") || collision.CompareTag("SueloMuerte"))
        {
            GameManager gm = Object.FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.RestarVida();

                if (gm.GetVidas() > 0)
                {
                    rb2d.linearVelocity = Vector2.zero;
                    transform.position = posicionInicio;
                }
            }
        }

        if (collision.CompareTag("Meta"))
        {
            SceneManager.LoadScene(2);
        }
    }
}