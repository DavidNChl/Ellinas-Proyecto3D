using UnityEngine;
using UnityEngine.UI;

public class BarraSaludEnemigo : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private SaludEnemigo saludEnemigo;
    [SerializeField] private Slider sliderSalud;
    [SerializeField] private bool ocultarCuandoEstaLlena = false;

    private Camera camaraPrincipal;

    private void Awake()
    {
        if (saludEnemigo == null)
            saludEnemigo = GetComponentInParent<SaludEnemigo>();

        if (sliderSalud == null)
            sliderSalud = GetComponentInChildren<Slider>();

        camaraPrincipal = Camera.main;
    }

    private void Start()
    {
        if (sliderSalud != null)
        {
            sliderSalud.minValue = 0f;
            sliderSalud.maxValue = 1f;
            sliderSalud.value = 1f;
        }
    }

    private void LateUpdate()
    {
        if (saludEnemigo == null || sliderSalud == null) return;

        // 1. Actualizar el valor del Slider (0 a 1)
        float porcentaje = saludEnemigo.PorcentajeSalud;
        sliderSalud.value = porcentaje;

        // Opcional: ocultar si tiene el 100% de vida
        if (ocultarCuandoEstaLlena)
        {
            bool visible = porcentaje < 0.999f && porcentaje > 0f;
            if (sliderSalud.gameObject.activeSelf != visible)
                sliderSalud.gameObject.SetActive(visible);
        }

        // 2. Orientar siempre hacia la cámara del jugador
        if (camaraPrincipal == null)
            camaraPrincipal = Camera.main;

        if (camaraPrincipal != null)
        {
            transform.rotation = Quaternion.LookRotation(transform.position - camaraPrincipal.transform.position);
        }
    }
}