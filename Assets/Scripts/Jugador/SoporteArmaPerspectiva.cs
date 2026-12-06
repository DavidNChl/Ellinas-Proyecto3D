using System;
using UnityEngine;

public class SoporteArmaPerspectiva : MonoBehaviour
{
    [Serializable]
    public class ItemEnManoPerspectiva
    {
        public string nombreEnInventario = "Pistola";
        [Tooltip("El único GameObject 3D de este objeto (arma o molotov).")]
        public GameObject modeloObjeto;
        [Tooltip("Objeto vacío hijo de la Cámara (posición/rotación en 1ª persona).")]
        public Transform puntoPrimeraPersona;
        [Tooltip("Objeto vacío hijo de la Mano del personaje (posición/rotación en 3ª persona).")]
        public Transform puntoTerceraPersona;
    }

    [Header("Referencias")]
    [SerializeField] private PlayerLookController vista;
    [SerializeField] private InventarioJugador inventario;

    [Header("Objetos Equipables (Ametralladora, Molotov, etc.)")]
    [SerializeField] private ItemEnManoPerspectiva[] objetosEquipables;

    private bool ultimaPerspectivaTercera;
    private string ultimoObjetoEquipado = "__INICIAL__";

    private void Awake()
    {
        if (vista == null) vista = GetComponent<PlayerLookController>();
        if (inventario == null) inventario = GetComponent<InventarioJugador>();
    }

    private void Start()
    {
        if (vista != null)
            ultimaPerspectivaTercera = vista.IsThirdPerson;

        ActualizarTodo(true);
    }

    private void LateUpdate()
    {
        if (vista == null || inventario == null) return;

        bool cambioPerspectiva = vista.IsThirdPerson != ultimaPerspectivaTercera;
        string equipadoActual = inventario.ObjetoEquipadoActual;
        bool cambioItem = equipadoActual != ultimoObjetoEquipado;

        if (cambioPerspectiva || cambioItem)
        {
            ultimaPerspectivaTercera = vista.IsThirdPerson;
            ultimoObjetoEquipado = equipadoActual;
            ActualizarTodo(cambioPerspectiva);
        }
    }

    private void ActualizarTodo(bool reanclar)
    {
        if (objetosEquipables == null) return;

        string equipadoActual = inventario != null ? inventario.ObjetoEquipadoActual : string.Empty;
        bool enTercera = vista != null && vista.IsThirdPerson;

        for (int i = 0; i < objetosEquipables.Length; i++)
        {
            ItemEnManoPerspectiva item = objetosEquipables[i];
            if (item == null || item.modeloObjeto == null) continue;

            // 1. Mover de padre entre 1ª y 3ª persona si cambió la cámara
            if (reanclar)
            {
                Transform destino = enTercera ? item.puntoTerceraPersona : item.puntoPrimeraPersona;
                if (destino != null)
                {
                    item.modeloObjeto.transform.SetParent(destino, false);
                    item.modeloObjeto.transform.localPosition = Vector3.zero;
                    item.modeloObjeto.transform.localRotation = Quaternion.identity;
                }
            }

            // 2. Activar solo el modelo que coincide con el slot seleccionado en el inventario
            bool debeEstarActivo = !string.IsNullOrEmpty(equipadoActual) && equipadoActual == item.nombreEnInventario;
            if (item.modeloObjeto.activeSelf != debeEstarActivo)
            {
                item.modeloObjeto.SetActive(debeEstarActivo);
            }
        }
    }
}