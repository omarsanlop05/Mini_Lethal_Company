// Colocar en: Assets/Editor/PrepararObjetosRuidosos.cs
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Añade Rigidbody + NoiseProp a todos los "Barril_Ruido" y "Caja_Ruido" de la escena abierta
/// (los que genera el mapa en la zona 3), para que hagan ruido al caer o chocar.
/// Hay que volver a ejecutarlo si regeneras el mapa.
/// </summary>
public static class PrepararObjetosRuidosos
{
    [MenuItem("Tools/Preparar objetos ruidosos (Zona 3)")]
    static void Prepare()
    {
        int count = 0;

        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            bool barrel = t.name.StartsWith("Barril_Ruido");
            bool crate = t.name.StartsWith("Caja_Ruido");
            if (!barrel && !crate) continue;

            var rb = t.GetComponent<Rigidbody>();
            if (rb == null) rb = Undo.AddComponent<Rigidbody>(t.gameObject);
            rb.mass = barrel ? 4f : 2f;

            var prop = t.GetComponent<NoiseProp>();
            if (prop == null) prop = Undo.AddComponent<NoiseProp>(t.gameObject);
            prop.baseLoudness = barrel ? 14f : 10f;

            EditorUtility.SetDirty(t.gameObject);
            count++;
        }

        EditorSceneManager.MarkAllScenesDirty();
        Debug.Log("Objetos ruidosos preparados: " + count + ". Guarda la escena (Ctrl+S).");
    }
}
