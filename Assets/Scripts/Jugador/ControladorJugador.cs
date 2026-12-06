using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(PlayerLookController))]
public class ControladorJugador : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerInputReader input;
    [SerializeField] private PlayerLookController vista;

    [Header("Movimiento")]
    [SerializeField] private float velocidad = 3.5f;
    [SerializeField] private float velocidadCarrera = 7f;
    [SerializeField] private float velocidadGiro = 900f;

    [Header("Salto")]
    [Tooltip("Altura aproximada del salto en metros.")]
    [SerializeField] private float fuerzaSalto = 1.35f;
    [SerializeField] private float gravedad = -20f;
    [SerializeField] private LayerMask capasDeSuelo = ~0;
    [SerializeField] private float tiempoCoyote = 0.16f;
    [SerializeField] private float bufferSalto = 0.14f;

    private CharacterController controller;
    private float velocidadVertical;
    private float temporizadorCoyote;
    private float temporizadorBufferSalto;
    private bool enSueloCalculado;

    public bool EstaEnSuelo => enSueloCalculado;
    public bool EstaCorriendo { get; private set; }
    public float IntensidadMovimiento { get; private set; }
    public float VelocidadActual =>
        IntensidadMovimiento <= 0.01f ? 0f : (EstaCorriendo ? velocidadCarrera : velocidad);

    public Transform camaraTransform =>
        vista != null ? vista.ViewTransform : null;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (input == null)
            input = GetComponent<PlayerInputReader>();

        if (vista == null)
            vista = GetComponent<PlayerLookController>();
    }

    private void Update()
    {
        ActualizarMovimiento();
    }

    private void ActualizarMovimiento()
    {
        enSueloCalculado = VerificarSuelo();

        if (enSueloCalculado)
        {
            temporizadorCoyote = tiempoCoyote;
            if (velocidadVertical < 0f)
                velocidadVertical = -2f;
        }
        else
        {
            temporizadorCoyote -= Time.deltaTime;
        }

        if (input.JumpPressed)
            temporizadorBufferSalto = bufferSalto;
        else
            temporizadorBufferSalto -= Time.deltaTime;

        Vector2 entrada = input.Movement;
        IntensidadMovimiento = entrada.magnitude;

        EstaCorriendo =
            input.SprintHeld &&
            entrada.sqrMagnitude > 0.01f;

        Transform camara = vista.ViewTransform;
        if (camara == null)
            return;

        Vector3 adelante = Vector3.ProjectOnPlane(camara.forward, Vector3.up);
        if (adelante.sqrMagnitude < 0.001f)
            adelante = vista.MovementRotation * Vector3.forward;

        adelante.Normalize();
        Vector3 derecha = Vector3.Cross(Vector3.up, adelante).normalized;
        Vector3 direccion = adelante * entrada.y + derecha * entrada.x;

        if (vista.IsThirdPerson)
        {
            if (direccion.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    Quaternion.LookRotation(direccion),
                    velocidadGiro * Time.deltaTime
                );
            }
        }
        else
        {
            transform.rotation = vista.MovementRotation;
        }

        // Salto tolerante a bajadas y bordes de roca
        if (temporizadorBufferSalto > 0f && temporizadorCoyote > 0f)
        {
            velocidadVertical = Mathf.Sqrt(fuerzaSalto * -2f * gravedad);
            temporizadorBufferSalto = 0f;
            temporizadorCoyote = 0f;
            enSueloCalculado = false;
        }

        velocidadVertical += gravedad * Time.deltaTime;

        float velocidadActual = EstaCorriendo ? velocidadCarrera : velocidad;
        Vector3 movimiento = direccion * velocidadActual + Vector3.up * velocidadVertical;

        CollisionFlags colisiones = controller.Move(movimiento * Time.deltaTime);

        if ((colisiones & CollisionFlags.Below) != 0 && velocidadVertical < 0f)
        {
            enSueloCalculado = true;
            temporizadorCoyote = tiempoCoyote;
        }

        if ((colisiones & CollisionFlags.Above) != 0 && velocidadVertical > 0f)
        {
            velocidadVertical = 0f;
        }
    }

    private bool VerificarSuelo()
    {
        if (controller.isGrounded)
            return true;

        Bounds limites = controller.bounds;
        float radio = Mathf.Max(0.15f, controller.radius * 0.85f);
        Vector3 origen = new Vector3(
            limites.center.x,
            limites.min.y + radio + 0.08f,
            limites.center.z
        );

        int mascara = capasDeSuelo.value != 0
            ? capasDeSuelo.value
            : ~LayerMask.GetMask("Player");

        if (Physics.SphereCast(
            origen,
            radio,
            Vector3.down,
            out RaycastHit impacto,
            0.22f,
            mascara,
            QueryTriggerInteraction.Ignore))
        {
            float inclinacion = Vector3.Angle(impacto.normal, Vector3.up);
            return inclinacion <= controller.slopeLimit + 5f;
        }

        return false;
    }

    private void OnDisable()
    {
        velocidadVertical = 0f;
        EstaCorriendo = false;
        IntensidadMovimiento = 0f;
        temporizadorCoyote = 0f;
        temporizadorBufferSalto = 0f;
    }
}