using System.Collections;
using UnityEngine;

public class TriggerHorda : MonoBehaviour
{
    [Header("Configuración de la Horda")]
    [SerializeField] private GameObject prefabAranaMenor;
    [SerializeField] private Transform[] puntosAparicion;
    [SerializeField] private int cantidadTotalHorda = 10;
    [SerializeField] private float intervaloEntreSpawns = 0.35f;
    [SerializeField] private bool activarSoloUnaVez = true;

    [Header("Variante Acosadora (Persecución sin descanso)")]
    [SerializeField] private bool esHordaAcosadora = true;
    [SerializeField] private float velocidadMinimaBichos = 5.0f;
    [SerializeField] private float velocidadMaximaBichos = 7.5f;
    [Tooltip("0.3 = corre casi directo al jugador; 1.5 = muy errático.")]
    [SerializeField] private float zigzagBichos = 0.35f;

    [Header("Control de Población (Desactivar al activarse)")]
    [Tooltip("Generadores de cueva que se apagarán al cruzar este punto.")]
    [SerializeField] private GeneradorCueva[] generadoresADesactivar;
    [SerializeField] private bool limpiarEnemigosDeEsosGeneradores = true;
    [Tooltip("Otros triggers de horda que quedarán anulados al activar este.")]
    [SerializeField] private TriggerHorda[] otrosTriggersADesactivar;

    [Header("Detección Automática por Proximidad")]
    [SerializeField] private Transform jugador;
    [SerializeField] private float radioActivacion = 6f;

    private bool activado = false;
    private float siguienteRevision;

    private void Start()
    {
        if (jugador == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) jugador = p.transform;
        }
    }

    private void Update()
    {
        if (activado && activarSoloUnaVez) return;
        if (jugador == null || Time.time < siguienteRevision) return;

        siguienteRevision = Time.time + 0.15f;

        if ((jugador.position - transform.position).sqrMagnitude <= radioActivacion * radioActivacion)
        {
            ActivarHorda();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (activado && activarSoloUnaVez) return;
        if (!other.CompareTag("Player") && !other.transform.root.CompareTag("Player")) return;

        ActivarHorda();
    }

    [ContextMenu("Probar Horda Ahora")]
    public void ActivarHorda()
    {
        if (activado && activarSoloUnaVez) return;
        activado = true;

        DesactivarZonasAnteriores();
        StartCoroutine(GenerarOleada());
    }

    public void AnularTrigger()
    {
        activado = true;
        enabled = false;
    }

    private void DesactivarZonasAnteriores()
    {
        if (generadoresADesactivar != null)
        {
            foreach (GeneradorCueva gen in generadoresADesactivar)
            {
                if (gen == null) continue;

                if (limpiarEnemigosDeEsosGeneradores)
                {
                    foreach (Transform hijo in gen.transform)
                    {
                        Destroy(hijo.gameObject);
                    }
                }

                gen.enabled = false;
                gen.gameObject.SetActive(false);
            }
        }

        if (otrosTriggersADesactivar != null)
        {
            foreach (TriggerHorda otroTrigger in otrosTriggersADesactivar)
            {
                if (otroTrigger != null && otroTrigger != this)
                {
                    otroTrigger.AnularTrigger();
                }
            }
        }
    }

    private IEnumerator GenerarOleada()
    {
        if (prefabAranaMenor == null || puntosAparicion == null || puntosAparicion.Length == 0)
        {
            Debug.LogWarning("Falta asignar el Prefab o los Puntos de Aparición en TriggerHorda.", this);
            yield break;
        }

        for (int i = 0; i < cantidadTotalHorda; i++)
        {
            Transform punto = puntosAparicion[i % puntosAparicion.Length];
            GameObject arana = Instantiate(prefabAranaMenor, punto.position, punto.rotation);

            AranaMenorIA ia = arana.GetComponent<AranaMenorIA>();
            if (ia != null)
            {
                if (esHordaAcosadora)
                    ia.ConfigurarVarianteAcosadora(velocidadMinimaBichos, velocidadMaximaBichos, zigzagBichos);
                else
                    ia.ForzarPersecucion(60f);
            }

            yield return new WaitForSeconds(intervaloEntreSpawns);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = activado ? new Color(0.5f, 0.5f, 0.5f, 0.25f) : new Color(1f, 0.2f, 0.1f, 0.3f);
        Gizmos.DrawSphere(transform.position, radioActivacion);
        Gizmos.DrawWireSphere(transform.position, radioActivacion);
    }
}