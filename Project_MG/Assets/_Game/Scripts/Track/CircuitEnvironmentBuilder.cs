using UnityEngine;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

[ExecuteAlways]
public class CircuitEnvironmentBuilder : MonoBehaviour
{
    public Transform environmentRoot;

    private Material grandstandMaterial;
    private Material seatDarkMaterial;
    private Material fenceMaterial;
    private Material barrierMaterial;
    private Material pitMaterial;
    private Material signMaterial;
    private Material treeTrunkMaterial;
    private Material treeLeafMaterial;
    private Material crowdRedMaterial;
    private Material crowdWhiteMaterial;
    private Material crowdBlueMaterial;

    public void BuildEnvironment()
    {
        EnsureRoot();
        EnsureMaterials();
        ClearChildren(environmentRoot);

        BuildTreesOnlyEnvironment();
        return;

        /*
        Transform spectatorZones = EnsureChild(environmentRoot, "SpectatorZones");
        Transform safetyInfrastructure = EnsureChild(environmentRoot, "SafetyInfrastructure");
        Transform landscape = EnsureChild(environmentRoot, "Landscape");
        Transform signs = EnsureChild(environmentRoot, "Signs");
        Transform removedClutter = EnsureChild(environmentRoot, "RemovedOrDisabledClutter");
        removedClutter.gameObject.SetActive(false);

        Transform mainStraightViewing = EnsureChild(spectatorZones, "MainStraightViewing");
        Transform copseGrandstand = EnsureChild(spectatorZones, "CopseGrandstand");
        Transform maggottsBeckettsViewing = EnsureChild(spectatorZones, "MaggottsBeckettsViewing");
        Transform stoweGrandstand = EnsureChild(spectatorZones, "StoweGrandstand");
        Transform clubGrandstand = EnsureChild(spectatorZones, "ClubGrandstand");

        Transform fences = EnsureChild(safetyInfrastructure, "Fences");
        Transform guardrails = EnsureChild(safetyInfrastructure, "Guardrails");
        Transform tireBarriers = EnsureChild(safetyInfrastructure, "TireBarriers");
        Transform marshalPosts = EnsureChild(safetyInfrastructure, "MarshalPosts");

        Transform distantTrees = EnsureChild(landscape, "DistantTrees");
        Transform grassVariation = EnsureChild(landscape, "GrassVariation");
        Transform outerFiller = EnsureChild(landscape, "OuterFiller");

        Transform directionBoards = EnsureChild(signs, "DirectionBoards");
        Transform sectorBoards = EnsureChild(signs, "SectorBoards");
        Transform genericSponsorBoards = EnsureChild(signs, "GenericSponsorBoards");

        BuildGrandstand(mainStraightViewing, mainStraightViewing, "MainStraight_OutsideStand", new Vector3(26f, 0f, -188f), new Vector3(48f, 8f, 10f), 3f);
        BuildGrandstand(copseGrandstand, copseGrandstand, "Copse_OutsideStand", new Vector3(-82f, 0f, 115f), new Vector3(34f, 7f, 10f), 18f);
        BuildGrandstand(maggottsBeckettsViewing, maggottsBeckettsViewing, "MaggottsBecketts_OutsideStand", new Vector3(56f, 0f, 137f), new Vector3(46f, 7f, 10f), 6f);
        BuildGrandstand(stoweGrandstand, stoweGrandstand, "Stowe_OutsideStand", new Vector3(198f, 0f, -50f), new Vector3(36f, 7f, 10f), -26f);
        BuildGrandstand(clubGrandstand, clubGrandstand, "Club_OutsideStand", new Vector3(82f, 0f, -210f), new Vector3(40f, 7f, 10f), 8f);

        BuildFenceRun(fences, "Fence_StartFinish_Outer", new Vector3(-38f, 0f, -174f), new Vector3(72f, 0f, -169f), 8);
        BuildFenceRun(fences, "Fence_Copse_Outer", new Vector3(-95f, 0f, 101f), new Vector3(-38f, 0f, 122f), 7);
        BuildFenceRun(fences, "Fence_Maggotts_Outer", new Vector3(6f, 0f, 123f), new Vector3(110f, 0f, 134f), 9);
        BuildFenceRun(fences, "Fence_Stowe_Outer", new Vector3(174f, 0f, 45f), new Vector3(210f, 0f, -52f), 8);
        BuildFenceRun(fences, "Fence_Club_Outer", new Vector3(138f, 0f, -148f), new Vector3(40f, 0f, -215f), 8);

        BuildBarrierCluster(guardrails, "Guardrail_StartFinish", new Vector3(-16f, 0f, -158f), 12, 4f);
        BuildBarrierCluster(tireBarriers, "TireBarrier_Copse_Outside", new Vector3(-78f, 0f, 96f), 7, 16f);
        BuildBarrierCluster(tireBarriers, "TireBarrier_Maggotts_Outside", new Vector3(66f, 0f, 119f), 8, 6f);
        BuildBarrierCluster(tireBarriers, "TireBarrier_Stowe_Outside", new Vector3(181f, 0f, -37f), 7, -24f);
        BuildBarrierCluster(tireBarriers, "TireBarrier_Club_Outside", new Vector3(89f, 0f, -184f), 7, 10f);

        BuildMarshalPost(marshalPosts, "MarshalPost_Copse", new Vector3(-104f, 0f, 89f), 18f);
        BuildMarshalPost(marshalPosts, "MarshalPost_Stowe", new Vector3(205f, 0f, -20f), -25f);
        BuildMarshalPost(marshalPosts, "MarshalPost_Club", new Vector3(126f, 0f, -199f), 12f);

        BuildDirectionalSign(directionBoards, "Board_Pit", new Vector3(-42f, 0f, -174f), "PIT", 4f);
        BuildDirectionalSign(directionBoards, "Board_Brake", new Vector3(157f, 0f, 24f), "BRAKE", -26f);
        BuildDirectionalSign(directionBoards, "Board_TurnIn", new Vector3(-92f, 0f, 72f), "TURN IN", 18f);
        BuildDirectionalSign(sectorBoards, "SectorBoard_1", new Vector3(98f, 0f, -146f), "SECTOR 1", 20f);
        BuildDirectionalSign(sectorBoards, "SectorBoard_2", new Vector3(-102f, 0f, -58f), "SECTOR 2", -12f);
        BuildDirectionalSign(sectorBoards, "SectorBoard_3", new Vector3(148f, 0f, 55f), "SECTOR 3", -28f);
        BuildDirectionalSign(genericSponsorBoards, "SponsorBoard_FunnyGp", new Vector3(2f, 0f, -176f), "FUNNY GP", 2f);
        BuildDirectionalSign(genericSponsorBoards, "SponsorBoard_KartCup", new Vector3(188f, 0f, -76f), "KART CUP", -22f);

        BuildTrees(distantTrees, new Vector3(-178f, 0f, 128f), 3, 16f);
        BuildTrees(distantTrees, new Vector3(210f, 0f, 82f), 3, 18f);
        BuildTrees(distantTrees, new Vector3(-170f, 0f, -126f), 3, 16f);
        BuildTrees(distantTrees, new Vector3(128f, 0f, -244f), 3, 15f);
        CreateBox("QuietGrassPatch_North", grassVariation, new Vector3(0f, 0.01f, 168f), new Vector3(120f, 0.03f, 16f), treeLeafMaterial);
        CreateBox("OuterServicePad_Start", outerFiller, new Vector3(-48f, 0.025f, -190f), new Vector3(42f, 0.05f, 16f), barrierMaterial);

#if UNITY_EDITOR
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
#endif
        */
    }

    private void BuildTreesOnlyEnvironment()
    {
        Transform landscape = EnsureChild(environmentRoot, "Landscape");
        Transform distantTrees = EnsureChild(landscape, "DistantTrees");
        Transform removedClutter = EnsureChild(environmentRoot, "RemovedOrDisabledClutter");
        removedClutter.gameObject.SetActive(false);

        BuildTrees(distantTrees, new Vector3(-190f, 0f, 138f), 3, 16f);
        BuildTrees(distantTrees, new Vector3(220f, 0f, 92f), 3, 18f);
        BuildTrees(distantTrees, new Vector3(-182f, 0f, -138f), 3, 16f);
        BuildTrees(distantTrees, new Vector3(132f, 0f, -252f), 3, 15f);

#if UNITY_EDITOR
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
#endif
    }

    private void EnsureRoot()
    {
        Transform track = GameObject.Find("GameRoot/Track")?.transform;
        if (!track) track = transform;
        environmentRoot = track.Find("Environment");
        if (!environmentRoot)
        {
            GameObject root = new GameObject("Environment");
            root.transform.SetParent(track);
            root.transform.localPosition = Vector3.zero;
            environmentRoot = root.transform;
        }
    }

    private void BuildPitArea(Transform pitArea, Transform signs)
    {
        CreateBox("PitBuilding_Main", pitArea, new Vector3(-18f, 2.2f, -166f), new Vector3(48f, 4.4f, 9f), pitMaterial);
        CreateBox("PitBuilding_Roof", pitArea, new Vector3(-18f, 4.75f, -166f), new Vector3(52f, 0.7f, 11f), barrierMaterial);
        CreateBox("PitWall", pitArea, new Vector3(-15f, 0.7f, -145f), new Vector3(58f, 1.4f, 1.2f), barrierMaterial);
        CreateBox("TimingBooth", pitArea, new Vector3(22f, 3.6f, -164f), new Vector3(9f, 5.5f, 8f), pitMaterial);
        BuildDirectionalSign(signs, "Sign_PitLane", new Vector3(-42f, 0f, -144f), "PIT LANE", 4f);
    }

    private void BuildGantry(Transform pitArea, Transform signs, Vector3 center, float width)
    {
        CreateBox("StartFinishGantry_LeftPillar", pitArea, center + new Vector3(-width * 0.5f, 4f, 0f), new Vector3(1.4f, 8f, 1.4f), barrierMaterial);
        CreateBox("StartFinishGantry_RightPillar", pitArea, center + new Vector3(width * 0.5f, 4f, 0f), new Vector3(1.4f, 8f, 1.4f), barrierMaterial);
        CreateBox("StartFinishGantry_Bridge", pitArea, center + new Vector3(0f, 8f, 0f), new Vector3(width + 3f, 2.2f, 2.6f), signMaterial);
        BuildDirectionalSign(signs, "Sign_RaceControl", center + new Vector3(0f, 4.2f, -1.9f), "RACE CONTROL", 0f);
    }

    private void BuildGrandstand(Transform grandstands, Transform crowd, string name, Vector3 center, Vector3 size, float yaw)
    {
        Transform root = EnsureChild(grandstands, name);
        root.localPosition = center;
        root.localRotation = Quaternion.Euler(0f, yaw, 0f);

        CreateBox("StandBase", root, new Vector3(0f, 1.2f, 0f), new Vector3(size.x, 2.4f, size.z), grandstandMaterial);
        for (int i = 0; i < 3; i++)
        {
            CreateBox("SeatTier_" + (i + 1), root, new Vector3(0f, 2.7f + i * 1.05f, -size.z * 0.35f + i * 2.2f), new Vector3(size.x * (0.94f - i * 0.04f), 0.45f, 1.5f), seatDarkMaterial);
        }
        CreateBox("BackWall", root, new Vector3(0f, 4.4f, size.z * 0.45f), new Vector3(size.x, 4.4f, 0.8f), grandstandMaterial);

        for (int i = 0; i < 8; i++)
        {
            float x = Mathf.Lerp(-size.x * 0.38f, size.x * 0.38f, i / 7f);
            Material crowdMaterial = i % 3 == 0 ? crowdRedMaterial : (i % 3 == 1 ? crowdWhiteMaterial : crowdBlueMaterial);
            CreateSphere(name + "_Crowd_" + i, crowd, center + root.rotation * new Vector3(x, 5.05f + (i % 2) * 0.35f, 0f), new Vector3(1.15f, 1.15f, 1.15f), crowdMaterial);
        }
    }

    private void BuildFenceRun(Transform parent, string name, Vector3 from, Vector3 to, int posts)
    {
        Transform root = EnsureChild(parent, name);
        Vector3 direction = to - from;
        float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        for (int i = 0; i < posts; i++)
        {
            Vector3 p = Vector3.Lerp(from, to, posts == 1 ? 0f : i / (posts - 1f));
            CreateBox("FencePost_" + (i + 1).ToString("00"), root, p + Vector3.up * 1.25f, new Vector3(0.25f, 2.5f, 0.25f), fenceMaterial);
        }
        CreateBox("FenceRail_Lower", root, (from + to) * 0.5f + Vector3.up * 0.95f, new Vector3(0.22f, 0.18f, direction.magnitude), fenceMaterial, Quaternion.Euler(0f, yaw, 0f));
        CreateBox("FenceRail_Upper", root, (from + to) * 0.5f + Vector3.up * 1.85f, new Vector3(0.22f, 0.18f, direction.magnitude), fenceMaterial, Quaternion.Euler(0f, yaw, 0f));
    }

    private void BuildBarrierCluster(Transform parent, string name, Vector3 center, int count, float yaw)
    {
        Transform root = EnsureChild(parent, name);
        root.localPosition = center;
        root.localRotation = Quaternion.Euler(0f, yaw, 0f);
        for (int i = 0; i < count; i++)
        {
            CreateBox("BarrierBlock_" + (i + 1).ToString("00"), root, new Vector3((i - count * 0.5f) * 2.2f, 0.65f, 0f), new Vector3(2f, 1.3f, 1f), barrierMaterial);
        }
    }

    private void BuildDirectionalSign(Transform parent, string name, Vector3 position, string label, float yaw)
    {
        Transform root = EnsureChild(parent, name);
        root.localPosition = position;
        root.localRotation = Quaternion.Euler(0f, yaw, 0f);
        CreateBox("Post", root, new Vector3(0f, 1.4f, 0f), new Vector3(0.35f, 2.8f, 0.35f), fenceMaterial);
        CreateBox(label + "_Board", root, new Vector3(0f, 3f, 0f), new Vector3(8f, 2f, 0.35f), signMaterial);
    }

    private void BuildMarshalPost(Transform parent, string name, Vector3 position, float yaw)
    {
        Transform root = EnsureChild(parent, name);
        root.localPosition = position;
        root.localRotation = Quaternion.Euler(0f, yaw, 0f);
        CreateBox("Booth", root, new Vector3(0f, 1.25f, 0f), new Vector3(3.2f, 2.5f, 2.4f), pitMaterial);
        CreateBox("Roof", root, new Vector3(0f, 2.75f, 0f), new Vector3(3.8f, 0.35f, 2.8f), barrierMaterial);
        CreateBox("FlagPanel", root, new Vector3(1.9f, 2.2f, 0f), new Vector3(0.12f, 1.2f, 1.6f), signMaterial);
    }

    private void BuildTrees(Transform parent, Vector3 center, int count, float radius)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = i * 137.5f * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * Mathf.Lerp(radius * 0.3f, radius, (i + 1f) / count);
            Transform root = EnsureChild(parent, "Tree_" + center.x.ToString("0") + "_" + i.ToString("00"));
            root.localPosition = center + offset;
            CreateBox("Trunk", root, new Vector3(0f, 1.3f, 0f), new Vector3(0.75f, 2.6f, 0.75f), treeTrunkMaterial);
            CreateSphere("Canopy", root, new Vector3(0f, 3.25f, 0f), new Vector3(4f, 3.2f, 4f), treeLeafMaterial);
        }
    }

    private GameObject CreateBox(string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material)
    {
        return CreateBox(name, parent, localPosition, scale, material, Quaternion.identity);
    }

    private GameObject CreateBox(string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material, Quaternion rotation)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.localPosition = localPosition;
        go.transform.localRotation = rotation;
        go.transform.localScale = scale;
        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer) renderer.sharedMaterial = material;
        Collider collider = go.GetComponent<Collider>();
        if (collider) DestroyImmediateSafe(collider);
        return go;
    }

    private GameObject CreateSphere(string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.localPosition = localPosition;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = scale;
        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer) renderer.sharedMaterial = material;
        Collider collider = go.GetComponent<Collider>();
        if (collider) DestroyImmediateSafe(collider);
        return go;
    }

    private Transform EnsureChild(Transform parent, string childName)
    {
        Transform child = parent.Find(childName);
        if (!child)
        {
            GameObject go = new GameObject(childName);
            go.transform.SetParent(parent);
            go.transform.localPosition = Vector3.zero;
            child = go.transform;
        }
        return child;
    }

    private void ClearChildren(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediateSafe(parent.GetChild(i).gameObject);
        }
    }

    private void EnsureMaterials()
    {
        grandstandMaterial = CreateMaterial("Env_Grandstand", new Color(0.18f, 0.19f, 0.2f));
        seatDarkMaterial = CreateMaterial("Env_Seats", new Color(0.06f, 0.065f, 0.075f));
        fenceMaterial = CreateMaterial("Env_Fence", new Color(0.62f, 0.66f, 0.68f));
        barrierMaterial = CreateMaterial("Env_Barrier", new Color(0.86f, 0.86f, 0.78f));
        pitMaterial = CreateMaterial("Env_PitBuilding", new Color(0.13f, 0.13f, 0.145f));
        signMaterial = CreateMaterial("Env_RaceSignRed", new Color(0.78f, 0.02f, 0.015f));
        treeTrunkMaterial = CreateMaterial("Env_TreeTrunk", new Color(0.23f, 0.14f, 0.08f));
        treeLeafMaterial = CreateMaterial("Env_TreeCanopy", new Color(0.05f, 0.25f, 0.08f));
        crowdRedMaterial = CreateMaterial("Env_CrowdRed", new Color(0.9f, 0.05f, 0.04f));
        crowdWhiteMaterial = CreateMaterial("Env_CrowdWhite", new Color(0.86f, 0.86f, 0.82f));
        crowdBlueMaterial = CreateMaterial("Env_CrowdBlue", new Color(0.08f, 0.22f, 0.78f));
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

    private void DestroyImmediateSafe(Object target)
    {
        if (!target) return;
        if (Application.isPlaying) Destroy(target);
        else DestroyImmediate(target);
    }
}
