// Colocar en: Assets/Editor/MapaEnemigosGenerator.cs
// Uso: menú  Tools > Generar Mapa de Enemigos
// Unity 6 (URP). Escala: 1 unidad = 1 metro.
//
// v2:
//  - Cada zona tiene su PROPIO NavMeshSurface (y su propio asset NavMeshData),
//    limitado al volumen de la zona. Entre zonas y en el hub no hay NavMesh,
//    por lo que un agente no puede cruzar de una zona a otra.
//  - Todas las zonas tienen un grupo de waypoints de patrulla (Waypoints_<Enemigo>).

using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

public static class MapaEnemigosGenerator
{
    const string SceneFolder = "Assets/Scenes";
    const string ScenePath = "Assets/Scenes/MapaEnemigos.unity";
    const string MatFolder = "Assets/Scenes/MapaEnemigos_Materiales";
    const string NavFolder = "Assets/Scenes/MapaEnemigos_NavMesh";

    const float GroundSize = 320f;   // lado del suelo
    const float ZoneRadius = 95f;    // distancia de cada zona al centro
    const float ZoneSize = 70f;      // lado de cada zona
    const float WallH = 3.5f;

    static Dictionary<string, Material> matCache;
    static System.Random rng;
    static List<Transform> zones;

    // ───────────────────────── ENTRADA ─────────────────────────

    [MenuItem("Tools/Generar Mapa de Enemigos")]
    public static void Generate()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EnsureFolder(SceneFolder);
        EnsureFolder(MatFolder);
        EnsureFolder(NavFolder);

        matCache = new Dictionary<string, Material>();
        zones = new List<Transform>();
        rng = new System.Random(12345); // semilla fija: mismo mapa siempre

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var root = new GameObject("MAPA").transform;

        BuildGround(root);
        BuildHub(root);

        // Zonas en pentágono alrededor del hub
        BuildAcechador(CreateZone(root, "ZONA_1_Acechador", 0, new Color(0.30f, 0.50f, 0.28f)));
        BuildManiqui(CreateZone(root, "ZONA_2_Maniqui", 1, new Color(0.45f, 0.50f, 0.60f)));
        BuildCiego(CreateZone(root, "ZONA_3_DepredadorCiego", 2, new Color(0.65f, 0.58f, 0.38f)));
        BuildCentinela(CreateZone(root, "ZONA_4_Centinela", 3, new Color(0.60f, 0.35f, 0.32f)));
        BuildSordo(CreateZone(root, "ZONA_5_PerseguidorSordo", 4, new Color(0.48f, 0.38f, 0.58f)));

        SetupLightAndCamera();

        // Un NavMesh independiente por zona (después de crear toda la geometría)
        bool navOk = BakeZoneNavMeshes();
        if (navOk) ValidatePoints(root);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Mapa de enemigos generado en " + ScenePath);
    }

    // ───────────────────────── BASE ─────────────────────────

    static void BuildGround(Transform root)
    {
        var g = new GameObject("Terreno").transform;
        g.SetParent(root, false);

        // Suelo plano: la cara superior queda exactamente en y = 0
        Prim(PrimitiveType.Cube, "Suelo", g, 0, -1f, 0,
            new Vector3(GroundSize, 1f, GroundSize), Mat("Suelo", new Color(0.36f, 0.46f, 0.30f)));

        float h = GroundSize / 2f;
        var m = Mat("Limite", new Color(0.3f, 0.3f, 0.33f));
        Prim(PrimitiveType.Cube, "Limite_N", g, 0, 0, h, new Vector3(GroundSize + 4, 6, 2), m);
        Prim(PrimitiveType.Cube, "Limite_S", g, 0, 0, -h, new Vector3(GroundSize + 4, 6, 2), m);
        Prim(PrimitiveType.Cube, "Limite_E", g, h, 0, 0, new Vector3(2, 6, GroundSize + 4), m);
        Prim(PrimitiveType.Cube, "Limite_O", g, -h, 0, 0, new Vector3(2, 6, GroundSize + 4), m);
    }

    static void BuildHub(Transform root)
    {
        var hub = new GameObject("HUB_Inicio").transform;
        hub.SetParent(root, false);

        Prim(PrimitiveType.Cylinder, "Parche_Hub", hub, 0, 0, 0,
            new Vector3(30f, 0.01f, 30f), Mat("Parche_Hub", new Color(0.5f, 0.5f, 0.5f)), false);

        // Spawn del jugador
        Marker(hub, "PlayerSpawn", 0, 0, "sv_label_6");

        // Algo de utilería para el área segura
        var crate = Mat("Caja", new Color(0.6f, 0.45f, 0.25f));
        Prim(PrimitiveType.Cube, "Caja_Hub_1", hub, 6, 0, 5, new Vector3(1.2f, 1.2f, 1.2f), crate, true, 20);
        Prim(PrimitiveType.Cube, "Caja_Hub_2", hub, -7, 0, -4, new Vector3(1.2f, 1.2f, 1.2f), crate, true, -15);
        Prim(PrimitiveType.Cube, "Caja_Hub_3", hub, -5, 0, 7, new Vector3(1.0f, 1.0f, 1.0f), crate, true, 40);
    }

    static Transform CreateZone(Transform root, string name, int index, Color patchColor)
    {
        float ang = (90f + 72f * index) * Mathf.Deg2Rad;
        var z = new GameObject(name).transform;
        z.SetParent(root, false);
        z.position = new Vector3(Mathf.Cos(ang) * ZoneRadius, 0, Mathf.Sin(ang) * ZoneRadius);

        // Parche de color sin collider para identificar la zona
        Prim(PrimitiveType.Cube, "Parche_Zona", z, 0, 0, 0,
            new Vector3(ZoneSize, 0.02f, ZoneSize), Mat("Parche_" + name, patchColor), false);

        zones.Add(z);
        return z;
    }

    // ───────────────────── ZONA 1: ACECHADOR ─────────────────────
    // Bosque abierto con árboles y rocas: muchas coberturas para que se acerque
    // por la espalda, con lugares donde rodear al jugador.

    static void BuildAcechador(Transform z)
    {
        House(z, "Casa_1", -26, 26, 8, 5, 8, 15);
        House(z, "Casa_2", 26, -26, 8, 5, 8, -20);

        // Ruta de patrulla (bucle alrededor del bosque)
        var route = new[]
        {
            new Vector2(-20, -20), new Vector2(0, -24), new Vector2(22, -12), new Vector2(24, 12),
            new Vector2(8, 24), new Vector2(-14, 14), new Vector2(-26, 0)
        };
        Waypoints(z, "Acechador", route);

        // Zonas a evitar al colocar vegetación: x, z, radio
        var avoid = new List<Vector3> { new Vector3(-26, 26, 8), new Vector3(26, -26, 8), new Vector3(0, 0, 4) };
        AddAvoid(avoid, route, 4f);

        foreach (var p in Scatter(26, 31, 7f, avoid))
            Tree(z, p.x, p.y);

        var rock = Mat("Roca", new Color(0.4f, 0.4f, 0.4f));
        foreach (var p in Scatter(8, 30, 9f, avoid))
            Prim(PrimitiveType.Cube, "Roca", z, p.x, 0, p.y,
                new Vector3(R(1.8f, 3f), R(1.2f, 2f), R(1.8f, 3f)), rock, true, R(0, 180));

        Marker(z, "EnemySpawn_Acechador", 0, 0, "sv_label_1");
    }

    // ───────────────────── ZONA 2: MANIQUÍ ─────────────────────
    // Corredor en serpentina con esquinas (para perder el rastro), cuellos de
    // botella estrechos (para manipular su posición) y exterior abierto.

    static void BuildManiqui(Transform z)
    {
        var wall = Mat("Muro", new Color(0.55f, 0.55f, 0.58f));
        float[] zs = { -15, -9, -3, 3, 9, 15 };

        for (int k = 0; k < zs.Length; k++)
        {
            bool even = k % 2 == 0;
            // pares: de x=-24 a 14 (hueco a la derecha); impares: de x=-14 a 24 (hueco a la izquierda)
            float cx = even ? -5f : 5f;
            Prim(PrimitiveType.Cube, "Serpentina_" + k, z, cx, 0, zs[k],
                new Vector3(38, WallH, 1), wall);
        }
        // Muros de cierre laterales (entrada: sur-derecha, salida: norte-izquierda)
        Prim(PrimitiveType.Cube, "Cierre_E", z, 25, 0, 0, new Vector3(1, WallH, 31), wall);
        Prim(PrimitiveType.Cube, "Cierre_O", z, -25, 0, 0, new Vector3(1, WallH, 31), wall);

        // Cuello de botella estrecho a la entrada (1.6 m) y a la salida
        Prim(PrimitiveType.Cube, "Boquete_Entrada_A", z, 17.2f, 0, -25, new Vector3(4, WallH, 2), wall);
        Prim(PrimitiveType.Cube, "Boquete_Entrada_B", z, 22.8f, 0, -25, new Vector3(4, WallH, 2), wall);
        Prim(PrimitiveType.Cube, "Boquete_Salida_A", z, -17.2f, 0, 25, new Vector3(4, WallH, 2), wall);
        Prim(PrimitiveType.Cube, "Boquete_Salida_B", z, -22.8f, 0, 25, new Vector3(4, WallH, 2), wall);

        // Exterior: casas inaccesibles y pilares sueltos
        House(z, "Casa_1", -27, -28, 7, 4.5f, 7, 0);
        House(z, "Casa_2", 27, 28, 7, 4.5f, 7, 180);
        var pil = Mat("Pilar", new Color(0.5f, 0.5f, 0.52f));
        Prim(PrimitiveType.Cube, "Pilar_1", z, 0, 0, -28, new Vector3(1.5f, WallH, 1.5f), pil);
        Prim(PrimitiveType.Cube, "Pilar_2", z, -8, 0, 29, new Vector3(1.5f, WallH, 1.5f), pil);
        Prim(PrimitiveType.Cube, "Pilar_3", z, 30, 0, 6, new Vector3(1.5f, WallH, 1.5f), pil);
        Prim(PrimitiveType.Cube, "Pilar_4", z, -31, 0, 4, new Vector3(1.5f, WallH, 1.5f), pil);

        // Ruta de patrulla: entra por el boquete sur, recorre toda la serpentina
        // y sale por el boquete norte. El último -> primer waypoint (cierre del
        // bucle) lo resuelve el NavMesh rodeando el exterior.
        Waypoints(z, "Maniqui", new[]
        {
            new Vector2(20, -30), new Vector2(20, -20), new Vector2(20, -12), new Vector2(-19, -12),
            new Vector2(-19, -6), new Vector2(19, -6), new Vector2(19, 0), new Vector2(-19, 0),
            new Vector2(-19, 6), new Vector2(19, 6), new Vector2(19, 12), new Vector2(-19, 12),
            new Vector2(-19, 20), new Vector2(-20, 30)
        });

        Marker(z, "EnemySpawn_Maniqui", 0, 0, "sv_label_2");
    }

    // ───────────────────── ZONA 3: DEPREDADOR CIEGO ─────────────────────
    // Campo abierto con barriles y cajas (ruido al caerse / moverse) y dos
    // refugios elevados que el enemigo no puede trepar.

    static void BuildCiego(Transform z)
    {
        Refuge(z, "Refugio_Alto_1", -18, -18, 0);
        Refuge(z, "Refugio_Alto_2", 20, 20, 180);
        House(z, "Casa_1", -24, 24, 8, 5, 8, 90);

        // Puntos de deambulación (el estado Pasivo se mueve de forma errática)
        var route = new[]
        {
            new Vector2(-26, 2), new Vector2(-10, -8), new Vector2(8, -4), new Vector2(26, -6),
            new Vector2(14, -26), new Vector2(-8, -28), new Vector2(-6, 16), new Vector2(8, 28)
        };
        Waypoints(z, "DepredadorCiego", route);

        var avoid = new List<Vector3>
        {
            new Vector3(-18, -18, 7), new Vector3(20, 20, 7), new Vector3(-24, 24, 8), new Vector3(0, 0, 4)
        };
        AddAvoid(avoid, route, 2.5f);

        var barrel = Mat("Barril", new Color(0.2f, 0.35f, 0.6f));
        foreach (var p in Scatter(14, 31, 6f, avoid))
            Prim(PrimitiveType.Cylinder, "Barril_Ruido", z, p.x, 0, p.y,
                new Vector3(0.6f, 0.55f, 0.6f), barrel);

        var crate = Mat("Caja", new Color(0.6f, 0.45f, 0.25f));
        foreach (var p in Scatter(8, 31, 6f, avoid))
            Prim(PrimitiveType.Cube, "Caja_Ruido", z, p.x, 0, p.y,
                new Vector3(0.6f, 0.6f, 0.6f), crate, true, R(0, 90));

        Marker(z, "EnemySpawn_DepredadorCiego", 0, 0, "sv_label_3");
    }

    static void Refuge(Transform parent, string name, float x, float zz, float yRot)
    {
        var r = new GameObject(name).transform;
        r.SetParent(parent, false);
        r.localPosition = new Vector3(x, 0, zz);
        r.localRotation = Quaternion.Euler(0, yRot, 0);

        var plat = Mat("Plataforma", new Color(0.4f, 0.4f, 0.46f));
        var crate = Mat("Caja", new Color(0.6f, 0.45f, 0.25f));

        // Plataforma a 1.4 m con un escalón de caja a 0.7 m (se sube saltando)
        Prim(PrimitiveType.Cube, "Plataforma", r, 0, 0, 0, new Vector3(6, 1.4f, 6), plat);
        Prim(PrimitiveType.Cube, "Escalon_Caja", r, 3.75f, 0, 0, new Vector3(1.5f, 0.7f, 1.5f), crate);
    }

    // ───────────────────── ZONA 4: CENTINELA ─────────────────────
    // Bucle de patrulla amplio, coberturas bajas (escuchar el clic y cubrirse),
    // pilares para romper línea de tiro. Colinda con la zona 5 (fuego cruzado).

    static void BuildCentinela(Transform z)
    {
        Waypoints(z, "Centinela", new[]
        {
            new Vector2(22, 22), new Vector2(0, 22), new Vector2(-22, 22), new Vector2(-22, 0),
            new Vector2(-22, -22), new Vector2(0, -22), new Vector2(22, -22), new Vector2(22, 0)
        });

        var cover = Mat("Cobertura", new Color(0.45f, 0.45f, 0.4f));
        // x, z, rotación Y
        float[,] c =
        {
            {-12, -9, 0}, {-5, 11, 90}, {9, -13, 30}, {13, 8, 0}, {0, -2, 90},
            {-14, 14, 45}, {15, -4, 90}, {-2, 5, 0}, {26, 10, 0}, {-27, -10, 90},
            {6, 28, 0}, {-8, -28, 90}
        };
        for (int i = 0; i < c.GetLength(0); i++)
            Prim(PrimitiveType.Cube, "Cobertura_" + i, z, c[i, 0], 0, c[i, 1],
                new Vector3(4f, 1.6f, 0.7f), cover, true, c[i, 2]);

        var pil = Mat("Pilar", new Color(0.5f, 0.5f, 0.52f));
        float[,] p = { {-8, -3}, {8, 0}, {-3, 16}, {4, -17}, {-17, 6}, {17, 16} };
        for (int i = 0; i < p.GetLength(0); i++)
            Prim(PrimitiveType.Cube, "Pilar_" + i, z, p[i, 0], 0, p[i, 1],
                new Vector3(1.2f, WallH, 1.2f), pil);

        House(z, "Casa_1", -30, 30, 7, 4.5f, 7, 0);
        House(z, "Casa_2", 30, -30, 7, 4.5f, 7, 0);

        Marker(z, "EnemySpawn_Centinela", 0, 22, "sv_label_4");
    }

    // ───────────────────── ZONA 5: PERSEGUIDOR SORDO ─────────────────────
    // Pasillo recto largo (para que acelere), campo de slalom y bloque grande
    // para rodear (romper línea de visión, bucle de kiteo).

    static void BuildSordo(Transform z)
    {
        var wall = Mat("Muro", new Color(0.55f, 0.55f, 0.58f));

        // Carril recto: 60 m de largo, ~9 m de ancho, abierto por ambos extremos
        Prim(PrimitiveType.Cube, "Carril_Muro_Sur", z, 0, 0, 13, new Vector3(60, WallH, 1), wall);
        Prim(PrimitiveType.Cube, "Carril_Muro_Norte", z, 0, 0, 23, new Vector3(60, WallH, 1), wall);

        // Slalom de bloques alternados
        var blk = Mat("Bloque", new Color(0.5f, 0.45f, 0.52f));
        for (int i = 0; i < 8; i++)
        {
            float x = -24 + i * 7f;
            float zz = -6 + (i % 2 == 0 ? 3.5f : -3.5f);
            Prim(PrimitiveType.Cube, "Slalom_" + i, z, x, 0, zz, new Vector3(2.5f, WallH, 2.5f), blk);
        }

        // Bloque grande para rodear
        Prim(PrimitiveType.Cube, "Bloque_Circuito", z, 0, 0, -26, new Vector3(12, WallH, 12), blk);

        House(z, "Casa_1", -27, -27, 7, 4.5f, 7, 0);
        House(z, "Casa_2", 28, -24, 7, 4.5f, 7, 0);

        // Ruta de patrulla: recorre el carril recto y regresa por el borde exterior
        Waypoints(z, "PerseguidorSordo", new[]
        {
            new Vector2(-28, 18), new Vector2(28, 18), new Vector2(32, 18),
            new Vector2(32, -14), new Vector2(-32, -14), new Vector2(-32, 18)
        });

        Marker(z, "EnemySpawn_PerseguidorSordo", -28, 18, "sv_label_5");
    }

    // ───────────────────── PROPS ─────────────────────

    static void House(Transform parent, string name, float x, float zz, float w, float h, float d, float yRot)
    {
        var r = new GameObject(name).transform;
        r.SetParent(parent, false);
        r.localPosition = new Vector3(x, 0, zz);
        r.localRotation = Quaternion.Euler(0, yRot, 0);

        // Cuerpo macizo: no se puede entrar
        Prim(PrimitiveType.Cube, "Cuerpo", r, 0, 0, 0, new Vector3(w, h, d), Mat("Casa", new Color(0.75f, 0.70f, 0.60f)));
        Prim(PrimitiveType.Cube, "Techo", r, 0, h, 0, new Vector3(w + 1f, 0.5f, d + 1f), Mat("Techo", new Color(0.5f, 0.25f, 0.2f)));
        Prim(PrimitiveType.Cube, "Puerta_Falsa", r, 0, 0, d / 2f, new Vector3(1.6f, 2.4f, 0.1f), Mat("Puerta", new Color(0.2f, 0.12f, 0.08f)), false);
    }

    static void Tree(Transform parent, float x, float zz)
    {
        Prim(PrimitiveType.Cylinder, "Arbol_Tronco", parent, x, 0, zz, new Vector3(0.5f, 2f, 0.5f), Mat("Tronco", new Color(0.35f, 0.22f, 0.12f)));
        Prim(PrimitiveType.Sphere, "Arbol_Copa", parent, x, 3.2f, zz, new Vector3(3.5f, 3.5f, 3.5f), Mat("Hojas", new Color(0.15f, 0.38f, 0.15f)), false);
    }

    // ───────────────────── WAYPOINTS ─────────────────────

    // Crea el grupo "Waypoints_<enemigo>" con hijos WP_00, WP_01... en orden de patrulla.
    // Coordenadas locales a la zona (x, z).
    static Transform Waypoints(Transform zone, string enemyName, Vector2[] points)
    {
        var group = new GameObject("Waypoints_" + enemyName).transform;
        group.SetParent(zone, false);
        for (int i = 0; i < points.Length; i++)
            Marker(group, "WP_" + i.ToString("00"), points[i].x, points[i].y, "sv_icon_dot3_pix16_gizmo");
        return group;
    }

    static void AddAvoid(List<Vector3> avoid, Vector2[] points, float radius)
    {
        foreach (var p in points) avoid.Add(new Vector3(p.x, p.y, radius));
    }

    // ───────────────────── NAVMESH POR ZONA ─────────────────────

    static bool BakeZoneNavMeshes()
    {
        var surfaceType = System.Type.GetType("Unity.AI.Navigation.NavMeshSurface, Unity.AI.Navigation");
        if (surfaceType == null)
        {
            Debug.LogWarning("Paquete 'AI Navigation' no encontrado. Instálalo desde Package Manager " +
                             "(com.unity.ai.navigation) y vuelve a ejecutar Tools > Generar Mapa de Enemigos.");
            return false;
        }

        foreach (var zone in zones)
        {
            var go = new GameObject("NavMesh_" + zone.name);
            go.transform.SetParent(zone, false);

            var surface = go.AddComponent(surfaceType);

            // Solo recoge la geometría que cae dentro del volumen de ESTA zona.
            // Se usan los colliders (no los meshes), así los parches y copas decorativas no cuentan.
            SetMember(surface, "collectObjects", "Volume");
            SetMember(surface, "useGeometry", "PhysicsColliders");
            SetMember(surface, "center", new Vector3(0, 2f, 0));
            SetMember(surface, "size", new Vector3(ZoneSize, 10f, ZoneSize));

            var build = surfaceType.GetMethod("BuildNavMesh");
            if (build != null) build.Invoke(surface, null);

            // Guardar el NavMeshData como asset propio de la zona
            try
            {
                var prop = surfaceType.GetProperty("navMeshData");
                var data = prop != null ? prop.GetValue(surface) as Object : null;
                if (data != null && !AssetDatabase.Contains(data))
                {
                    string path = NavFolder + "/NavMesh_" + zone.name + ".asset";
                    AssetDatabase.DeleteAsset(path);
                    AssetDatabase.CreateAsset(data, path);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("No se pudo guardar el NavMeshData de " + zone.name + ": " + e.Message);
            }
        }
        return true;
    }

    // Comprueba que spawns y waypoints quedaron sobre el NavMesh de su zona
    static void ValidatePoints(Transform root)
    {
        int total = 0, bad = 0;
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            if (!(t.name.StartsWith("WP_") || t.name.StartsWith("EnemySpawn_"))) continue;
            total++;
            if (!NavMesh.SamplePosition(t.position, out _, 1.5f, NavMesh.AllAreas))
            {
                bad++;
                Debug.LogWarning("Punto fuera del NavMesh: " + t.parent.name + "/" + t.name, t);
            }
        }
        Debug.Log("Validación NavMesh: " + (total - bad) + "/" + total + " puntos (spawns + waypoints) sobre el NavMesh.");
    }

    static bool SetMember(object obj, string name, object value)
    {
        var type = obj.GetType();
        var p = type.GetProperty(name);
        if (p != null && p.CanWrite)
        {
            p.SetValue(obj, Coerce(p.PropertyType, value));
            return true;
        }
        var f = type.GetField(name);
        if (f != null)
        {
            f.SetValue(obj, Coerce(f.FieldType, value));
            return true;
        }
        Debug.LogWarning("NavMeshSurface: no se encontró el miembro '" + name + "'.");
        return false;
    }

    static object Coerce(System.Type t, object v)
    {
        if (t.IsEnum && v is string s) return System.Enum.Parse(t, s);
        return v;
    }

    // ───────────────────── UTILIDADES ─────────────────────

    // Crea una primitiva con la base en baseY (local al padre)
    static GameObject Prim(PrimitiveType t, string name, Transform parent, float x, float baseY, float z,
        Vector3 scale, Material mat, bool collider = true, float yRot = 0f)
    {
        var go = GameObject.CreatePrimitive(t);
        go.name = name;
        go.transform.SetParent(parent, false);

        float height = (t == PrimitiveType.Cylinder || t == PrimitiveType.Capsule) ? scale.y * 2f : scale.y;
        go.transform.localPosition = new Vector3(x, baseY + height / 2f, z);
        go.transform.localRotation = Quaternion.Euler(0, yRot, 0);
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;

        if (!collider)
        {
            var c = go.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
        }
        return go;
    }

    // Objeto vacío con icono visible en la Scene view
    static GameObject Marker(Transform parent, string name, float x, float zz, string iconName)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(x, 0, zz);
        try
        {
            var icon = EditorGUIUtility.IconContent(iconName).image as Texture2D;
            if (icon != null) EditorGUIUtility.SetIconForObject(go, icon);
        }
        catch { /* el icono es opcional */ }
        return go;
    }

    static Material Mat(string name, Color color)
    {
        if (matCache.TryGetValue(name, out var cached)) return cached;

        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");

        var m = new Material(sh) { name = name };
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);

        string path = MatFolder + "/" + name + ".mat";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(m, path);
        matCache[name] = m;
        return m;
    }

    // avoid: (x, z, radio). Devuelve puntos (x, z) separados al menos minDist entre sí.
    static List<Vector2> Scatter(int count, float half, float minDist, List<Vector3> avoid)
    {
        var pts = new List<Vector2>();
        int tries = 0;
        while (pts.Count < count && tries < 8000)
        {
            tries++;
            var p = new Vector2(R(-half, half), R(-half, half));
            bool ok = true;
            foreach (var a in avoid)
                if (Vector2.Distance(new Vector2(a.x, a.y), p) < a.z) { ok = false; break; }
            if (ok)
                foreach (var q in pts)
                    if (Vector2.Distance(q, p) < minDist) { ok = false; break; }
            if (ok) pts.Add(p);
        }
        return pts;
    }

    static float R(float a, float b) { return a + (float)rng.NextDouble() * (b - a); }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
        string leaf = System.IO.Path.GetFileName(path);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, leaf);
    }

    static void SetupLightAndCamera()
    {
        var light = Object.FindFirstObjectByType<Light>();
        if (light != null) light.transform.rotation = Quaternion.Euler(50, -30, 0);

        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0, 1.7f, 0);
            cam.transform.rotation = Quaternion.identity;
        }
    }
}