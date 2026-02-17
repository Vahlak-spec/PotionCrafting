#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(IngredientWayBilder))]
public class IngredientWayBilderEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        
        IngredientWayBilder builder = (IngredientWayBilder)target;
        
        GUILayout.Space(10);
        
        if (GUILayout.Button("Build Way Data", GUILayout.Height(40)))
        {
            builder.Bild();
            Debug.Log("Way data built successfully!");
        }
        
        GUILayout.Space(5);
        
        EditorGUILayout.HelpBox("Click 'Build Way Data' to save curves to ScriptableObject", MessageType.Info);
    }
}
#endif