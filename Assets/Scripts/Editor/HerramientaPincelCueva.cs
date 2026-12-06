using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class HerramientaPincelCueva : EditorWindow
{
    [Header("Prefabs a Pintar")]
    public List<GameObject> prefabs = new List<GameObject>();
    public Transform contenedorPadre;

    [Header("Ajustes de Colocación")]
    public bool activarPincel = false;
    public bool alinearConSuperficie = true;
    public bool rotacionYRandom = true;
    public Vector2 rangoEscala = new Vector2(0.85f, 1.35f);
    public float desplazamientoNormal = 0f; // Útil para hundir un poco rocas o minerales en la pared
    public float distanciaMinimaEntreClics = 0.8f; // Evita apilar objetos si arrastras el ratón

    private Vector3 ultimaPosicionColocada = Vector3.positiveInfinity;

    [MenuItem("Herramientas/Pincel de Decoración Cueva")]
    public static void MostrarVentana()
    {
        GetWindow<HerramientaPincelCueva>("Pincel Cueva");
    }

    void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    void OnGUI()
    {
        GUILayout.Label("Decorador Rápido de Caverna", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        activarPincel = EditorGUILayout.Toggle("Activar Pincel (Clic Izq)", activarPincel);
        contenedorPadre = (Transform)EditorGUILayout.ObjectField("Objeto Padre (Carpeta)", contenedorPadre, typeof(Transform), true);

        EditorGUILayout.Space();
        alinearConSuperficie = EditorGUILayout.Toggle("Alinear a Pared / Techo", alinearConSuperficie);
        rotacionYRandom = EditorGUILayout.Toggle("Rotación Aleatoria", rotacionYRandom);
        rangoEscala = EditorGUILayout.Vector2Field("Rango Escala (Min / Max)", rangoEscala);
        desplazamientoNormal = EditorGUILayout.FloatField("Hundir/Elevar (Offset)", desplazamientoNormal);
        distanciaMinimaEntreClics = EditorGUILayout.FloatField("Separación al arrastrar", distanciaMinimaEntreClics);

        EditorGUILayout.Space();
        GUILayout.Label("Arrastra aquí tus Prefabs (Rocas, Minerales, Props):", EditorStyles.miniBoldLabel);

        // Lista editable de prefabs en la ventana
        SerializedObject so = new SerializedObject(this);
        SerializedProperty propPrefabs = so.FindProperty("prefabs");
        EditorGUILayout.PropertyField(propPrefabs, true);
        so.ApplyModifiedProperties();

        if (GUILayout.Button("Limpiar Lista de Prefabs"))
        {
            prefabs.Clear();
        }
    }

    void OnSceneGUI(SceneView sceneView)
    {
        if (!activarPincel || prefabs == null || prefabs.Count == 0) return;

        Event e = Event.current;
        // Evitar que Unity deseleccione la herramienta al hacer clic en la escena
        HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));

        Ray rayo = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        if (Physics.Raycast(rayo, out RaycastHit hit, 500f))
        {
            // Dibujar círculo guía verde en la pared/suelo donde apunta el ratón
            Handles.color = new Color(0.2f, 0.9f, 0.4f, 0.8f);
            Handles.DrawWireDisc(hit.point, hit.normal, 0.5f);
            Handles.DrawLine(hit.point, hit.point + hit.normal * 0.6f);
            sceneView.Repaint();

            // Clic izquierdo o arrastrar manteniendo clic izquierdo (sin Alt para poder rotar cámara)
            if ((e.type == EventType.MouseDown || e.type == EventType.MouseDrag) && e.button == 0 && !e.alt)
            {
                if (e.type == EventType.MouseDown || Vector3.Distance(hit.point, ultimaPosicionColocada) >= distanciaMinimaEntreClics)
                {
                    ColocarPrefab(hit);
                    ultimaPosicionColocada = hit.point;
                    e.Use();
                }
            }
        }
    }

    void ColocarPrefab(RaycastHit hit)
    {
        // Elegir un prefab válido al azar de la lista
        List<GameObject> validos = prefabs.FindAll(p => p != null);
        if (validos.Count == 0) return;

        GameObject elegido = validos[Random.Range(0, validos.Count)];
        GameObject instancia = (GameObject)PrefabUtility.InstantiatePrefab(elegido);

        Undo.RegisterCreatedObjectUndo(instancia, "Pintar Prop Cueva");

        if (contenedorPadre != null)
            instancia.transform.SetParent(contenedorPadre);

        // Posición con ligero offset opcional para hundir rocas en la pared
        instancia.transform.position = hit.point + hit.normal * desplazamientoNormal;

        // Orientación
        Quaternion rotacion = alinearConSuperficie
            ? Quaternion.FromToRotation(Vector3.up, hit.normal)
            : Quaternion.identity;

        if (rotacionYRandom)
            rotacion *= Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        instancia.transform.rotation = rotacion;

        // Escala aleatoria uniforme
        float escala = Random.Range(rangoEscala.x, rangoEscala.y);
        instancia.transform.localScale = Vector3.one * escala;
    }
}