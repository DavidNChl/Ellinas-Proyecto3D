using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public sealed class AjustesAudio : MonoBehaviour
{
    private const float VolumenMinimo = 0.0001f;
    private const string Musica = "MusicVol";
    private const string Efectos = "SFXVol";
    private const string Ambiente = "AmbienceVol";

    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider sliderMusica;
    [SerializeField] private Slider sliderEfectos;
    [SerializeField] private Slider sliderAmbiente;

    private void Start()
    {
        Inicializar(sliderMusica, Musica);
        Inicializar(sliderEfectos, Efectos);
        Inicializar(sliderAmbiente, Ambiente);
    }

    public void CambiarMusica(float valor) => GuardarVolumen(Musica, valor);
    public void CambiarEfectos(float valor) => GuardarVolumen(Efectos, valor);
    public void CambiarAmbiente(float valor) => GuardarVolumen(Ambiente, valor);

    private void Inicializar(Slider slider, string parametro)
    {
        if (!mixer.GetFloat(parametro, out float decibelios))
        {
            Debug.LogError($"Falta exponer '{parametro}' en MainMixer.", this);
            slider.interactable = false;
            return;
        }

        string clave = $"Audio.{parametro}";
        float valorActual = Mathf.Pow(10f, decibelios / 20f);
        float valor = Mathf.Clamp(
            PlayerPrefs.GetFloat(clave, valorActual),
            VolumenMinimo,
            1f
        );

        slider.SetValueWithoutNotify(valor);

        if (PlayerPrefs.HasKey(clave))
            mixer.SetFloat(parametro, 20f * Mathf.Log10(valor));
    }

    private void GuardarVolumen(string parametro, float valor)
    {
        valor = Mathf.Clamp(valor, VolumenMinimo, 1f);

        if (mixer.SetFloat(parametro, 20f * Mathf.Log10(valor)))
            PlayerPrefs.SetFloat($"Audio.{parametro}", valor);
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }
}