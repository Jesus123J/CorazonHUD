using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

/// <summary>
/// Arma las escenas del proyecto automaticamente.
/// Menu: Herramientas -> Crear Escena Transformaciones  (corazon 3D=rotacion, vela=traslacion)
///       Herramientas -> Crear Escena Corazon Juego     (demo con flotacion y latido)
/// </summary>
[InitializeOnLoad]
public static class SetupEscenaCorazon
{
    const string RutaCorazon = "Assets/Sprites/CorazonPixel.png";
    const string RutaVela    = "Assets/Sprites/VelaPixel.png";
    const string RutaSombra  = "Assets/Sprites/Sombra.png";

    const string EscenaTransformaciones = "Assets/Scenes/Transformaciones.unity";
    const string EscenaJuego            = "Assets/Scenes/CorazonJuego.unity";
    const string MarcadorVersion        = "ProjectSettings/EscenaVersion.txt";
    const string VersionActual          = "4"; // subir este numero regenera la escena sola

    // El corazon pixel a pixel: O=contorno, R=rojo, H=brillo claro, M=brillo medio
    static readonly string[] GridCorazon =
    {
        "..OOO...OOO..",
        ".ORRRO.ORRRO.",
        "ORHHRRORRRRRO",
        "ORHHRRRRRRRRO",
        "ORMHRRRRRRRRO",
        "ORRRRRRRRRRRO",
        ".ORRRRRRRRRO.",
        "..ORRRRRRRO..",
        "...ORRRRRO...",
        "....ORRRO....",
        ".....ORO.....",
        "......O......"
    };

    static SetupEscenaCorazon()
    {
        if (NecesitaRegenerar())
        {
            EditorApplication.delayCall += () =>
            {
                if (NecesitaRegenerar())
                    CrearTransformaciones();
            };
        }
    }

    static bool NecesitaRegenerar()
    {
        if (!System.IO.File.Exists(EscenaTransformaciones)) return true;
        if (!System.IO.File.Exists(MarcadorVersion)) return true;
        return System.IO.File.ReadAllText(MarcadorVersion).Trim() != VersionActual;
    }

    // ============================================================
    // ESCENA PRINCIPAL: corazon 3D (ROTACION) + vela (TRASLACION)
    // ============================================================
    [MenuItem("Herramientas/Crear Escena Transformaciones")]
    public static void CrearTransformaciones()
    {
        ConfigurarSprite(RutaVela, FilterMode.Point);
        ConfigurarSprite(RutaSombra, FilterMode.Bilinear);

        var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        ConfigurarCamara(perspectiva: true);

        // -------- CORAZON 3D (voxels): rotacion tipo item de juego --------
        // Sombra en el piso que se encoge cuando el corazon sube
        GameObject sombra = CrearSprite("Sombra Corazon", RutaSombra,
                                        new Vector3(-4f, -1.6f, 0f), 1.2f);

        GameObject corazon3D = CrearCorazon3D(new Vector3(-4f, 0.6f, 0f), 0.24f);
        // CorazonMovimiento = el paquete completo de item de juego:
        // gira en Y + flota arriba/abajo + late + sombra reactiva + se mueve con WASD
        var item = corazon3D.AddComponent<CorazonMovimiento>();
        item.giroItem = true;
        item.velocidadGiro = 90f;
        item.alturaFlotacion = 0.5f;
        item.velocidadFlotacion = 2f;
        item.latido = true;
        item.fuerzaLatido = 0.12f;
        item.sombra = sombra.transform;
        item.distanciaSombra = 2.2f; // el corazon 3D es mas grande que el sprite

        // -------- VELA: demuestra TRASLACION --------
        GameObject vela = CrearSprite("Vela (Traslacion)", RutaVela,
                                      new Vector3(3.5f, 0.6f, 0f), 0.55f);
        var tras = vela.AddComponent<TraslacionObjeto>();
        tras.direccion = new Vector3(1f, 0f, 0f);
        tras.distancia = 4f;
        tras.velocidad = 2f;

        // -------- Etiquetas --------
        CrearEtiqueta("ROTACION 3D", new Vector3(-4f, -2.8f, 0f));
        CrearEtiqueta("TRASLACION",  new Vector3(3.5f, -2.8f, 0f));

        GuardarEscena(escena, EscenaTransformaciones);
        Debug.Log("Escena lista: corazon 3D rotando y vela trasladandose. Dale PLAY.");
    }

    // Construye el corazon como voxels: un cubo 3D por cada pixel
    static GameObject CrearCorazon3D(Vector3 posicion, float escala)
    {
        Material matContorno = ObtenerMaterial("M_CorazonContorno", new Color(0.18f, 0.05f, 0.05f));
        Material matRojo     = ObtenerMaterial("M_CorazonRojo",     new Color(0.94f, 0.23f, 0.19f));
        Material matBrillo   = ObtenerMaterial("M_CorazonBrillo",   new Color(0.99f, 0.80f, 0.80f));
        Material matMedio    = ObtenerMaterial("M_CorazonMedio",    new Color(0.98f, 0.51f, 0.47f));

        GameObject padre = new GameObject("Corazon 3D (Rotacion)");
        padre.transform.position = posicion;

        int alto = GridCorazon.Length;
        int ancho = GridCorazon[0].Length;

        for (int fila = 0; fila < alto; fila++)
        {
            for (int col = 0; col < ancho; col++)
            {
                char c = GridCorazon[fila][col];
                if (c == '.') continue;

                GameObject cubo = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(cubo.GetComponent<BoxCollider>());
                cubo.name = "Voxel_" + fila + "_" + col;
                cubo.transform.SetParent(padre.transform);
                // Centrado: la columna del medio queda en x=0 y la fila del medio en y=0
                cubo.transform.localPosition = new Vector3(
                    col - (ancho - 1) * 0.5f,
                    (alto - 1) * 0.5f - fila,
                    0f);

                Material mat = matRojo;
                if (c == 'O') mat = matContorno;
                else if (c == 'H') mat = matBrillo;
                else if (c == 'M') mat = matMedio;
                cubo.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
        }

        padre.transform.localScale = Vector3.one * escala;
        return padre;
    }

    // ============================================================
    // ESCENA DEMO: corazon sprite flotando/girando/latiendo
    // ============================================================
    [MenuItem("Herramientas/Crear Escena Corazon Juego")]
    public static void CrearJuego()
    {
        ConfigurarSprite(RutaCorazon, FilterMode.Point);
        ConfigurarSprite(RutaSombra, FilterMode.Bilinear);

        var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        ConfigurarCamara(perspectiva: false);

        GameObject sombra = CrearSprite("Sombra", RutaSombra, new Vector3(0f, -1.2f, 0f), 1.4f);
        GameObject corazon = CrearSprite("Corazon", RutaCorazon, Vector3.zero, 1f);
        corazon.GetComponent<SpriteRenderer>().sortingOrder = 1;

        var mov = corazon.AddComponent<CorazonMovimiento>();
        mov.sombra = sombra.transform;

        GuardarEscena(escena, EscenaJuego);
        Debug.Log("Escena CorazonJuego lista. Dale PLAY.");
    }

    // ============================================================
    // Utilidades
    // ============================================================
    static void ConfigurarCamara(bool perspectiva)
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        if (perspectiva)
        {
            cam.orthographic = false;
            cam.fieldOfView = 53f; // a 10 unidades abarca lo mismo que ortho size 5
            cam.transform.position = new Vector3(0f, 0f, -10f);
        }
        else
        {
            cam.orthographic = true;
            cam.orthographicSize = 5f;
        }
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.09f, 0.07f, 0.13f);
    }

    static Material ObtenerMaterial(string nombre, Color color)
    {
        string ruta = "Assets/Materials/" + nombre + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null)
        {
            System.IO.Directory.CreateDirectory("Assets/Materials");
            m = new Material(Shader.Find("Standard"));
            m.color = color;
            AssetDatabase.CreateAsset(m, ruta);
        }
        return m;
    }

    static GameObject CrearSprite(string nombre, string ruta, Vector3 posicion, float escala)
    {
        GameObject go = new GameObject(nombre);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
        go.transform.position = posicion;
        go.transform.localScale = Vector3.one * escala;
        return go;
    }

    static void CrearEtiqueta(string texto, Vector3 posicion)
    {
        GameObject go = new GameObject("Etiqueta " + texto);
        var tm = go.AddComponent<TextMesh>();
        tm.text = texto;
        tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.GetComponent<MeshRenderer>().material = tm.font.material;
        tm.fontSize = 48;
        tm.characterSize = 0.12f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = new Color(1f, 0.95f, 0.8f);
        go.transform.position = posicion;
    }

    static void GuardarEscena(UnityEngine.SceneManagement.Scene escena, string ruta)
    {
        System.IO.Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(escena, ruta);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(EscenaTransformaciones, true),
            new EditorBuildSettingsScene(EscenaJuego, true)
        };
        AssetDatabase.SaveAssets();
        System.IO.File.WriteAllText(MarcadorVersion, VersionActual);
    }

    static void ConfigurarSprite(string ruta, FilterMode filtro)
    {
        TextureImporter imp = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (imp == null)
        {
            Debug.LogError("No se encontro la imagen: " + ruta);
            return;
        }
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.filterMode = filtro;
        imp.alphaIsTransparency = true;
        imp.SaveAndReimport();
    }
}
