using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class ControladorMenuPrincipal : MonoBehaviour
{
    [SerializeField] private string escenaJuego = "SampleScene";
    [SerializeField] private GameObject panelPrincipal;
    [SerializeField] private GameObject panelConfiguracion;
    [SerializeField] private GameObject panelCreditos;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        VolverAlPrincipal();
    }

    public void Jugar()
    {
        if (!Application.CanStreamedLevelBeLoaded(escenaJuego))
        {
            Debug.LogError(
                $"La escena '{escenaJuego}' debe estar habilitada en Build Profiles.",
                this
            );
            return;
        }

        SceneManager.LoadScene(escenaJuego);
    }

    public void AbrirConfiguracion()
    {
        MostrarPanel(panelConfiguracion);
    }

    public void AbrirCreditos()
    {
        MostrarPanel(panelCreditos);
    }

    public void VolverAlPrincipal()
    {
        MostrarPanel(panelPrincipal);
    }

    public void Salir()
    {
        Application.Quit();
    }

    private void MostrarPanel(GameObject panelVisible)
    {
        if (panelVisible == null)
        {
            Debug.LogError("Falta asignar un panel en ControladorMenuPrincipal.", this);
            return;
        }

        if (panelPrincipal != null)
            panelPrincipal.SetActive(panelVisible == panelPrincipal);

        if (panelConfiguracion != null)
            panelConfiguracion.SetActive(panelVisible == panelConfiguracion);

        if (panelCreditos != null)
            panelCreditos.SetActive(panelVisible == panelCreditos);
    }
}