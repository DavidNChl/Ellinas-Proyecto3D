using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class ControladorMenuPrincipal : MonoBehaviour
{
    [SerializeField] private string escenaJuego = "SampleScene";
    [SerializeField] private GameObject panelPrincipal;
    [SerializeField] private GameObject panelConfiguracion;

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
        panelPrincipal.SetActive(false);
        panelConfiguracion.SetActive(true);
    }

    public void VolverAlPrincipal()
    {
        panelConfiguracion.SetActive(false);
        panelPrincipal.SetActive(true);
    }

    public void Salir()
    {
        Application.Quit();
    }
}