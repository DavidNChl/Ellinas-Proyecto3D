using System;
using UnityEngine;

[RequireComponent(typeof(ControladorJugador))]
public sealed class CadenciaPasosJugador : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float metrosPorPaso = 0.9f;

    public event Action PasoRealizado;

    private ControladorJugador controlador;
    private Vector3 posicionAnterior;
    private float distanciaAcumulada;
    private bool estabaEnSuelo;

    private void Awake()
    {
        controlador = GetComponent<ControladorJugador>();
    }

    private void OnEnable()
    {
        posicionAnterior = transform.position;
        distanciaAcumulada = 0f;
        estabaEnSuelo = false;
    }

    private void LateUpdate()
    {
        Vector3 desplazamiento = transform.position - posicionAnterior;
        posicionAnterior = transform.position;
        desplazamiento.y = 0f;

        bool enSuelo = controlador.EstaEnSuelo;
        bool puedeContarPaso = enSuelo && estabaEnSuelo &&
            controlador.IntensidadMovimiento > 0.01f;

        estabaEnSuelo = enSuelo;

        if (!puedeContarPaso)
        {
            distanciaAcumulada = 0f;
            return;
        }

        distanciaAcumulada += desplazamiento.magnitude;

        if (distanciaAcumulada < metrosPorPaso)
            return;

        distanciaAcumulada %= metrosPorPaso;
        PasoRealizado?.Invoke();
    }
}