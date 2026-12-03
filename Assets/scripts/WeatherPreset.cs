using UnityEngine;

public class WeatherPreset : ScriptableObject
{
    [Min(0f)] public float dropsPerSecond = 120f;
    public Color rainColour = Color.white;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
