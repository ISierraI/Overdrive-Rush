using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TrackGenerator))]
public class TrackGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        TrackGenerator generator = (TrackGenerator)target;

        EditorGUILayout.Space();

        if (GUILayout.Button("Random Shape", GUILayout.Height(28)))
            generator.RandomizeControlPoints();

        if (GUILayout.Button("Random Shape + Generate Track", GUILayout.Height(28)))
            generator.RandomizeAndGenerate();

        EditorGUILayout.Space();

        if (GUILayout.Button("Generate Track"))
            generator.GenerateTrack();

        if (GUILayout.Button("Create Default Control Points"))
            generator.CreateDefaultControlPoints();

        if (GUILayout.Button("Clear Track"))
            generator.ClearTrack();
    }
}