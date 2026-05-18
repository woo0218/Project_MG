using System.Collections.Generic;
using UnityEngine;

public class FunnyKartBuilder : MonoBehaviour
{
    public string selectedColor = "red";

    public void BuildBathtubKart()
    {
        ClearChildren();

        Material bodyMaterial = CreateMaterial("FunnyKart_Body", new Color(0.88f, 0.02f, 0f));
        Material interiorMaterial = CreateMaterial("FunnyKart_Interior", new Color(0.92f, 0.92f, 0.86f));
        Material metalMaterial = CreateMaterial("FunnyKart_Metal", new Color(0.62f, 0.62f, 0.66f));
        Material rubberMaterial = CreateMaterial("FunnyKart_Rubber", new Color(0.025f, 0.025f, 0.025f));
        Material sillyMaterial = CreateMaterial("FunnyKart_Silly", new Color(1f, 0.86f, 0.05f));

        List<Renderer> colorTargets = new List<Renderer>();
        colorTargets.Add(CreatePart("TubBody", PrimitiveType.Cube, new Vector3(0f, 0.55f, 0f), new Vector3(4.8f, 0.9f, 7.2f), bodyMaterial));
        CreatePart("TubInterior", PrimitiveType.Cube, new Vector3(0f, 1.08f, 0.15f), new Vector3(3.55f, 0.28f, 5.65f), interiorMaterial);
        colorTargets.Add(CreatePart("FrontLip", PrimitiveType.Cube, new Vector3(0f, 1.25f, 3.75f), new Vector3(5.2f, 0.42f, 0.5f), bodyMaterial));
        colorTargets.Add(CreatePart("RearLip", PrimitiveType.Cube, new Vector3(0f, 1.25f, -3.75f), new Vector3(5.2f, 0.42f, 0.5f), bodyMaterial));
        colorTargets.Add(CreatePart("LeftLip", PrimitiveType.Cube, new Vector3(-2.65f, 1.22f, 0f), new Vector3(0.5f, 0.4f, 7.0f), bodyMaterial));
        colorTargets.Add(CreatePart("RightLip", PrimitiveType.Cube, new Vector3(2.65f, 1.22f, 0f), new Vector3(0.5f, 0.4f, 7.0f), bodyMaterial));
        CreatePart("SteeringHandle", PrimitiveType.Cylinder, new Vector3(0f, 1.65f, 2.2f), new Vector3(0.95f, 0.12f, 0.95f), metalMaterial, Quaternion.Euler(90f, 0f, 0f));
        CreatePart("RubberDuckHoodOrnament", PrimitiveType.Sphere, new Vector3(0f, 1.66f, 3.05f), new Vector3(0.85f, 0.55f, 0.85f), sillyMaterial);
        CreatePart("SillyExhaustPipe", PrimitiveType.Cylinder, new Vector3(1.8f, 1.25f, -3.9f), new Vector3(0.28f, 1.2f, 0.28f), metalMaterial, Quaternion.Euler(90f, 0f, 0f));

        CreateWheel("Wheel_FL", new Vector3(-2.85f, 0.42f, 2.35f), rubberMaterial);
        CreateWheel("Wheel_FR", new Vector3(2.85f, 0.42f, 2.35f), rubberMaterial);
        CreateWheel("Wheel_RL", new Vector3(-2.85f, 0.42f, -2.35f), rubberMaterial);
        CreateWheel("Wheel_RR", new Vector3(2.85f, 0.42f, -2.35f), rubberMaterial);

        CarColorSelector selector = GetComponent<CarColorSelector>();
        if (!selector) selector = gameObject.AddComponent<CarColorSelector>();
        selector.selectedColor = selectedColor;
        selector.colorRenderers = colorTargets.ToArray();
        selector.ApplyColor(selectedColor);
    }

    private Renderer CreatePart(string partName, PrimitiveType primitiveType, Vector3 localPosition, Vector3 localScale, Material material)
    {
        return CreatePart(partName, primitiveType, localPosition, localScale, material, Quaternion.identity);
    }

    private Renderer CreatePart(string partName, PrimitiveType primitiveType, Vector3 localPosition, Vector3 localScale, Material material, Quaternion localRotation)
    {
        GameObject part = GameObject.CreatePrimitive(primitiveType);
        part.name = partName;
        part.transform.SetParent(transform);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = localRotation;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider) DestroyImmediateSafe(collider);
        return renderer;
    }

    private void CreateWheel(string wheelName, Vector3 localPosition, Material material)
    {
        CreatePart(wheelName, PrimitiveType.Cylinder, localPosition, new Vector3(0.75f, 0.42f, 0.75f), material, Quaternion.Euler(0f, 0f, 90f));
    }

    private Material CreateMaterial(string materialName, Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.name = materialName;
        material.color = color;
        return material;
    }

    private void ClearChildren()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediateSafe(transform.GetChild(i).gameObject);
        }
    }

    private void DestroyImmediateSafe(Object target)
    {
        if (!target) return;
        if (Application.isPlaying) Destroy(target);
        else DestroyImmediate(target);
    }
}
