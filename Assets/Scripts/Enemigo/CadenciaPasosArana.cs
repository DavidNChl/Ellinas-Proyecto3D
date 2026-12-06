using System;
using UnityEngine;

public sealed class CadenciaPasosArana : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float metrosPorPaso = 0.85f;
    public event Action PasoRealizado;

    private IMovimientoArana movimiento;
    private float distanciaAcumulada;

    private void Awake() => movimiento = GetComponent<IMovimientoArana>();
    private void OnEnable() => distanciaAcumulada = 0f;

    private void Update()
    {
        if (movimiento == null || !movimiento.EstaEnSuelo || movimiento.EstaDetenida)
        {
            distanciaAcumulada = 0f;
            return;
        }

        Vector3 velocidad = movimiento.Velocidad;
        velocidad.y = 0f;

        if (velocidad.sqrMagnitude < 0.01f)
        {
            distanciaAcumulada = 0f;
            return;
        }

        distanciaAcumulada += velocidad.magnitude * Time.deltaTime;
        if (distanciaAcumulada < metrosPorPaso) return;

        distanciaAcumulada %= metrosPorPaso;
        PasoRealizado?.Invoke();
    }
}