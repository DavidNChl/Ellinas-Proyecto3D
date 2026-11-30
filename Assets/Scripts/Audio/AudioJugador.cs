using UnityEngine;

public sealed class AudioJugador : MonoBehaviour
{
    [SerializeField] private DisparoJugador disparo;
    [SerializeField] private AudioSource fuente;
    [SerializeField] private AudioClip clipDisparo;
    [SerializeField] private CadenciaPasosJugador cadenciaPasos;
    [SerializeField] private AudioClip[] clipsPasos;
    [SerializeField, Range(0f, 1f)] private float volumenPasos = 0.25f;
    [SerializeField, Range(0f, 1f)] private float volumenDisparo = 0.7f;

    private void Awake()
    {
        if (disparo != null && fuente != null && clipDisparo != null)
            return;

        Debug.LogError(
            "AudioJugador necesita Disparo, Fuente y Clip Disparo.",
            this
        );
        enabled = false;
    }

    private void OnEnable()
    {
        disparo.DisparoRealizado += ReproducirDisparo;
        // Dentro de OnEnable()
        if (cadenciaPasos != null)
            cadenciaPasos.PasoRealizado += ReproducirPaso;
    }

    private void OnDisable()
    {
        if (disparo != null)
            disparo.DisparoRealizado -= ReproducirDisparo;
        // Dentro de OnDisable()
        if (cadenciaPasos != null)
            cadenciaPasos.PasoRealizado -= ReproducirPaso;
    }

    private void ReproducirDisparo()
    {
        fuente.PlayOneShot(clipDisparo, volumenDisparo);
    }
    private void ReproducirPaso()
    {
        Debug.Log("AudioJugador recibió un paso", this);
        if (clipsPasos == null || clipsPasos.Length == 0)
            return;

        AudioClip clip = clipsPasos[Random.Range(0, clipsPasos.Length)];

        if (clip != null)
            fuente.PlayOneShot(clip, volumenPasos);
    }
}