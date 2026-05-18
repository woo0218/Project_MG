using System.Collections.Generic;
using UnityEngine;

public class HorseCostumeRiderBuilder : MonoBehaviour
{
    public string selectedColor = "red";
    public float visualScale = 0.8f;

    public void Build()
    {
        ClearChildren();

        Material costumeMaterial = CreateMaterial("HorseCostume_Main", new Color(0.88f, 0.02f, 0f));
        Material skinMaterial = CreateMaterial("HorseCostume_Skin", new Color(0.96f, 0.74f, 0.55f));
        Material helmetMaterial = CreateMaterial("HumanRider_Helmet", new Color(0.96f, 0.86f, 0.12f));
        Material shoeMaterial = CreateMaterial("HorseCostume_Shoes", new Color(0.035f, 0.035f, 0.04f));
        Material platformMaterial = CreateMaterial("HorseCostume_Platform", new Color(0.14f, 0.14f, 0.16f));
        Material accentMaterial = CreateMaterial("HumanRider_RaceAccent", new Color(1f, 1f, 1f));
        Material visorMaterial = CreateMaterial("HumanRider_Visor", new Color(0.02f, 0.025f, 0.03f));

        Transform visualRoot = new GameObject("HumanRider").transform;
        visualRoot.SetParent(transform);
        visualRoot.localPosition = Vector3.zero;
        visualRoot.localRotation = Quaternion.identity;
        visualRoot.localScale = Vector3.one * visualScale;

        List<Renderer> colorTargets = new List<Renderer>();
        colorTargets.Add(CreatePart("BodySuit", PrimitiveType.Capsule, visualRoot, new Vector3(0f, 1.75f, 0f), new Vector3(0.95f, 1.25f, 0.95f), costumeMaterial));
        colorTargets.Add(CreatePart("BellyPatch", PrimitiveType.Cube, visualRoot, new Vector3(0f, 1.72f, 0.42f), new Vector3(0.72f, 0.95f, 0.12f), costumeMaterial));
        CreatePart("HumanHead", PrimitiveType.Sphere, visualRoot, new Vector3(0f, 2.95f, 0.18f), new Vector3(0.72f, 0.72f, 0.72f), skinMaterial);
        CreatePart("TinyHelmet", PrimitiveType.Sphere, visualRoot, new Vector3(0f, 3.08f, 0.12f), new Vector3(0.78f, 0.34f, 0.78f), helmetMaterial);
        CreatePart("HelmetVisor", PrimitiveType.Cube, visualRoot, new Vector3(0f, 3.03f, 0.56f), new Vector3(0.55f, 0.12f, 0.08f), visorMaterial);
        CreatePart("Nose", PrimitiveType.Sphere, visualRoot, new Vector3(0f, 2.9f, 0.64f), new Vector3(0.2f, 0.16f, 0.2f), skinMaterial);
        CreatePart("LeftEye", PrimitiveType.Sphere, visualRoot, new Vector3(-0.18f, 3.05f, 0.73f), new Vector3(0.08f, 0.08f, 0.08f), shoeMaterial);
        CreatePart("RightEye", PrimitiveType.Sphere, visualRoot, new Vector3(0.18f, 3.05f, 0.73f), new Vector3(0.08f, 0.08f, 0.08f), shoeMaterial);
        CreatePart("LeftArm", PrimitiveType.Capsule, visualRoot, new Vector3(-0.78f, 1.82f, 0.1f), new Vector3(0.26f, 0.72f, 0.26f), costumeMaterial, Quaternion.Euler(0f, 0f, 23f));
        CreatePart("RightArm", PrimitiveType.Capsule, visualRoot, new Vector3(0.78f, 1.82f, 0.1f), new Vector3(0.26f, 0.72f, 0.26f), costumeMaterial, Quaternion.Euler(0f, 0f, -23f));
        CreatePart("LeftLeg", PrimitiveType.Capsule, visualRoot, new Vector3(-0.34f, 0.76f, -0.08f), new Vector3(0.34f, 0.88f, 0.34f), costumeMaterial);
        CreatePart("RightLeg", PrimitiveType.Capsule, visualRoot, new Vector3(0.34f, 0.76f, -0.08f), new Vector3(0.34f, 0.88f, 0.34f), costumeMaterial);
        CreatePart("LeftShoe", PrimitiveType.Cube, visualRoot, new Vector3(-0.34f, 0.18f, 0.22f), new Vector3(0.5f, 0.22f, 0.78f), shoeMaterial);
        CreatePart("RightShoe", PrimitiveType.Cube, visualRoot, new Vector3(0.34f, 0.18f, 0.22f), new Vector3(0.5f, 0.22f, 0.78f), shoeMaterial);
        CreatePart("TinySkatePlatform", PrimitiveType.Cube, visualRoot, new Vector3(0f, 0.05f, 0f), new Vector3(2.0f, 0.14f, 2.55f), platformMaterial);
        CreatePart("ForwardNoseCone", PrimitiveType.Cube, visualRoot, new Vector3(0f, 0.14f, 1.58f), new Vector3(0.9f, 0.18f, 0.86f), costumeMaterial, Quaternion.Euler(0f, 45f, 0f));
        CreatePart("RaceBib", PrimitiveType.Cube, visualRoot, new Vector3(0f, 2.02f, 0.55f), new Vector3(0.64f, 0.5f, 0.08f), accentMaterial);
        CreatePart("SillyBackFlagPole", PrimitiveType.Cylinder, visualRoot, new Vector3(0.78f, 1.9f, -0.88f), new Vector3(0.055f, 0.82f, 0.055f), shoeMaterial);
        CreatePart("SillyBackFlag", PrimitiveType.Cube, visualRoot, new Vector3(1.08f, 2.45f, -0.88f), new Vector3(0.62f, 0.42f, 0.06f), helmetMaterial);
        CreateWheel("Wheel_FL", visualRoot, new Vector3(-0.88f, -0.05f, 0.92f), shoeMaterial);
        CreateWheel("Wheel_FR", visualRoot, new Vector3(0.88f, -0.05f, 0.92f), shoeMaterial);
        CreateWheel("Wheel_RL", visualRoot, new Vector3(-0.88f, -0.05f, -0.92f), shoeMaterial);
        CreateWheel("Wheel_RR", visualRoot, new Vector3(0.88f, -0.05f, -0.92f), shoeMaterial);

        CarColorSelector selector = GetComponent<CarColorSelector>();
        if (!selector) selector = gameObject.AddComponent<CarColorSelector>();
        selector.selectedColor = selectedColor;
        selector.colorRenderers = colorTargets.ToArray();
        selector.ApplyColor(selectedColor);
    }

    private Renderer CreatePart(string name, PrimitiveType type, Transform parent, Vector3 localPosition, Vector3 localScale, Material material)
    {
        return CreatePart(name, type, parent, localPosition, localScale, material, Quaternion.identity);
    }

    private Renderer CreatePart(string name, PrimitiveType type, Transform parent, Vector3 localPosition, Vector3 localScale, Material material, Quaternion localRotation)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = localRotation;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.sharedMaterial = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider) DestroyImmediateSafe(collider);
        return renderer;
    }

    private void CreateWheel(string name, Transform parent, Vector3 localPosition, Material material)
    {
        CreatePart(name, PrimitiveType.Cylinder, parent, localPosition, new Vector3(0.28f, 0.14f, 0.28f), material, Quaternion.Euler(0f, 0f, 90f));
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
