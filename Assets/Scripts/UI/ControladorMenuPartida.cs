using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-300)]
public sealed class ControladorMenuPartida : MonoBehaviour
{
    private enum Estado { Jugando, Pausa, Configuracion, Muerte, Victoria }

    [SerializeField] private GameObject panelPausa;
    [SerializeField] private GameObject panelConfiguracion;
    [SerializeField] private GameObject panelMuerte;
    [SerializeField] private GameObject panelVictoria;
    [SerializeField] private SaludJugador saludJugador;
    [SerializeField] private SaludEnemigo saludJefe;
    [SerializeField] private Behaviour[] controlesJugador;

    private Estado estado;
    private bool[] controlesActivos;
    private float escalaAnterior;
    private CursorLockMode bloqueoAnterior;
    private bool cursorVisibleAnterior;

    private void Awake()
    {
        controlesActivos = new bool[controlesJugador.Length];
    }

    private void OnEnable()
    {
        if (saludJugador != null) saludJugador.Murio += MostrarMuerte;
        if (saludJefe != null) saludJefe.Murio += MostrarVictoria;
    }

    private void OnDisable()
    {
        if (saludJugador != null) saludJugador.Murio -= MostrarMuerte;
        if (saludJefe != null) saludJefe.Murio -= MostrarVictoria;

        if (estado != Estado.Jugando)
            RestaurarPartida();
    }

    private void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame != true)
            return;

        switch (estado)
        {
            case Estado.Jugando:
                Mostrar(Estado.Pausa);
                break;
            case Estado.Pausa:
                Continuar();
                break;
            case Estado.Configuracion:
                VolverAPausa();
                break;
        }
    }

    public void AbrirConfiguracion()
    {
        if (estado == Estado.Pausa) Mostrar(Estado.Configuracion);
    }

    public void VolverAPausa()
    {
        if (estado == Estado.Configuracion) Mostrar(Estado.Pausa);
    }

    public void Continuar()
    {
        if (estado == Estado.Pausa) RestaurarPartida();
    }

    public void Reintentar() => Cargar(SceneManager.GetActiveScene().name);
    public void IrAlMenuPrincipal() => Cargar("MainMenu");

    private void MostrarMuerte() => Mostrar(Estado.Muerte);
    private void MostrarVictoria() => Mostrar(Estado.Victoria);

    private void Mostrar(Estado siguiente)
    {
        if (estado == Estado.Muerte || estado == Estado.Victoria)
            return;

        if (estado == Estado.Jugando)
        {
            escalaAnterior = Time.timeScale;
            bloqueoAnterior = Cursor.lockState;
            cursorVisibleAnterior = Cursor.visible;

            for (int i = 0; i < controlesJugador.Length; i++)
            {
                Behaviour control = controlesJugador[i];
                if (control == null) continue;

                controlesActivos[i] = control.enabled;
                control.enabled = false;
            }

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        estado = siguiente;
        ActualizarPaneles();
    }

    private void RestaurarPartida()
    {
        estado = Estado.Jugando;
        ActualizarPaneles();
        Time.timeScale = escalaAnterior;
        Cursor.lockState = bloqueoAnterior;
        Cursor.visible = cursorVisibleAnterior;

        for (int i = 0; i < controlesJugador.Length; i++)
        {
            if (controlesJugador[i] != null)
                controlesJugador[i].enabled = controlesActivos[i];
        }
    }

    private void ActualizarPaneles()
    {
        panelPausa.SetActive(estado == Estado.Pausa);
        panelConfiguracion.SetActive(estado == Estado.Configuracion);
        panelMuerte.SetActive(estado == Estado.Muerte);
        panelVictoria.SetActive(estado == Estado.Victoria);
    }

    private void Cargar(string escena)
    {
        if (estado != Estado.Jugando) RestaurarPartida();
        SceneManager.LoadScene(escena);
    }
}