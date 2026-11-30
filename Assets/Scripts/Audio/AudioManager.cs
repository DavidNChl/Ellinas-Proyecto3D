using System.Collections;
using UnityEngine;

public sealed class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia { get; private set; }

    [SerializeField] private AudioSource musicA;
    [SerializeField] private AudioSource musicB;

    private AudioSource pistaActiva;
    private Coroutine fundido;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        if (musicA == null || musicB == null || musicA == musicB)
        {
            Debug.LogError("Asigna dos AudioSource distintos al AudioManager.", this);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instancia == this)
            Instancia = null;
    }

    public void ReproducirMusica(AudioClip pista, float segundos)
    {
        if (pista == null)
            return;

        if (pistaActiva != null && pistaActiva.clip == pista && pistaActiva.isPlaying)
            return;

        if (fundido != null)
            StopCoroutine(fundido);

        AudioSource anterior = pistaActiva;
        AudioSource siguiente = anterior == musicA ? musicB : musicA;

        siguiente.Stop();
        siguiente.clip = pista;
        siguiente.volume = 0f;
        siguiente.Play();

        pistaActiva = siguiente;
        fundido = StartCoroutine(Fundir(anterior, siguiente, Mathf.Max(0.01f, segundos)));
    }

    private IEnumerator Fundir(AudioSource anterior, AudioSource siguiente, float segundos)
    {
        float volumenAnterior = anterior != null ? anterior.volume : 0f;
        float tiempo = 0f;

        while (tiempo < segundos)
        {
            float progreso = tiempo / segundos;
            siguiente.volume = progreso;

            if (anterior != null)
                anterior.volume = Mathf.Lerp(volumenAnterior, 0f, progreso);

            yield return null;
            tiempo += Time.unscaledDeltaTime;
        }

        siguiente.volume = 1f;

        if (anterior != null)
        {
            anterior.volume = 0f;
            anterior.Stop();
            anterior.clip = null;
        }

        fundido = null;
    }
}