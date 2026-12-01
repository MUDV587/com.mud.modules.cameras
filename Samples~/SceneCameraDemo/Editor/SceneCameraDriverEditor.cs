
using UnityEditor;
using UnityEngine;
using MUD.Modules.Cameras;

[CustomEditor(typeof(SceneCameraDriver))]
public class SceneCameraDriverEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var sceneCamera = (SceneCameraDriver)target;

        serializedObject.Update();

        EditorGUILayout.LabelField("Camera Mode", EditorStyles.boldLabel);

        var orthographicModeProperty = serializedObject.FindProperty("_orthographicMode");
        var newMode = EditorGUILayout.Toggle("Orthographic Mode", orthographicModeProperty.boolValue);
        if (newMode != orthographicModeProperty.boolValue)
        {
            orthographicModeProperty.boolValue = newMode;
            serializedObject.ApplyModifiedProperties();

            EditorUtility.SetDirty(sceneCamera);

            sceneCamera.SetOrthographicMode(newMode);
        }

        if (GUILayout.Button("Reset to Defaults"))
        {
            sceneCamera.RestoreDefaults();
        }

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Context", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("_context"), true);

        EditorGUILayout.Space();

        EditorGUILayout.LabelField("Controllers", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("_perspective"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("_orthographic"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("_focus"), true);

        serializedObject.ApplyModifiedProperties();
    }
}
