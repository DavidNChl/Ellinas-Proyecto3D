using System;
using UnityEngine;

public class SaludJugador : MonoBehaviour
{
    [Header("Salud")]
    public float saludMaxima = 100f;

    public event Action Murio;

    private float saludActual;
    private bool muerto;

    private void Start()
    {
        saludActual = saludMaxima;
    }

    public void RecibirDano(float cantidad)
    {
        if (muerto)
            return;

        saludActual -= cantidad;
        Debug.Log("Salud del jugador: " + saludActual);

        if (saludActual <= 0f)
            Morir();
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Enemigo"))
            RecibirDano(20f * Time.deltaTime);
    }

    private void Morir()
    {
        muerto = true;
        Debug.Log("¡El jugador ha muerto!", this);
        Murio?.Invoke();
    }
}