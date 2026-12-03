using System;
using UnityEditor;
using UnityEngine;

public class WeatherSystemPreset : EditorWindow
{
    [SerializeField] private WeatherPreset selectedPreset;
    [SerializeField] private ParticleSystem rainPreview;

    [MenuItem("Tools/Weather Preset Designer")]
    public static void Open()
    {
        GetWindow<WeatherSystemPreset>("Weather Presets");
    }

    private void OnGUI()
    {
        if (GUILayout.Button("Create Waether Preset"))
        {
            selectedPreset = ScriptableObject.CreateInstance<WeatherPreset>();
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/New Weather Preset.asset");


            AssetDatabase.CreateAsset(selectedPreset, path);
            AssetDatabase.SaveAssets();
            Selection.activeObject = selectedPreset;
        }

        selectedPreset = (WeatherPreset)EditorGUILayout.ObjectField(
            "Preset to Edit", selectedPreset, typeof(WeatherPreset), false);

        if (selectedPreset == null)
            return;

        var settings = new SerializedObject(selectedPreset);
        settings.Update();
        EditorGUILayout.PropertyField(settings.FindProperty("dropsPerSecond"));
        EditorGUILayout.PropertyField(settings.FindProperty("rainColour"));
        settings.ApplyModifiedProperties();

        EditorGUILayout.Space();

        rainPreview = (ParticleSystem)EditorGUILayout.ObjectField(
            "Rain Preview", rainPreview, typeof(ParticleSystem), true);

        using (new EditorGUI.DisabledScope(rainPreview == null))
        {
            if (GUILayout.Button(" Apply  to rain preview"))
            {
                Undo.RecordObject(rainPreview, " Apply Waeth preset");

                var emission = rainPreview.emission;
                emission.rateOverTime = selectedPreset.dropsPerSecond;

                var main = rainPreview.main;
                main.startColor = selectedPreset.rainColour;

                Selection.activeObject = rainPreview.gameObject;
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
