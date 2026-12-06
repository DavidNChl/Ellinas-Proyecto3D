using UnityEngine;

public class AranaMenorIA : MonoBehaviour, IMovimientoArana
{
    [Header("Objetivo y Capas")]
    [SerializeField] private Transform objetivo;
    [SerializeField] private LayerMask capasSuperficie;

    [Header("Velocidad Variable")]
    [SerializeField] private float velocidadMinima = 4.5f;
    [SerializeField] private float velocidadMaxima = 7.2f;
    private float velocidadActual;

    [Header("Persecución y Movimiento")]
    [SerializeField] private float distanciaDeteccion = 18f;
    [SerializeField] private bool persecucionInfinita = false;
    [SerializeField] private float amplitudZigZag = 1.2f;
    [SerializeField] private float frecuenciaZigZag = 3.5f;
    [SerializeField] private float velocidadAlineacion = 12f;

    [Header("Adherencia a Paredes y Techo")]
    [SerializeField] private float radioSensor = 0.35f;
    [SerializeField] private float distanciaSuelo = 0.7f;
    [SerializeField] private float distanciaPared = 0.9f;

    private Vector3 normalSuperficie = Vector3.up;
    private float semillaAleatoria;
    private float tiempoSiguienteCheck;

    public Vector3 Velocidad { get; private set; }
    public bool EstaDetenida { get; private set; } = true;
    public bool EstaEnSuelo { get; private set; } = true;

    private void Awake()
    {
        velocidadActual = Random.Range(velocidadMinima, velocidadMaxima);
    }

    private void Start()
    {
        semillaAleatoria = Random.Range(0f, 100f);
        if (objetivo == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) objetivo = player.transform;
        }
    }

    private void Update()
    {
        if (objetivo == null)
        {
            Velocidad = Vector3.zero;
            EstaDetenida = true;
            return;
        }

        if (!persecucionInfinita)
        {
            float distJugador = Vector3.Distance(transform.position, objetivo.position);
            if (distJugador > distanciaDeteccion)
            {
                Velocidad = Vector3.zero;
                EstaDetenida = true;
                return;
            }
        }

        ActualizarSuperficie();
        MoverHaciaObjetivo();
    }

    private void ActualizarSuperficie()
    {
        if (Time.time < tiempoSiguienteCheck) return;
        tiempoSiguienteCheck = Time.time + 0.05f;

        Vector3 origen = transform.position + normalSuperficie * 0.3f;

        if (Physics.SphereCast(origen, radioSensor * 0.8f, transform.forward, out RaycastHit hitPared, distanciaPared, capasSuperficie, QueryTriggerInteraction.Ignore))
        {
            normalSuperficie = Vector3.Lerp(normalSuperficie, hitPared.normal, Time.deltaTime * velocidadAlineacion * 2f).normalized;
            EstaEnSuelo = true;
            return;
        }

        if (Physics.SphereCast(origen, radioSensor, -normalSuperficie, out RaycastHit hitSuelo, distanciaSuelo + 0.4f, capasSuperficie, QueryTriggerInteraction.Ignore))
        {
            normalSuperficie = Vector3.Lerp(normalSuperficie, hitSuelo.normal, Time.deltaTime * velocidadAlineacion).normalized;
            Vector3 posPegada = hitSuelo.point + normalSuperficie * 0.12f;
            transform.position = Vector3.Lerp(transform.position, posPegada, Time.deltaTime * 15f);
            EstaEnSuelo = true;
        }
        else
        {
            normalSuperficie = Vector3.Lerp(normalSuperficie, Vector3.up, Time.deltaTime * 5f).normalized;
            transform.position += Vector3.down * (9.8f * Time.deltaTime);
            EstaEnSuelo = false;
        }
    }

    private void MoverHaciaObjetivo()
    {
        Vector3 haciaJugador = (objetivo.position - transform.position).normalized;
        Vector3 direccionEnPlano = Vector3.ProjectOnPlane(haciaJugador, normalSuperficie).normalized;

        if (direccionEnPlano.sqrMagnitude < 0.001f)
            direccionEnPlano = Vector3.ProjectOnPlane(transform.forward, normalSuperficie).normalized;

        Vector3 lateral = Vector3.Cross(normalSuperficie, direccionEnPlano).normalized;
        float ruido = (Mathf.PerlinNoise(Time.time * frecuenciaZigZag, semillaAleatoria) - 0.5f) * 2f;
        Vector3 direccionFinal = (direccionEnPlano + lateral * (ruido * amplitudZigZag)).normalized;

        Velocidad = direccionFinal * velocidadActual;
        EstaDetenida = Velocidad.sqrMagnitude < 0.01f;

        transform.position += Velocidad * Time.deltaTime;
        Quaternion rotObjetivo = Quaternion.LookRotation(direccionFinal, normalSuperficie);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotObjetivo, Time.deltaTime * velocidadAlineacion);
    }

    public void ConfigurarVarianteAcosadora(float minVel, float maxVel, float zigzag = 0.4f)
    {
        persecucionInfinita = true;
        velocidadMinima = minVel;
        velocidadMaxima = maxVel;
        velocidadActual = Random.Range(minVel, maxVel);
        amplitudZigZag = zigzag; // Menor zigzag para que corra más directo tras el jugador
    }

    public void ForzarPersecucion(float nuevoRango = 50f)
    {
        distanciaDeteccion = nuevoRango;
    }
}