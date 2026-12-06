using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class SelectObjectsByMaterial : EditorWindow
{
    private Material targetMaterial;

    [MenuItem("Tools/Select Objects By Material")]
    public static void ShowWindow()
    {
        GetWindow<SelectObjectsByMaterial>("Select By Material");
    }

    private void OnGUI()
    {
        GUILayout.Label("Select objects using a material", EditorStyles.boldLabel);

        targetMaterial = (Material)EditorGUILayout.ObjectField(
            "Material",
            targetMaterial,
            typeof(Material),
            false
        );

        if (GUILayout.Button("Select Objects"))
        {
            SelectObjects();
        }
    }

    private void SelectObjects()
    {
        if (targetMaterial == null)
        {
            Debug.LogWarning("Nejdřív vyber materiál.");
            return;
        }

        List<GameObject> matchingObjects = new List<GameObject>();

        Renderer[] renderers = FindObjectsByType<Renderer>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (Renderer renderer in renderers)
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material == targetMaterial)
                {
                    matchingObjects.Add(renderer.gameObject);
                    break;
                }
            }
        }

        Selection.objects = matchingObjects.ToArray();

        Debug.Log($"Vybráno objektů: {matchingObjects.Count}");
    }
}