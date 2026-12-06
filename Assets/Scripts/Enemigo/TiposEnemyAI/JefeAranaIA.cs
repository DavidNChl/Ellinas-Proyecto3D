using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class JefeAranaIA : MonoBehaviour, IMovimientoArana
{
    public enum EstadoJefe { Patrulla, PersecucionSuelo, EscalarPared, CaidaEmboscada, Aturdido }

    [Header("Referencias")]
    [SerializeField] private CharacterController controller;
    [SerializeField] private AtaqueArana ataqueArana;
    [SerializeField] private Transform modeloVisual;
    [SerializeField] private LayerMask capasCueva;

    [Header("Detección y Persecución en Túneles")]
    [SerializeField] private float radioDeteccion = 25f;
    [SerializeField] private float velocidadSuelo = 6.2f;
    [SerializeField] private float velocidadGiro = 10f;
    [SerializeField] private float distanciaSensorPared = 1.6f;

    [Header("Escalada y Emboscada desde Techo")]
    [SerializeField] private float distanciaBusquedaPared = 10f;
    [SerializeField] private float velocidadEscalada = 7.2f;
    [SerializeField] private float alturaMinimaEmboscada = 2.6f;
    [SerializeField] private float tiempoMaximoEscalada = 4.5f;
    [SerializeField] private float cooldownEmboscada = 9f;
    [SerializeField] private float radioImpactoCaida = 3.2f;
    [SerializeField] private float danoImpactoCaida = 35f;

    [Header("Aturdimiento (Molotov)")]
    [SerializeField] private GameObject efectoFuegoStun;

    private EstadoJefe estadoActual = EstadoJefe.Patrulla;
    private Transform jugador;
    private SaludJugador saludJugador;

    private float temporizadorEmboscada;
    private float temporizadorEstado;
    private float velocidadVertical;
    private Vector3 normalSuperficieActual = Vector3.up;

    public float VelocidadActual { get; private set; }
    public bool EstaDetenido => estadoActual == EstadoJefe.Aturdido;

    public Vector3 Velocidad => transform.forward * VelocidadActual;
    public bool EstaDetenida => estadoActual == EstadoJefe.Aturdido;
    public bool EstaEnSuelo => estadoActual == EstadoJefe.PersecucionSuelo || estadoActual == EstadoJefe.Patrulla;

    private void Awake()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
        if (ataqueArana == null) ataqueArana = GetComponent<AtaqueArana>();
        if (modeloVisual == null && transform.childCount > 0) modeloVisual = transform.GetChild(0);
    }

    private void Start()
    {
        ControladorJugador ctrl = FindFirstObjectByType<ControladorJugador>();
        if (ctrl != null)
        {
            jugador = ctrl.transform;
            saludJugador = ctrl.GetComponentInParent<SaludJugador>();
        }
    }

    private void Update()
    {
        if (jugador == null) return;

        if (temporizadorEmboscada > 0f)
            temporizadorEmboscada -= Time.deltaTime;

        switch (estadoActual)
        {
            case EstadoJefe.Patrulla:
                VelocidadActual = 0f;
                AplicarGravedadSuelo();
                if ((jugador.position - transform.position).sqrMagnitude <= radioDeteccion * radioDeteccion)
                    CambiarEstado(EstadoJefe.PersecucionSuelo);
                break;

            case EstadoJefe.PersecucionSuelo:
                ActualizarPersecucionSuelo();
                break;

            case EstadoJefe.EscalarPared:
                ActualizarEscalada();
                break;

            case EstadoJefe.CaidaEmboscada:
                ActualizarCaida();
                break;

            case EstadoJefe.Aturdido:
                ActualizarAturdido();
                break;
        }
    }

    private void ActualizarPersecucionSuelo()
    {
        Vector3 haciaJugador = jugador.position - transform.position;
        haciaJugador.y = 0f;
        float distSqr = haciaJugador.sqrMagnitude;

        // Intentar escalar pared/techo si hay superficie cerca y cooldown listo
        if (temporizadorEmboscada <= 0f && distSqr > 4f && distSqr < radioDeteccion * radioDeteccion)
        {
            if (IntentarIniciarEscalada(haciaJugador.normalized))
                return;
        }

        // Navegación guiada por sensores en curvas de túneles sin NavMesh
        Vector3 dirDeseada = haciaJugador.sqrMagnitude > 0.01f ? haciaJugador.normalized : transform.forward;
        Vector3 dirNavegacion = CalcularDireccionSinChocar(dirDeseada);

        if (dirNavegacion.sqrMagnitude > 0.01f)
        {
            Quaternion rotObjetivo = Quaternion.LookRotation(dirNavegacion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotObjetivo, Time.deltaTime * velocidadGiro);
        }

        // Frenar justo a distancia de ataque para no empujar al jugador
        float factorVelocidad = distSqr <= 4.2f ? 0f : 1f;
        VelocidadActual = velocidadSuelo * factorVelocidad;

        AplicarGravedadSuelo();
        Vector3 movimiento = (transform.forward * VelocidadActual) + (Vector3.up * velocidadVertical);
        controller.Move(movimiento * Time.deltaTime);

        RestaurarOrientacionVisual();
    }

    private Vector3 CalcularDireccionSinChocar(Vector3 dirObjetivo)
    {
        Vector3 origen = transform.position + Vector3.up * 0.45f;
        Vector3 ajuste = dirObjetivo;

        // Rayo frontal y dos rayos laterales a 40° para doblar en las curvas del túnel
        if (Physics.Raycast(origen, transform.forward, out RaycastHit hitCentro, distanciaSensorPared, capasCueva, QueryTriggerInteraction.Ignore))
        {
            ajuste += hitCentro.normal * 1.8f;
        }

        Vector3 rayoIzq = Quaternion.Euler(0f, -40f, 0f) * transform.forward;
        if (Physics.Raycast(origen, rayoIzq, out RaycastHit hitIzq, distanciaSensorPared * 0.85f, capasCueva, QueryTriggerInteraction.Ignore))
        {
            ajuste += transform.right * 1.2f;
        }

        Vector3 rayoDer = Quaternion.Euler(0f, 40f, 0f) * transform.forward;
        if (Physics.Raycast(origen, rayoDer, out RaycastHit hitDer, distanciaSensorPared * 0.85f, capasCueva, QueryTriggerInteraction.Ignore))
        {
            ajuste -= transform.right * 1.2f;
        }

        ajuste.y = 0f;
        return ajuste.sqrMagnitude > 0.001f ? ajuste.normalized : dirObjetivo;
    }

    private void AplicarGravedadSuelo()
    {
        if (controller.isGrounded && velocidadVertical < 0f)
            velocidadVertical = -4f;
        else
            velocidadVertical += -22f * Time.deltaTime;
    }

    private bool IntentarIniciarEscalada(Vector3 dirJugador)
    {
        Vector3 origen = transform.position + Vector3.up * 0.8f;
        Vector3[] direcciones = {
            transform.right,
            -transform.right,
            dirJugador,
            (dirJugador + transform.right).normalized,
            (dirJugador - transform.right).normalized,
            (Vector3.up + transform.right).normalized,
            (Vector3.up - transform.right).normalized
        };

        float alcanceBusqueda = Mathf.Max(distanciaBusquedaPared, 10f);
        RaycastHit mejorHit = default;
        float menorDist = float.MaxValue;
        bool encontroPared = false;

        for (int i = 0; i < direcciones.Length; i++)
        {
            if (Physics.Raycast(origen, direcciones[i], out RaycastHit hit, alcanceBusqueda, capasCueva, QueryTriggerInteraction.Ignore))
            {
                float angulo = Vector3.Angle(hit.normal, Vector3.up);
                if (angulo > 25f && angulo < 160f && hit.distance < menorDist)
                {
                    menorDist = hit.distance;
                    mejorHit = hit;
                    encontroPared = true;
                }
            }
        }

        if (encontroPared)
        {
            normalSuperficieActual = mejorHit.normal;
            controller.enabled = false;
            transform.position = mejorHit.point + mejorHit.normal * 0.35f;
            CambiarEstado(EstadoJefe.EscalarPared);
            return true;
        }

        return false;
    }

    private void ActualizarEscalada()
    {
        VelocidadActual = velocidadEscalada;
        temporizadorEstado -= Time.deltaTime;
        if (temporizadorEstado <= 0f)
        {
            CambiarEstado(EstadoJefe.CaidaEmboscada);
            return;
        }

        // 1. Mantener el agarre curvo con SphereCast hacia la superficie actual y un rayo extra hacia arriba
        Vector3 dirHaciaSuperficie = -normalSuperficieActual;
        Vector3 origenSensor = transform.position + normalSuperficieActual * 1.2f;

        if (Physics.SphereCast(origenSensor, 0.8f, dirHaciaSuperficie, out RaycastHit hitBase, 4.5f, capasCueva, QueryTriggerInteraction.Ignore))
        {
            normalSuperficieActual = Vector3.Slerp(normalSuperficieActual, hitBase.normal, Time.deltaTime * 12f);
            Vector3 posicionPegada = hitBase.point + hitBase.normal * 0.35f;
            transform.position = Vector3.Lerp(transform.position, posicionPegada, Time.deltaTime * 15f);
        }
        else
        {
            CambiarEstado(EstadoJefe.CaidaEmboscada);
            return;
        }

        // 2. Separar la fase de subir la pared de la fase de caminar boca abajo por el techo
        bool estaEnTecho = normalSuperficieActual.y <= -0.55f;
        Vector3 avance;

        if (!estaEnTecho)
        {
            // Mientras está en la pared o curva: prioridad total a seguir subiendo por la bóveda hacia el techo
            Vector3 subirPorCurva = Vector3.ProjectOnPlane(Vector3.up, normalSuperficieActual).normalized;
            Vector3 acercarHorizontal = Vector3.ProjectOnPlane(jugador.position - transform.position, normalSuperficieActual).normalized;
            avance = (subirPorCurva * 1.8f + acercarHorizontal * 0.6f);
        }
        else
        {
            // Ya está boca abajo en el techo: caminar en horizontal directo hasta quedar encima del jugador
            Vector3 sobreJugador = new Vector3(jugador.position.x, transform.position.y, jugador.position.z);
            avance = Vector3.ProjectOnPlane(sobreJugador - transform.position, normalSuperficieActual);
        }

        if (avance.sqrMagnitude > 0.001f)
        {
            avance.Normalize();
            transform.position += avance * (velocidadEscalada * Time.deltaTime);

            // Rotar el modelo visual pegado a la pared/techo (boca abajo cuando normalSuperficieActual apunta hacia abajo)
            if (modeloVisual != null)
            {
                Quaternion rotObjetivo = Quaternion.LookRotation(avance, normalSuperficieActual);
                modeloVisual.rotation = Quaternion.Slerp(modeloVisual.rotation, rotObjetivo, Time.deltaTime * 14f);
            }
        }

        // 3. Soltarse en emboscada solo cuando ya caminó por el techo hasta situarse encima del jugador
        float distHorizontalSqr = new Vector2(transform.position.x - jugador.position.x, transform.position.z - jugador.position.z).sqrMagnitude;
        float diferenciaAltura = transform.position.y - jugador.position.y;

        if (estaEnTecho && diferenciaAltura >= alturaMinimaEmboscada && distHorizontalSqr <= 4.0f)
        {
            CambiarEstado(EstadoJefe.CaidaEmboscada);
        }
    }

    private void ActualizarCaida()
    {
        VelocidadActual = 0f;
        RestaurarOrientacionVisual();
        velocidadVertical += -24f * Time.deltaTime;
        Vector3 desplazamiento = Vector3.up * (velocidadVertical * Time.deltaTime);

        if (Physics.Raycast(transform.position + Vector3.up * 0.3f, Vector3.down, out RaycastHit hitSuelo, Mathf.Abs(desplazamiento.y) + 0.5f, capasCueva, QueryTriggerInteraction.Ignore))
        {
            transform.position = hitSuelo.point + Vector3.up * 0.05f;
            controller.enabled = true;

            if (saludJugador != null && (jugador.position - transform.position).sqrMagnitude <= radioImpactoCaida * radioImpactoCaida)
                saludJugador.RecibirDano(danoImpactoCaida);

            temporizadorEmboscada = cooldownEmboscada;
            CambiarEstado(EstadoJefe.PersecucionSuelo);
        }
        else
        {
            transform.position += desplazamiento;
        }
    }

    private void ActualizarAturdido()
    {
        VelocidadActual = 0f;
        RestaurarOrientacionVisual();

        if (!controller.enabled)
        {
            if (Physics.Raycast(transform.position + Vector3.up * 0.2f, Vector3.down, out RaycastHit hit, 0.5f, capasCueva))
            {
                transform.position = hit.point + Vector3.up * 0.05f;
                controller.enabled = true;
            }
            else
            {
                transform.position += Vector3.down * (14f * Time.deltaTime);
            }
        }
        else
        {
            AplicarGravedadSuelo();
            controller.Move(Vector3.up * (velocidadVertical * Time.deltaTime));
        }

        temporizadorEstado -= Time.deltaTime;
        if (temporizadorEstado <= 0f)
        {
            if (efectoFuegoStun != null) efectoFuegoStun.SetActive(false);
            if (!controller.enabled) controller.enabled = true;
            CambiarEstado(EstadoJefe.PersecucionSuelo);
        }
    }

    public void AplicarStun(float duracion)
    {
        temporizadorEstado = Mathf.Max(temporizadorEstado, duracion);
        if (efectoFuegoStun != null) efectoFuegoStun.SetActive(true);
        CambiarEstado(EstadoJefe.Aturdido);
    }

    private void CambiarEstado(EstadoJefe nuevoEstado)
    {
        estadoActual = nuevoEstado;
        if (ataqueArana != null)
            ataqueArana.PuedeAtacar = (nuevoEstado == EstadoJefe.PersecucionSuelo);

        if (nuevoEstado == EstadoJefe.EscalarPared)
            temporizadorEstado = tiempoMaximoEscalada;
        else if (nuevoEstado == EstadoJefe.CaidaEmboscada)
            velocidadVertical = -4f;
    }

    private void RestaurarOrientacionVisual()
    {
        if (modeloVisual != null)
            modeloVisual.localRotation = Quaternion.Slerp(modeloVisual.localRotation, Quaternion.identity, Time.deltaTime * 10f);
    }

    private void OnDrawGizmos()
    {
        Vector3 origen = transform.position + Vector3.up * 0.8f;
        float alcance = Mathf.Max(distanciaBusquedaPared, 10f);
        Vector3[] dirs = {
            transform.right, -transform.right, transform.forward,
            (Vector3.up + transform.right).normalized,
            (Vector3.up - transform.right).normalized
        };

        foreach (var d in dirs)
        {
            if (Physics.Raycast(origen, d, out RaycastHit hit, alcance, capasCueva, QueryTriggerInteraction.Ignore))
            {
                float angulo = Vector3.Angle(hit.normal, Vector3.up);
                Gizmos.color = (angulo > 25f && angulo < 160f) ? Color.green : Color.yellow;
                Gizmos.DrawLine(origen, hit.point);
            }
            else
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(origen, origen + d * alcance);
            }
        }
    }
}