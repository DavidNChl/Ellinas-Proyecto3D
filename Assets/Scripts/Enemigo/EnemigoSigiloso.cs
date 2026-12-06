using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemigoSigiloso : MonoBehaviour, IMovimientoArana
{
    [Header("Configuración")]
    public float velocidadAcecho = 2.5f;
    public float velocidadAtaque = 5.0f;
    [Range(0f, 100f)] public float probabilidadAcechar = 50f;

    [Header("Detección Visión")]
    public float distanciaMaximaRayo = 30f;
    public LayerMask capasObstaculos;

    [Header("Optimización")]
    [SerializeField] private float intervaloActualizacionIA = 0.2f;

    private NavMeshAgent agent;
    private Camera camaraJugador;
    private Transform camaraTransform;
    private Transform jugadorTransform;
    private Collider enemigoCollider;
    private bool esAcechador = false;
    private float temporizadorIA;

    private static readonly Plane[] planosFrustumCache = new Plane[6];
    private static int ultimoFrameFrustum = -1;

    // Implementación de IMovimientoArana para controlar sus animaciones
    public Vector3 Velocidad => agent != null ? agent.velocity : Vector3.zero;
    public bool EstaDetenida => agent == null || agent.isStopped || agent.velocity.sqrMagnitude < 0.05f;
    public bool EstaEnSuelo => agent != null && agent.isOnNavMesh && !agent.isOnOffMeshLink;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemigoCollider = GetComponent<Collider>();
    }

    void Start()
    {
        ControladorJugador jugador = FindFirstObjectByType<ControladorJugador>();

        if (jugador != null)
        {
            jugadorTransform = jugador.transform;
            Transform vistaJugador = jugador.camaraTransform;

            if (vistaJugador != null)
                camaraJugador = vistaJugador.GetComponent<Camera>();

            if (camaraJugador == null)
                camaraJugador = Camera.main;

            if (camaraJugador != null)
                camaraTransform = camaraJugador.transform;
        }

        esAcechador = Random.Range(0f, 100f) <= probabilidadAcechar;
        temporizadorIA = Random.Range(0f, intervaloActualizacionIA);
    }

    void Update()
    {
        if (jugadorTransform == null || camaraJugador == null || !agent.isOnNavMesh) return;

        temporizadorIA -= Time.deltaTime;
        if (temporizadorIA > 0f) return;
        temporizadorIA = intervaloActualizacionIA;

        bool enRabia = ManejadorHorda.Instancia != null && ManejadorHorda.Instancia.modoRabiaActivado;

        if (enRabia)
        {
            MoverHaciaJugador(velocidadAtaque);
            return;
        }

        if (!esAcechador || EsVistoPorJugador())
        {
            DetenerEnSeco();
        }
        else
        {
            MoverHaciaJugador(velocidadAcecho);
        }
    }

    private void MoverHaciaJugador(float velocidadObjetivo)
    {
        agent.isStopped = false;
        agent.speed = velocidadObjetivo;
        agent.SetDestination(jugadorTransform.position);
    }

    private void DetenerEnSeco()
    {
        if (!agent.isStopped)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero; // Evita que patine al congelarse
        }
    }

    bool EsVistoPorJugador()
    {
        if (ultimoFrameFrustum != Time.frameCount)
        {
            GeometryUtility.CalculateFrustumPlanes(camaraJugador, planosFrustumCache);
            ultimoFrameFrustum = Time.frameCount;
        }

        Bounds bounds = enemigoCollider != null ? enemigoCollider.bounds : new Bounds(transform.position, Vector3.one);

        if (!GeometryUtility.TestPlanesAABB(planosFrustumCache, bounds))
            return false;

        Vector3 origenCamara = camaraTransform.position;
        Vector3 destinoCentro = bounds.center; // Apunta al centro del cuerpo, no a los pies
        Vector3 direccionHaciaEnemigo = destinoCentro - origenCamara;

        if (Physics.Raycast(origenCamara, direccionHaciaEnemigo.normalized, out RaycastHit hit, distanciaMaximaRayo, capasObstaculos, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform != transform && !hit.transform.IsChildOf(transform))
                return false;
        }

        return true;
    }
}