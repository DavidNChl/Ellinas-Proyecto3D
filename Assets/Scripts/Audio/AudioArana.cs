using UnityEngine;

[RequireComponent(typeof(AtaqueArana), typeof(AudioSource))]
public sealed class AudioArana : MonoBehaviour
{
    [SerializeField] private AudioClip clipAtaque;
    [SerializeField] private AudioClip clipImpacto;
    [SerializeField, Range(0f, 1f)] private float volumenAtaque = 0.55f;
    [SerializeField, Range(0f, 1f)] private float volumenImpacto = 0.65f;
    [SerializeField] private CadenciaPasosArana cadenciaPasos;
    [SerializeField] private AudioClip[] clipsPasos;
    [SerializeField, Range(0f, 1f)] private float volumenPasos = 0.25f;

    private AtaqueArana ataque;
    private AudioSource fuente;

    private void Awake()
    {
        ataque = GetComponent<AtaqueArana>();
        fuente = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        ataque.AtaqueIniciado += ReproducirAtaque;
        ataque.ImpactoConfirmado += ReproducirImpacto;
        if (cadenciaPasos != null)
            cadenciaPasos.PasoRealizado += ReproducirPaso;
    }

    private void OnDisable()
    {
        ataque.AtaqueIniciado -= ReproducirAtaque;
        ataque.ImpactoConfirmado -= ReproducirImpacto;
        if (cadenciaPasos != null)
            cadenciaPasos.PasoRealizado -= ReproducirPaso;
    }

    private void ReproducirAtaque()
    {
        if (clipAtaque != null)
            fuente.PlayOneShot(clipAtaque, volumenAtaque);
    }

    private void ReproducirImpacto()
    {
        if (clipImpacto != null)
            fuente.PlayOneShot(clipImpacto, volumenImpacto);
    }
    private void ReproducirPaso()
    {
        if (clipsPasos == null || clipsPasos.Length == 0)
            return;

        AudioClip clip = clipsPasos[Random.Range(0, clipsPasos.Length)];

        if (clip != null)
            fuente.PlayOneShot(clip, volumenPasos);
    }
}