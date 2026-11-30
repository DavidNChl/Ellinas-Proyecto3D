using UnityEngine;

public sealed class AudioDeEscena : MonoBehaviour
{
    [SerializeField] private AudioClip pista;
    [SerializeField, Min(0.01f)] private float segundosDeFundido = 1f;

    private void Start()
    {
        if (pista == null || AudioManager.Instancia == null)
        {
            Debug.LogError(
                "AudioDeEscena necesita una pista asignada y un AudioManager activo.",
                this
            );
            return;
        }

        AudioManager.Instancia.ReproducirMusica(pista, segundosDeFundido);
    }
}