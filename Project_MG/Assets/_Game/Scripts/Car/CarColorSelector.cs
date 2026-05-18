using System.Collections.Generic;
using UnityEngine;

public class CarColorSelector : MonoBehaviour
{
    public string selectedColor = "red";
    public Renderer[] colorRenderers;

    private static readonly Dictionary<string, Color> Colors = new Dictionary<string, Color>
    {
        { "red", new Color(0.88f, 0.02f, 0.0f) },
        { "orange", new Color(1.0f, 0.36f, 0.0f) },
        { "yellow", new Color(1.0f, 0.85f, 0.0f) },
        { "green", new Color(0.0f, 0.72f, 0.42f) },
        { "blue", new Color(0.0f, 0.32f, 1.0f) },
        { "navy", new Color(0.0f, 0.08f, 0.28f) },
        { "purple", new Color(0.48f, 0.16f, 0.85f) },
    };

    private void Awake()
    {
        ApplyColor(selectedColor);
    }

    private void OnValidate()
    {
        ApplyColor(selectedColor);
    }

    public void ApplyColor(string colorName)
    {
        if (string.IsNullOrWhiteSpace(colorName)) colorName = "red";
        colorName = colorName.ToLowerInvariant();
        if (!Colors.TryGetValue(colorName, out Color color))
        {
            colorName = "red";
            color = Colors[colorName];
        }

        selectedColor = colorName;
        if (colorRenderers == null) return;

        foreach (Renderer targetRenderer in colorRenderers)
        {
            if (targetRenderer == null) continue;
            Material material = targetRenderer.sharedMaterial;
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                material = new Material(shader);
                material.name = "Runtime_Car_" + colorName;
                targetRenderer.sharedMaterial = material;
            }
            material.color = color;
        }
    }
}
