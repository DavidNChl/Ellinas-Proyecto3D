using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ProyectilMolotov : MonoBehaviour
{
    [SerializeField] private float radioExplosion = 4.5f;
    [SerializeField] private float duracionStun = 4.0f;
    [SerializeField] private float danoImpacto = 20f;
    [SerializeField] private GameObject prefabFuegoSuelo;

    private bool explotado = false;
    private static readonly Collider[] bufferColisiones = new Collider[16];

    public void Lanzar(Vector3 velocidadInicial)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = velocidadInicial;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Detonar(collision.gameObject.name);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player")) return;
        Detonar(other.gameObject.name);
    }

    private void Detonar(string nombreImpacto)
    {
        if (explotado) return;
        explotado = true;

        GameObject fuego = prefabFuegoSuelo != null
            ? Instantiate(prefabFuegoSuelo, transform.position, Quaternion.identity)
            : CrearFuegoProcedural(transform.position);

        if (fuego.GetComponent<ZonaFuegoMolotov>() == null)
            fuego.AddComponent<ZonaFuegoMolotov>();

        Destroy(fuego, duracionStun);

        int cantidad = Physics.OverlapSphereNonAlloc(transform.position, radioExplosion, bufferColisiones, ~0, QueryTriggerInteraction.Collide);
        SaludEnemigo ultimoDanado = null;

        for (int i = 0; i < cantidad; i++)
        {
            JefeAranaIA jefe = bufferColisiones[i].GetComponentInParent<JefeAranaIA>();
            if (jefe != null)
                jefe.AplicarStun(duracionStun);

            SaludEnemigo salud = bufferColisiones[i].GetComponentInParent<SaludEnemigo>();
            if (salud != null && salud != ultimoDanado)
            {
                ultimoDanado = salud;
                salud.RecibirDano(danoImpacto);
            }
        }

        Destroy(gameObject);
    }

    private GameObject CrearFuegoProcedural(Vector3 posicion)
    {
        GameObject objFuego = new GameObject("FuegoMolotov_Efecto");
        objFuego.transform.position = posicion + Vector3.up * 0.15f;

        ParticleSystem ps = objFuego.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.startLifetime = 0.65f;
        main.startSpeed = 2.4f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.4f, 0.95f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.45f, 0.05f, 0.9f),
            new Color(1f, 0.15f, 0f, 0.85f)
        );
        main.gravityModifier = -0.35f;

        var emission = ps.emission;
        emission.rateOverTime = 55f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 2.6f;
        shape.rotation = new Vector3(-90f, 0f, 0f);

        ParticleSystemRenderer renderer = objFuego.GetComponent<ParticleSystemRenderer>();
        Shader shaderParticula = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");
        if (shaderParticula != null)
        {
            Material mat = new Material(shaderParticula);
            mat.color = new Color(1f, 0.4f, 0.05f, 1f);
            renderer.material = mat;
        }

        Light luz = objFuego.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(1f, 0.45f, 0.1f);
        luz.range = 6f;
        luz.intensity = 3.5f;

        return objFuego;
    }
}