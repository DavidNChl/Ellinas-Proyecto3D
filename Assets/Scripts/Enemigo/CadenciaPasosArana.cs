using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class CadenciaPasosArana : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float metrosPorPaso = 0.85f;

    public event Action PasoRealizado;

    private NavMeshAgent agente;
    private float distanciaAcumulada;

    private void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
    }

    private void OnEnable()
    {
        distanciaAcumulada = 0f;
    }

    private void Update()
    {
        if (!agente.isActiveAndEnabled || !agente.isOnNavMesh ||
            agente.isStopped || agente.isOnOffMeshLink)
        {
            distanciaAcumulada = 0f;
            return;
        }

        Vector3 velocidad = agente.velocity;
        velocidad.y = 0f;

        if (velocidad.sqrMagnitude < 0.01f)
        {
            distanciaAcumulada = 0f;
            return;
        }

        distanciaAcumulada += velocidad.magnitude * Time.deltaTime;

        if (distanciaAcumulada < metrosPorPaso)
            return;

        distanciaAcumulada %= metrosPorPaso;
        PasoRealizado?.Invoke();
    }
}