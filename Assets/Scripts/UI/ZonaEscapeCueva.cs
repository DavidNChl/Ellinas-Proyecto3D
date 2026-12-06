using UnityEngine;
using UnityEngine.Events;

public class ZonaEscapeCueva : MonoBehaviour
{
    [Header("Configuración de Escape")]
    [SerializeField] private Transform jugador;
    [SerializeField] private float radioSalida = 4.5f;
    [SerializeField] private bool eliminarPerseguidoresAlSalir = true;

    [Header("Eventos al Escapar")]
    public UnityEvent alCompletarEscape;

    private bool escapado = false;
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
        if (escapado || jugador == null || Time.time < siguienteRevision) return;
        siguienteRevision = Time.time + 0.15f;

        if ((jugador.position - transform.position).sqrMagnitude <= radioSalida * radioSalida)
        {
            CompletarEscape();
        }
    }

    public void CompletarEscape()
    {
        if (escapado) return;
        escapado = true;

        if (eliminarPerseguidoresAlSalir)
        {
            AranaMenorIA[] aranasActivas = FindObjectsByType<AranaMenorIA>(FindObjectsSortMode.None);
            foreach (AranaMenorIA arana in aranasActivas)
            {
                Destroy(arana.gameObject);
            }
        }

        alCompletarEscape?.Invoke();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.1f, 0.9f, 0.3f, 0.35f);
        Gizmos.DrawSphere(transform.position, radioSalida);
        Gizmos.DrawWireSphere(transform.position, radioSalida);
    }
}