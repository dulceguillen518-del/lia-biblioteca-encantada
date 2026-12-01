using UnityEngine;

public abstract class Enemigo : MonoBehaviour
{
    [SerializeField] protected float velocidad = 2f;
    protected Rigidbody2D rb;
    protected Vector2 origen;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        origen = rb.position;
    }

    protected abstract Vector2 Destino();

    protected virtual void FixedUpdate() =>
        rb.MovePosition(Vector2.MoveTowards(rb.position, Destino(), velocidad * Time.fixedDeltaTime));
}
