using System;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public class SlotInventario
{
    public string nombreObjeto = "Vacío";
    public Sprite icono;
    public int cantidad = 0;
    public int capacidadMaxima = 5;
    public bool estaVacio => cantidad <= 0;
}

public class InventarioJugador : MonoBehaviour
{
    [Header("Configuración de Inventario Limitado")]
    [SerializeField] private SlotInventario[] slots = new SlotInventario[3];
    [SerializeField] private SaludJugador saludJugador;

    [Header("Equipamiento Visual")]
    [Tooltip("Objeto 3D del arma sostenida por el jugador (opcional si usas SoporteArmaPerspectiva).")]
    [SerializeField] private GameObject modeloArmaEnMano;
    [SerializeField] private string nombreItemArma = "Pistola";
    [Tooltip("Objeto 3D de la Molotov sostenida por el jugador (opcional si usas SoporteArmaPerspectiva).")]
    [SerializeField] private GameObject modeloMolotovEnMano;

    [Header("Lanzamiento de Molotov (Stun)")]
    [SerializeField] private string nombreItemMolotov = "Molotov";
    [SerializeField] private ProyectilMolotov prefabMolotov;
    [SerializeField] private Transform puntoLanzamiento;
    [SerializeField] private float fuerzaLanzamiento = 14f;
    [SerializeField] private float impulsoVertical = 3.5f;

    public int SlotSeleccionado { get; private set; } = 0;
    public SlotInventario[] Slots => slots;
    public string ObjetoEquipadoActual => slots[SlotSeleccionado].estaVacio ? string.Empty : slots[SlotSeleccionado].nombreObjeto;
    public bool TieneArmaEquipada => ObjetoEquipadoActual == nombreItemArma;
    public bool TieneMolotovEquipada => ObjetoEquipadoActual == nombreItemMolotov;

    public event Action InventarioActualizado;

    private void Awake()
    {
        if (saludJugador == null)
            saludJugador = GetComponent<SaludJugador>();

        if (puntoLanzamiento == null && Camera.main != null)
            puntoLanzamiento = Camera.main.transform;
    }

    private void Start()
    {
        ActualizarVisualEquipamiento();
        InventarioActualizado?.Invoke();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) SeleccionarSlot(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SeleccionarSlot(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) SeleccionarSlot(2);

        // Tecla Q para usar consumibles (Botiquín) o lanzar Molotov
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            UsarObjetoSeleccionado();
        }

        // Clic izquierdo lanza la Molotov si es el objeto seleccionado en mano
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && TieneMolotovEquipada)
        {
            UsarObjetoSeleccionado();
        }
    }

    public void SeleccionarSlot(int indice)
    {
        if (indice < 0 || indice >= slots.Length) return;
        SlotSeleccionado = indice;
        ActualizarVisualEquipamiento();
        InventarioActualizado?.Invoke();
    }

    public bool AgregarObjeto(string nombre, int cantidad, int maxPorSlot = 5, Sprite icono = null)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (!slots[i].estaVacio && slots[i].nombreObjeto == nombre && slots[i].cantidad < slots[i].capacidadMaxima)
            {
                slots[i].cantidad = Mathf.Min(slots[i].cantidad + cantidad, slots[i].capacidadMaxima);
                if (slots[i].icono == null && icono != null)
                    slots[i].icono = icono;

                ActualizarVisualEquipamiento();
                InventarioActualizado?.Invoke();
                return true;
            }
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].estaVacio)
            {
                slots[i].nombreObjeto = nombre;
                slots[i].icono = icono;
                slots[i].capacidadMaxima = maxPorSlot;
                slots[i].cantidad = Mathf.Min(cantidad, maxPorSlot);
                ActualizarVisualEquipamiento();
                InventarioActualizado?.Invoke();
                return true;
            }
        }

        return false;
    }

    public bool ConsumirDelSlot(int indice, int cantidad = 1)
    {
        if (indice < 0 || indice >= slots.Length) return false;
        if (slots[indice].cantidad < cantidad) return false;

        slots[indice].cantidad -= cantidad;
        if (slots[indice].cantidad <= 0)
        {
            slots[indice].cantidad = 0;
            slots[indice].nombreObjeto = "Vacío";
            slots[indice].icono = null;
        }

        ActualizarVisualEquipamiento();
        InventarioActualizado?.Invoke();
        return true;
    }

    public void UsarObjetoSeleccionado()
    {
        SlotInventario actual = slots[SlotSeleccionado];
        if (actual.estaVacio) return;

        if (actual.nombreObjeto == "Botiquin" && saludJugador != null)
        {
            if (ConsumirDelSlot(SlotSeleccionado, 1))
            {
                saludJugador.RecibirDano(-30f);
            }
        }
        else if (actual.nombreObjeto == nombreItemMolotov && prefabMolotov != null)
        {
            if (ConsumirDelSlot(SlotSeleccionado, 1))
            {
                LanzarMolotov();
            }
        }
    }

    private void LanzarMolotov()
    {
        Transform origen = puntoLanzamiento != null ? puntoLanzamiento : transform;
        Vector3 posSpawn = origen.position + origen.forward * 1.3f;

        ProyectilMolotov molotov = Instantiate(prefabMolotov, posSpawn, Quaternion.identity);

        Collider colMolotov = molotov.GetComponent<Collider>();
        if (colMolotov != null)
        {
            foreach (Collider colJugador in GetComponentsInChildren<Collider>())
            {
                Physics.IgnoreCollision(colMolotov, colJugador, true);
            }
        }

        Vector3 velocidad = origen.forward * fuerzaLanzamiento + Vector3.up * impulsoVertical;
        molotov.Lanzar(velocidad);
    }

    private void ActualizarVisualEquipamiento()
    {
        if (modeloArmaEnMano != null)
            modeloArmaEnMano.SetActive(TieneArmaEquipada);

        if (modeloMolotovEnMano != null)
            modeloMolotovEnMano.SetActive(TieneMolotovEquipada);
    }
}