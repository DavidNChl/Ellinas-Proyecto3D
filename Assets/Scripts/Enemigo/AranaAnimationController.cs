using UnityEngine;

public class AranaAnimationController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Animator animator;

    [Header("Sincronización de Pasos")]
    [SerializeField] private float velocidadBaseCaminata = 2.5f;
    [SerializeField] private float suavizadoTransicion = 0.1f;

    private IMovimientoArana movimiento;
    private static readonly int SpeedHash = Animator.StringToHash("speed");
    private static readonly int AnimSpeedHash = Animator.StringToHash("animSpeed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private void Awake()
    {
        movimiento = GetComponent<IMovimientoArana>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        if (animator == null || movimiento == null)
        {
            Debug.LogError("Falta Animator o un script que implemente IMovimientoArana.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        float velocidadActual = movimiento.EstaDetenida ? 0f : movimiento.Velocidad.magnitude;
        animator.SetFloat(SpeedHash, velocidadActual, suavizadoTransicion, Time.deltaTime);

        float multiplicador = velocidadActual > 0.1f
            ? Mathf.Clamp(velocidadActual / velocidadBaseCaminata, 0.75f, 2.5f)
            : 1f;
        animator.SetFloat(AnimSpeedHash, multiplicador);
    }

    public void ReproducirAtaque()
    {
        if (animator != null) animator.SetTrigger(AttackHash);
    }
}