using System.Collections.Generic;
using UnityEngine;

public class GeneradorCueva : MonoBehaviour
{
    [Header("Configuración de Generación")]
    [SerializeField] private GameObject prefabAranaMenor;
    [SerializeField] private int cantidadEsparcida = 15;
    [SerializeField] private Vector3 areaGeneracion = new Vector3(40f, 15f, 40f);
    [SerializeField] private LayerMask capasCueva;

    [Header("Optimización de Rendimiento (Culling)")]
    [SerializeField] private Transform jugador;
    [SerializeField] private float distanciaActivacion = 28f;

    private readonly List<GameObject> aranasInstanciadas = new List<GameObject>();
    private float siguienteRevisionCulling;

    private void Start()
    {
        if (jugador == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) jugador = p.transform;
        }

        EsparcirEnemigos();
    }

    private void EsparcirEnemigos()
    {
        if (prefabAranaMenor == null) return;

        int creadas = 0;
        int intentos = 0;

        while (creadas < cantidadEsparcida && intentos < cantidadEsparcida * 8)
        {
            intentos++;
            Vector3 puntoAleatorio = transform.position + new Vector3(
                Random.Range(-areaGeneracion.x * 0.5f, areaGeneracion.x * 0.5f),
                Random.Range(-areaGeneracion.y * 0.5f, areaGeneracion.y * 0.5f),
                Random.Range(-areaGeneracion.z * 0.5f, areaGeneracion.z * 0.5f)
            );

            // Lanza rayos en direcciones aleatorias para pegar arañas tanto en el suelo como en paredes
            Vector3 dirRayo = Random.value > 0.35f ? Vector3.down : Random.onUnitSphere;
            if (Physics.Raycast(puntoAleatorio, dirRayo, out RaycastHit hit, 15f, capasCueva, QueryTriggerInteraction.Ignore))
            {
                // Evitar aparecer justo encima del jugador al inicio
                if (jugador != null && Vector3.Distance(hit.point, jugador.position) < 8f)
                    continue;

                Quaternion rotAlineada = Quaternion.FromToRotation(Vector3.up, hit.normal);
                GameObject arana = Instantiate(prefabAranaMenor, hit.point + hit.normal * 0.12f, rotAlineada, transform);
                aranasInstanciadas.Add(arana);
                creadas++;
            }
        }
    }

    private void Update()
    {
        if (jugador == null || Time.time < siguienteRevisionCulling) return;
        siguienteRevisionCulling = Time.time + 0.4f; // Revisa cada 0.4s para 0 impacto en FPS

        float distSqMax = distanciaActivacion * distanciaActivacion;

        for (int i = aranasInstanciadas.Count - 1; i >= 0; i--)
        {
            GameObject arana = aranasInstanciadas[i];
            if (arana == null)
            {
                aranasInstanciadas.RemoveAt(i);
                continue;
            }

            bool dentroDeRango = (arana.transform.position - jugador.position).sqrMagnitude <= distSqMax;
            if (arana.activeSelf != dentroDeRango)
                arana.SetActive(dentroDeRango);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.25f);
        Gizmos.DrawCube(transform.position, areaGeneracion);
        Gizmos.DrawWireCube(transform.position, areaGeneracion);
    }
}