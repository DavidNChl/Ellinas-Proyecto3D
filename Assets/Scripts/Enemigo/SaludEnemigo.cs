using System;
using UnityEngine;

public class SaludEnemigo : MonoBehaviour
{
    [Header("Salud del Enemigo")]
    public float saludMaxima = 50f;

    public event Action Murio;

    private float saludActual;
    private bool muerto;

    public float PorcentajeSalud =>
        saludMaxima > 0f ? saludActual / saludMaxima : 0f;

    private void Start()
    {
        saludActual = saludMaxima;
    }

    public void RecibirDano(float cantidad)
    {
        if (muerto)
            return;

        saludActual -= cantidad;
        Debug.Log(gameObject.name + " recibió daño. Salud restante: " + saludActual);

        if (saludActual <= 0f)
            Morir();
    }

    private void Morir()
    {
        muerto = true;

        if (ManejadorHorda.Instancia != null)
            ManejadorHorda.Instancia.RegistrarMuerteEnemigo();

        Murio?.Invoke();
        Destroy(gameObject);
    }
}