#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using AetherDuel.View.UI;

public class AAA_UIGenerator : MonoBehaviour
{
    [MenuItem("AetherDuel/Tools/Generate AAA UI Assets")]
    public static void GenerateAssets()
    {
        CreateFolder("Assets/_Project/Resources/Prefabs/UI");
        CreateHealthBarPrefab();
        Debug.Log("<color=green>AAA UI Assets Generated Successfully!</color>");
    }

    private static void CreateFolder(string path)
    {
        if (!System.IO.Directory.Exists(path))
            System.IO.Directory.CreateDirectory(path);
    }

    private static void CreateHealthBarPrefab()
    {
        // 1. Root
        GameObject root = new GameObject("AAA_HealthBar");
        RectTransform rootRT = root.AddComponent<RectTransform>();
        rootRT.sizeDelta = new Vector2(100, 15); // Tamaño compacto y elegante

        // Componente lógico
        var script = root.AddComponent<HealthBarView>();

        // 2. Background (Borde oscuro/Sombra)
        GameObject bg = CreateUIObject("Background", root, new Color(0.1f, 0.1f, 0.1f, 1f));
        bg.GetComponent<RectTransform>().anchorMin = Vector2.zero;
        bg.GetComponent<RectTransform>().anchorMax = Vector2.one;
        bg.GetComponent<RectTransform>().offsetMin = new Vector2(-2, -2); // Borde externo
        bg.GetComponent<RectTransform>().offsetMax = new Vector2(2, 2);

        // 3. Slot (El hueco vacío gris oscuro)
        GameObject slot = CreateUIObject("Slot", root, new Color(0.2f, 0.2f, 0.2f, 1f));
        Stretch(slot);

        // 4. Ghost Bar (Blanca/Amarilla pálida)
        GameObject ghost = CreateUIObject("GhostBar", root, new Color(1f, 0.9f, 0.6f, 0.8f));
        Stretch(ghost);
        Image ghostImg = ghost.GetComponent<Image>();
        ghostImg.type = Image.Type.Filled;
        ghostImg.fillMethod = Image.FillMethod.Horizontal;

        // 5. Fill Bar (Gradiente Rojo/Rosa moderno)
        GameObject fill = CreateUIObject("FillBar", root, new Color(1f, 0.3f, 0.3f, 1f)); // Rojo salmón moderno
        Stretch(fill);
        Image fillImg = fill.GetComponent<Image>();
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;

        // Asignar referencias
        // Usamos SerializedObject para asignar campos privados en Editor time
        SerializedObject so = new SerializedObject(script);
        so.FindProperty("_fillImage").objectReferenceValue = fillImg;
        so.FindProperty("_ghostImage").objectReferenceValue = ghostImg;
        so.ApplyModifiedProperties();

        // 6. Convertir a Prefab
        string path = "Assets/_Project/Resources/Prefabs/UI/AAA_HealthBar.prefab";
        PrefabUtility.SaveAsPrefabAsset(root, path);
        
        // Limpiar escena
        DestroyImmediate(root);
    }

    private static GameObject CreateUIObject(string name, GameObject parent, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent.transform);
        Image img = go.AddComponent<Image>();
        img.color = color;
        // Usamos el sprite por defecto de Unity (UISprite) si no hay otro
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        return go;
    }

    private static void Stretch(GameObject go)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        if (rt == null) rt = go.AddComponent<RectTransform>();
        
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero; // Llenar padre
    }
}
#endif