using UnityEngine;

public class ZonaFuegoMolotov : MonoBehaviour
{
    [SerializeField] private float radioFuego = 4.2f;
    [SerializeField] private float danoPorSegundo = 18f;
    [SerializeField] private float duracionStunJefe = 2.5f;

    private static readonly Collider[] buffer = new Collider[16];
    private float siguienteTick;

    private void Update()
    {
        if (Time.time < siguienteTick) return;
        siguienteTick = Time.time + 0.5f;

        int cantidad = Physics.OverlapSphereNonAlloc(transform.position, radioFuego, buffer, ~0, QueryTriggerInteraction.Collide);
        SaludEnemigo ultimoDanado = null;

        for (int i = 0; i < cantidad; i++)
        {
            JefeAranaIA jefe = buffer[i].GetComponentInParent<JefeAranaIA>();
            if (jefe != null)
                jefe.AplicarStun(duracionStunJefe);

            SaludEnemigo salud = buffer[i].GetComponentInParent<SaludEnemigo>();
            if (salud != null && salud != ultimoDanado)
            {
                ultimoDanado = salud;
                salud.RecibirDano(danoPorSegundo * 0.5f);
            }
        }
    }
}