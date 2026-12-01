using UnityEngine;

public class FantasmaPatrulla : Enemigo
{
    [SerializeField] private Transform puntoA, puntoB;
    private Transform actual;

    protected override void Awake()
    {
        base.Awake();
        actual = puntoA;
    }

    protected override Vector2 Destino()
    {
        if (Vector2.Distance(rb.position, actual.position) < 0.05f)
            actual = actual == puntoA ? puntoB : puntoA;

        return actual.position;
    }
}
