
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Lia : MonoBehaviour
{
    [Header("Configuración de Lía")]
    [SerializeField] private int sustos = 3;
    [SerializeField] private bool permitirModoPrueba = false;
    [SerializeField] private float velocidad = 5f;

    [Header("Interfaz")]
    [SerializeField] private TMP_Text textoSustos;

    private Rigidbody2D rb;
    private Vector2 origen;
    private Vector2 movimiento;
    private AudioSource audioSource;

    [SerializeField] private AudioClip sonidoSusto;
    [SerializeField] private AudioClip sonidoLibro;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private bool haHuido = false;

    // Recordar la última dirección para mantener la orientación al detenerse.
    private float ultimaDireccionX = 0f;
    private float ultimaDireccionY = -1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb == null)
            Debug.LogError("Lía necesita un Rigidbody2D.");

        origen = rb != null ? rb.position : Vector2.zero;

        ActualizarSustos();
    }

    private void Update()
    {
        movimiento = Vector2.zero;

        if (haHuido)
        {
            ActualizarAnimacion();
            return;
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
                movimiento.y = 1;

            if (Keyboard.current.sKey.isPressed)
                movimiento.y = -1;

            if (Keyboard.current.aKey.isPressed)
                movimiento.x = -1;

            if (Keyboard.current.dKey.isPressed)
                movimiento.x = 1;

            if (Keyboard.current.f1Key.wasPressedThisFrame)
            {
                permitirModoPrueba = !permitirModoPrueba;
                Debug.Log("Modo prueba: " + permitirModoPrueba);
            }
        }

        ActualizarAnimacion();
    }

    private void ActualizarAnimacion()
    {
        bool caminando = movimiento != Vector2.zero;

        if (caminando)
        {
            // Guardar la dirección predominante.
            if (Mathf.Abs(movimiento.x) > Mathf.Abs(movimiento.y))
            {
                ultimaDireccionX = movimiento.x;
                ultimaDireccionY = 0f;
            }
            else
            {
                ultimaDireccionX = 0f;
                ultimaDireccionY = movimiento.y;
            }
        }

        if (animator != null)
        {
            animator.SetBool("Caminando", caminando);
            animator.SetFloat("DireccionX", ultimaDireccionX);
            animator.SetFloat("DireccionY", ultimaDireccionY);
        }

        // A mira a la izquierda y D mira a la derecha.
        if (spriteRenderer != null && ultimaDireccionX != 0f)
        {
            spriteRenderer.flipX = ultimaDireccionX > 0f;
        }
    }

    private void FixedUpdate()
    {
        if (rb == null)
            return;

        if (haHuido)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movimiento.normalized * velocidad;
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Fantasma"))
        {
            if (!permitirModoPrueba && !haHuido)
            {
                if (audioSource != null && sonidoSusto != null)
                {
                    audioSource.PlayOneShot(sonidoSusto);
                }

                sustos--;

                ActualizarSustos();

                Debug.Log("Sustos restantes: " + sustos);

                RegresarPuerta();

                if (sustos <= 0)
                {
                    haHuido = true;
                    movimiento = Vector2.zero;

                    ActualizarAnimacion();

                    Debug.Log("Lía ha huido de la biblioteca.");

                    if (textoSustos != null)
                        textoSustos.text = "¡Lía ha huido!";
                }
            }
        }

        if (otro.CompareTag("Libro"))
        {
            Debug.Log("¡Lía encontró el Libro de las Estrellas!");

            if (audioSource != null && sonidoLibro != null)
            {
                audioSource.PlayOneShot(sonidoLibro);
            }

            otro.gameObject.SetActive(false);
        }
    }

    private void RegresarPuerta()
    {
        if (rb == null)
            return;

        rb.linearVelocity = Vector2.zero;
        rb.position = origen;
    }

    private void ActualizarSustos()
    {
        if (textoSustos != null)
        {
            textoSustos.text = "Sustos: " + sustos;
        }
    }
}
