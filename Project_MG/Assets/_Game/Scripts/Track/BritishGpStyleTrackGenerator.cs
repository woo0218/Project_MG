using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

[ExecuteAlways]
public class BritishGpStyleTrackGenerator : MonoBehaviour
{
    [Header("Track Shape")]
    public float circuitScale = 0.33f;
    public float roadWidth = 16f;
    public int samplesPerSegment = 32;
    public float roadHeight = 0.02f;
    public float edgeLineWidth = 0.55f;
    public float curbWidth = 1.35f;
    public float curbLength = 4.2f;
    public float grassPadding = 42f;
    public bool showDebugMarkers;

    [Header("3D Track Detail")]
    public float barrierOffset = 3.2f;
    public float barrierWidth = 0.55f;
    public float barrierHeight = 1.25f;

    [Header("Generated Parents")]
    public Transform roadMeshParent;
    public Transform edgeLinesParent;
    public Transform curbsParent;
    public Transform grassParent;
    public Transform runoffParent;
    public Transform boundariesParent;
    public Transform startFinishParent;
    public Transform startPositionTransform;
    public Transform gridMarkingsParent;
    public Transform startGantryParent;
    public Transform pitWallParent;
    public Transform directionMarkerTransform;
    public Transform checkpointsParent;
    public Transform sectorMarkersParent;
    public Transform finishLineParent;

    public readonly List<TrackPoint> ControlPoints = new List<TrackPoint>();

    private Material asphaltMaterial;
    private Material grassMaterial;
    private Material curbRedMaterial;
    private Material curbWhiteMaterial;
    private Material lineWhiteMaterial;
    private Material runoffMaterial;
    private Material checkpointMaterial;
    private Material sectorMaterial;
    private Material boundaryMaterial;

    public void Generate()
    {
        EnsureControlPoints();
        EnsureHierarchy();
        EnsureMaterials();
        ClearGeneratedChildren();

        List<Vector3> centerline = BuildClosedCatmullRom(ControlPoints, samplesPerSegment);
        if (centerline.Count < 8) return;

        List<Vector3> leftEdges;
        List<Vector3> rightEdges;
        BuildEdges(centerline, roadWidth, out leftEdges, out rightEdges);

        CreateGrass(centerline);
        CreateRoadMesh(centerline, leftEdges, rightEdges);
        CreateEdgeLines(leftEdges, rightEdges);
        CreateCurbs(centerline, leftEdges, rightEdges);
        CreateRunoffZones();
        CreateStartFinishSetup();
        CreateCheckpointMarkers();
        CreateSectorMarkers();
        CreateFinishLine();
        CreateBoundaryObjects(centerline, leftEdges, rightEdges);

#if UNITY_EDITOR
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
#endif
    }

    public void EnsureControlPoints()
    {
        ControlPoints.Clear();
        ControlPoints.Add(new TrackPoint("Hamilton Straight / Start-Finish", ScalePoint(new Vector3(20f, 0f, -420f)), false));
        ControlPoints.Add(new TrackPoint("Abbey", ScalePoint(new Vector3(245f, 0f, -260f)), true));
        ControlPoints.Add(new TrackPoint("Farm Curve", ScalePoint(new Vector3(310f, 0f, -150f)), true));
        ControlPoints.Add(new TrackPoint("Village", ScalePoint(new Vector3(265f, 0f, -55f)), true));
        ControlPoints.Add(new TrackPoint("The Loop", ScalePoint(new Vector3(165f, 0f, -20f)), true));
        ControlPoints.Add(new TrackPoint("Aintree", ScalePoint(new Vector3(65f, 0f, -75f)), true));
        ControlPoints.Add(new TrackPoint("Wellington Straight", ScalePoint(new Vector3(-175f, 0f, -125f)), false));
        ControlPoints.Add(new TrackPoint("Brooklands", ScalePoint(new Vector3(-315f, 0f, -70f)), true));
        ControlPoints.Add(new TrackPoint("Luffield", ScalePoint(new Vector3(-340f, 0f, 40f)), true));
        ControlPoints.Add(new TrackPoint("Woodcote", ScalePoint(new Vector3(-260f, 0f, 135f)), true));
        ControlPoints.Add(new TrackPoint("Copse", ScalePoint(new Vector3(-105f, 0f, 200f)), true));
        ControlPoints.Add(new TrackPoint("Maggotts", ScalePoint(new Vector3(25f, 0f, 225f)), true));
        ControlPoints.Add(new TrackPoint("Becketts", ScalePoint(new Vector3(125f, 0f, 270f)), true));
        ControlPoints.Add(new TrackPoint("Chapel", ScalePoint(new Vector3(230f, 0f, 220f)), true));
        ControlPoints.Add(new TrackPoint("Hangar Straight", ScalePoint(new Vector3(455f, 0f, 95f)), false));
        ControlPoints.Add(new TrackPoint("Stowe", ScalePoint(new Vector3(500f, 0f, -95f)), true));
        ControlPoints.Add(new TrackPoint("Vale", ScalePoint(new Vector3(385f, 0f, -255f)), true));
        ControlPoints.Add(new TrackPoint("Club", ScalePoint(new Vector3(170f, 0f, -475f)), true));
        ControlPoints.Add(new TrackPoint("Return to Hamilton Straight", ScalePoint(new Vector3(20f, 0f, -420f)), false));
    }

    private Vector3 ScalePoint(Vector3 source)
    {
        return new Vector3(source.x * circuitScale, source.y, source.z * circuitScale);
    }

    private Vector3 ScaleOffset(Vector3 source)
    {
        return new Vector3(source.x * circuitScale, source.y, source.z * circuitScale);
    }

    private void EnsureHierarchy()
    {
        roadMeshParent = EnsureChild("RoadMesh");
        edgeLinesParent = EnsureChild("EdgeLines");
        curbsParent = EnsureChild("Curbs");
        grassParent = EnsureChild("Grass");
        runoffParent = EnsureChild("Runoff");
        boundariesParent = EnsureChild("Boundaries");
        startFinishParent = EnsureChild("StartFinish");
        startPositionTransform = EnsureNestedChild(startFinishParent, "StartPosition");
        gridMarkingsParent = EnsureNestedChild(startFinishParent, "GridMarkings");
        startGantryParent = EnsureNestedChild(startFinishParent, "StartGantry");
        pitWallParent = EnsureNestedChild(startFinishParent, "PitWall");
        directionMarkerTransform = EnsureNestedChild(startFinishParent, "DirectionMarker");
        checkpointsParent = EnsureChild("Checkpoints");
        sectorMarkersParent = EnsureChild("SectorMarkers");
        Transform oldFinishLine = transform.Find("FinishLine");
        if (oldFinishLine != null && oldFinishLine.parent != startFinishParent)
        {
            oldFinishLine.SetParent(startFinishParent);
        }
        finishLineParent = EnsureNestedChild(startFinishParent, "FinishLine");
    }

    private Transform EnsureChild(string childName)
    {
        Transform child = transform.Find(childName);
        if (child == null)
        {
            GameObject go = new GameObject(childName);
            go.transform.SetParent(transform);
            go.transform.localPosition = Vector3.zero;
            child = go.transform;
        }
        return child;
    }

    private Transform EnsureNestedChild(Transform parent, string childName)
    {
        Transform child = parent.Find(childName);
        if (child == null)
        {
            GameObject go = new GameObject(childName);
            go.transform.SetParent(parent);
            go.transform.localPosition = Vector3.zero;
            child = go.transform;
        }
        return child;
    }

    private void ClearGeneratedChildren()
    {
        Transform[] parents = { roadMeshParent, edgeLinesParent, curbsParent, grassParent, runoffParent, boundariesParent, gridMarkingsParent, startGantryParent, pitWallParent, checkpointsParent, sectorMarkersParent, finishLineParent };
        foreach (Transform parent in parents)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                DestroyImmediateSafe(parent.GetChild(i).gameObject);
            }
        }
    }

    private void DestroyImmediateSafe(Object target)
    {
        if (target == null) return;
        if (Application.isPlaying) Destroy(target);
        else DestroyImmediate(target);
    }

    private List<Vector3> BuildClosedCatmullRom(List<TrackPoint> points, int segmentSamples)
    {
        List<Vector3> result = new List<Vector3>();
        int count = points.Count - 1;
        for (int i = 0; i < count; i++)
        {
            Vector3 p0 = points[(i - 1 + count) % count].position;
            Vector3 p1 = points[i].position;
            Vector3 p2 = points[(i + 1) % count].position;
            Vector3 p3 = points[(i + 2) % count].position;
            for (int j = 0; j < segmentSamples; j++)
            {
                float t = j / (float)segmentSamples;
                result.Add(CatmullRom(p0, p1, p2, p3, t));
            }
        }
        return result;
    }

    private Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;
        return 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }

    private void BuildEdges(List<Vector3> centerline, float width, out List<Vector3> leftEdges, out List<Vector3> rightEdges)
    {
        leftEdges = new List<Vector3>(centerline.Count);
        rightEdges = new List<Vector3>(centerline.Count);
        float halfWidth = width * 0.5f;
        for (int i = 0; i < centerline.Count; i++)
        {
            Vector3 prev = centerline[(i - 1 + centerline.Count) % centerline.Count];
            Vector3 next = centerline[(i + 1) % centerline.Count];
            Vector3 tangent = (next - prev).normalized;
            Vector3 normal = new Vector3(-tangent.z, 0f, tangent.x).normalized;
            leftEdges.Add(centerline[i] + normal * halfWidth + Vector3.up * roadHeight);
            rightEdges.Add(centerline[i] - normal * halfWidth + Vector3.up * roadHeight);
        }
    }

    private void CreateRoadMesh(List<Vector3> centerline, List<Vector3> leftEdges, List<Vector3> rightEdges)
    {
        Mesh mesh = new Mesh();
        mesh.name = "British GP-style Procedural Road Mesh";
        Vector3[] vertices = new Vector3[leftEdges.Count * 2];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[leftEdges.Count * 6];
        for (int i = 0; i < leftEdges.Count; i++)
        {
            vertices[i * 2] = leftEdges[i];
            vertices[i * 2 + 1] = rightEdges[i];
            uvs[i * 2] = new Vector2(0f, i / 4f);
            uvs[i * 2 + 1] = new Vector2(1f, i / 4f);
            int next = (i + 1) % leftEdges.Count;
            int tri = i * 6;
            triangles[tri] = i * 2;
            triangles[tri + 1] = next * 2;
            triangles[tri + 2] = i * 2 + 1;
            triangles[tri + 3] = i * 2 + 1;
            triangles[tri + 4] = next * 2;
            triangles[tri + 5] = next * 2 + 1;
        }
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GameObject road = new GameObject("RoadMesh_BritishGpStyleCircuit");
        road.transform.SetParent(roadMeshParent);
        road.AddComponent<MeshFilter>().sharedMesh = mesh;
        road.AddComponent<MeshRenderer>().sharedMaterial = asphaltMaterial;
        road.AddComponent<MeshCollider>().sharedMesh = mesh;
    }

    private void CreateGrass(List<Vector3> centerline)
    {
        Bounds bounds = CalculateBounds(centerline);
        GameObject grass = GameObject.CreatePrimitive(PrimitiveType.Cube);
        grass.name = "Grass_Base";
        grass.transform.SetParent(grassParent);
        grass.transform.position = new Vector3(bounds.center.x, -0.08f, bounds.center.z);
        grass.transform.localScale = new Vector3(bounds.size.x + grassPadding * 2f, 0.08f, bounds.size.z + grassPadding * 2f);
        grass.GetComponent<Renderer>().sharedMaterial = grassMaterial;
    }

    private Bounds CalculateBounds(List<Vector3> points)
    {
        Bounds bounds = new Bounds(points[0], Vector3.zero);
        foreach (Vector3 point in points) bounds.Encapsulate(point);
        return bounds;
    }

    private void CreateEdgeLines(List<Vector3> leftEdges, List<Vector3> rightEdges)
    {
        CreateLineSegments("Left_EdgeLine", leftEdges, lineWhiteMaterial, edgeLineWidth, edgeLinesParent, 0.05f);
        CreateLineSegments("Right_EdgeLine", rightEdges, lineWhiteMaterial, edgeLineWidth, edgeLinesParent, 0.05f);
    }

    private void CreateLineSegments(string prefix, List<Vector3> points, Material mat, float width, Transform parent, float yOffset)
    {
        for (int i = 0; i < points.Count; i += 2)
        {
            Vector3 a = points[i] + Vector3.up * yOffset;
            Vector3 b = points[(i + 1) % points.Count] + Vector3.up * yOffset;
            CreateSegment(prefix + "_" + i.ToString("000"), a, b, width, 0.08f, mat, parent);
        }
    }

    private void CreateSegment(string name, Vector3 a, Vector3 b, float width, float height, Material mat, Transform parent)
    {
        Vector3 midpoint = (a + b) * 0.5f;
        Vector3 delta = b - a;
        float length = new Vector2(delta.x, delta.z).magnitude;
        if (length < 0.01f) return;
        GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
        segment.name = name;
        segment.transform.SetParent(parent);
        segment.transform.position = midpoint;
        segment.transform.localScale = new Vector3(width, height, length);
        segment.transform.rotation = Quaternion.LookRotation(new Vector3(delta.x, 0f, delta.z).normalized, Vector3.up);
        segment.GetComponent<Renderer>().sharedMaterial = mat;
        Collider collider = segment.GetComponent<Collider>();
        if (collider != null) DestroyImmediateSafe(collider);
    }

    private void CreateCurbs(List<Vector3> centerline, List<Vector3> leftEdges, List<Vector3> rightEdges)
    {
        HashSet<int> majorIndices = new HashSet<int> { 1, 2, 3, 4, 5, 7, 8, 9, 10, 11, 12, 13, 15, 16, 17 };
        int samples = Mathf.Max(1, samplesPerSegment);
        foreach (int controlIndex in majorIndices)
        {
            int center = controlIndex * samples;
            CreateCurbRibbon("Curb_L_" + controlIndex.ToString("00"), center, true, centerline, leftEdges, rightEdges);
            CreateCurbRibbon("Curb_R_" + controlIndex.ToString("00"), center, false, centerline, leftEdges, rightEdges);
        }
    }

    private void CreateCurbRibbon(string name, int centerSample, bool leftSide, List<Vector3> centerline, List<Vector3> leftEdges, List<Vector3> rightEdges)
    {
        const int radius = 8;
        int stripCount = radius * 2;
        Vector3[] vertices = new Vector3[(stripCount + 1) * 2];
        List<int> redTriangles = new List<int>();
        List<int> whiteTriangles = new List<int>();

        for (int i = 0; i <= stripCount; i++)
        {
            int sample = PositiveModulo(centerSample - radius + i, centerline.Count);
            Vector3 edge = leftSide ? leftEdges[sample] : rightEdges[sample];
            Vector3 outward = (edge - centerline[sample]).normalized;
            vertices[i * 2] = edge + Vector3.up * 0.13f;
            vertices[i * 2 + 1] = edge + outward * curbWidth + Vector3.up * 0.16f;

            if (i >= stripCount) continue;
            List<int> target = ((i / 2) % 2 == 0) ? redTriangles : whiteTriangles;
            target.Add(i * 2);
            target.Add((i + 1) * 2);
            target.Add(i * 2 + 1);
            target.Add(i * 2 + 1);
            target.Add((i + 1) * 2);
            target.Add((i + 1) * 2 + 1);
        }

        Mesh mesh = new Mesh();
        mesh.name = name + "_Mesh";
        mesh.vertices = vertices;
        mesh.subMeshCount = 2;
        mesh.SetTriangles(redTriangles, 0);
        mesh.SetTriangles(whiteTriangles, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject curb = new GameObject(name);
        curb.name = name;
        curb.transform.SetParent(curbsParent);
        curb.AddComponent<MeshFilter>().sharedMesh = mesh;
        curb.AddComponent<MeshRenderer>().sharedMaterials = new Material[] { curbRedMaterial, curbWhiteMaterial };
        MeshCollider collider = curb.AddComponent<MeshCollider>();
        collider.sharedMesh = mesh;
    }

    private int PositiveModulo(int value, int modulo)
    {
        return (value % modulo + modulo) % modulo;
    }

    private void CreateRunoffZones()
    {
        AddRunoff("Runoff_Copse", GetPoint("Copse") + ScaleOffset(new Vector3(-20f, 0.01f, 40f)), ScaleOffset(new Vector3(120f, 0.06f, 80f)), 22f);
        AddRunoff("Runoff_Maggotts_Becketts_Chapel", GetPoint("Becketts") + ScaleOffset(new Vector3(25f, 0.01f, 35f)), ScaleOffset(new Vector3(210f, 0.06f, 85f)), -8f);
        AddRunoff("Runoff_Stowe", GetPoint("Stowe") + ScaleOffset(new Vector3(45f, 0.01f, -10f)), ScaleOffset(new Vector3(140f, 0.06f, 95f)), -18f);
        AddRunoff("Runoff_Vale", GetPoint("Vale") + ScaleOffset(new Vector3(15f, 0.01f, -42f)), ScaleOffset(new Vector3(120f, 0.06f, 70f)), 18f);
        AddRunoff("Runoff_Club", GetPoint("Club") + ScaleOffset(new Vector3(5f, 0.01f, -45f)), ScaleOffset(new Vector3(150f, 0.06f, 70f)), -18f);
    }

    private void AddRunoff(string name, Vector3 position, Vector3 scale, float yaw)
    {
        GameObject runoff = GameObject.CreatePrimitive(PrimitiveType.Cube);
        runoff.name = name;
        runoff.transform.SetParent(runoffParent);
        runoff.transform.position = new Vector3(position.x, -0.035f, position.z);
        runoff.transform.localScale = new Vector3(Mathf.Max(24f, scale.x), 0.06f, Mathf.Max(16f, scale.z));
        runoff.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        runoff.GetComponent<Renderer>().sharedMaterial = runoffMaterial;
    }

    private void CreateStartFinishSetup()
    {
        Vector3 start = GetMainStraightStartCenter();
        Vector3 forward = GetStartForward();
        Vector3 normal = new Vector3(-forward.z, 0f, forward.x).normalized;

        startPositionTransform.position = start + Vector3.up * 1.1f;
        startPositionTransform.rotation = Quaternion.LookRotation(forward, Vector3.up);

        directionMarkerTransform.position = start + forward * 15f + Vector3.up * 1.5f;
        directionMarkerTransform.rotation = Quaternion.LookRotation(forward, Vector3.up);

        for (int i = directionMarkerTransform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediateSafe(directionMarkerTransform.GetChild(i).gameObject);
        }

        ClearStartFinishVisualsExceptLine();
    }

    private void ClearStartFinishVisualsExceptLine()
    {
        for (int i = directionMarkerTransform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediateSafe(directionMarkerTransform.GetChild(i).gameObject);
        }

        for (int i = gridMarkingsParent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediateSafe(gridMarkingsParent.GetChild(i).gameObject);
        }

        for (int i = startGantryParent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediateSafe(startGantryParent.GetChild(i).gameObject);
        }

        for (int i = pitWallParent.childCount - 1; i >= 0; i--)
        {
            DestroyImmediateSafe(pitWallParent.GetChild(i).gameObject);
        }
    }

    private Vector3 GetMainStraightStartCenter()
    {
        Vector3 hamilton = GetPoint("Hamilton Straight / Start-Finish");
        Vector3 abbey = GetPoint("Abbey");
        return Vector3.Lerp(hamilton, abbey, 0.46f);
    }

    private void CreateDirectionArrow(Vector3 center, Vector3 forward)
    {
        Vector3 normal = new Vector3(-forward.z, 0f, forward.x).normalized;
        CreateStartBox("DirectionArrow_Stem", directionMarkerTransform, center, new Vector3(1.1f, 0.08f, 10f), lineWhiteMaterial, Quaternion.LookRotation(forward, Vector3.up));
        CreateStartBox("DirectionArrow_Head_L", directionMarkerTransform, center + forward * 5.7f - normal * 1.4f, new Vector3(1f, 0.08f, 4f), lineWhiteMaterial, Quaternion.LookRotation((forward + normal * 0.85f).normalized, Vector3.up));
        CreateStartBox("DirectionArrow_Head_R", directionMarkerTransform, center + forward * 5.7f + normal * 1.4f, new Vector3(1f, 0.08f, 4f), lineWhiteMaterial, Quaternion.LookRotation((forward - normal * 0.85f).normalized, Vector3.up));
    }

    private void CreateGridMarkings(Vector3 start, Vector3 forward, Vector3 normal)
    {
        for (int row = 0; row < 4; row++)
        {
            float forwardOffset = -8f - row * 8f;
            for (int lane = -1; lane <= 1; lane += 2)
            {
                Vector3 gridCenter = start + forward * forwardOffset + normal * lane * 3.2f + Vector3.up * 0.3f;
                CreateStartBox("GridSlot_" + (row + 1).ToString("00") + (lane < 0 ? "_L" : "_R"), gridMarkingsParent, gridCenter, new Vector3(4.6f, 0.08f, 6.2f), lineWhiteMaterial, Quaternion.LookRotation(forward, Vector3.up));
                CreateStartBox("GridSlotCenter_" + (row + 1).ToString("00") + (lane < 0 ? "_L" : "_R"), gridMarkingsParent, gridCenter, new Vector3(0.4f, 0.1f, 6.4f), asphaltMaterial, Quaternion.LookRotation(forward, Vector3.up));
            }
        }

        CreateStartBox("StartZone_CenterGuide", gridMarkingsParent, start - forward * 14f + Vector3.up * 0.31f, new Vector3(0.42f, 0.1f, 34f), lineWhiteMaterial, Quaternion.LookRotation(forward, Vector3.up));
    }

    private void CreateStartGantry(Vector3 center, Vector3 forward, Vector3 normal)
    {
        Quaternion rotation = Quaternion.LookRotation(forward, Vector3.up);
        CreateStartBox("Gantry_LeftPillar", startGantryParent, center - normal * (roadWidth * 0.65f) + Vector3.up * 3.8f, new Vector3(1.2f, 7.6f, 1.2f), boundaryMaterial, rotation);
        CreateStartBox("Gantry_RightPillar", startGantryParent, center + normal * (roadWidth * 0.65f) + Vector3.up * 3.8f, new Vector3(1.2f, 7.6f, 1.2f), boundaryMaterial, rotation);
        CreateStartBox("Gantry_Bridge_RACE_START", startGantryParent, center + Vector3.up * 7.7f, new Vector3(roadWidth * 1.45f, 2.1f, 2.2f), curbRedMaterial, rotation);
        CreateStartBox("Gantry_TimingLights", startGantryParent, center - forward * 1.35f + Vector3.up * 5.9f, new Vector3(8.5f, 1.1f, 0.45f), asphaltMaterial, rotation);
    }

    private void CreatePitWall(Vector3 center, Vector3 forward)
    {
        Quaternion rotation = Quaternion.LookRotation(forward, Vector3.up);
        CreateStartBox("PitWall_Clean_Block_A", pitWallParent, center + Vector3.up * 0.7f, new Vector3(1.1f, 1.4f, 32f), boundaryMaterial, rotation);
        CreateStartBox("PitWall_RedAccent", pitWallParent, center + Vector3.up * 1.45f, new Vector3(1.16f, 0.18f, 32.2f), curbRedMaterial, rotation);
        CreateStartBox("PitTimingBox_Clean", pitWallParent, center - forward * 18f + Vector3.up * 2.1f, new Vector3(5.5f, 4.2f, 7f), asphaltMaterial, rotation);
        CreateStartBox("PitTimingBox_Roof", pitWallParent, center - forward * 18f + Vector3.up * 4.55f, new Vector3(6.4f, 0.45f, 7.8f), boundaryMaterial, rotation);
    }

    private GameObject CreateStartBox(string name, Transform parent, Vector3 position, Vector3 scale, Material material, Quaternion rotation)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.position = position;
        go.transform.rotation = rotation;
        go.transform.localScale = scale;
        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer) renderer.sharedMaterial = material;
        Collider collider = go.GetComponent<Collider>();
        if (collider) DestroyImmediateSafe(collider);
        return go;
    }

    private Vector3 GetPoint(string sectionName)
    {
        foreach (TrackPoint point in ControlPoints)
        {
            if (point.sectionName == sectionName) return point.position;
        }
        return Vector3.zero;
    }

    private void CreateCheckpointMarkers()
    {
        for (int i = 1; i < ControlPoints.Count - 1; i++)
        {
            TrackPoint point = ControlPoints[i];
            string name = "Checkpoint_" + i.ToString("00") + "_" + SanitizeName(point.sectionName);
            if (showDebugMarkers)
            {
                CreateMarkerLine(name, point.position, GetForwardAtControlPoint(i), roadWidth + 8f, checkpointMaterial, checkpointsParent, 0.22f, i == 0 ? 0.35f : 0.22f);
            }
            else
            {
                CreateEmptyMarker(name, point.position, GetForwardAtControlPoint(i), checkpointsParent);
            }
        }
    }

    private void CreateSectorMarkers()
    {
        if (showDebugMarkers)
        {
            CreateMarkerLine("Sector_2_Start", GetPoint("Aintree"), GetForwardAtName("Aintree"), roadWidth + 10f, sectorMaterial, sectorMarkersParent, 0.28f, 0.45f);
            CreateMarkerLine("Sector_3_Start", GetPoint("Chapel"), GetForwardAtName("Chapel"), roadWidth + 10f, sectorMaterial, sectorMarkersParent, 0.28f, 0.45f);
        }
        else
        {
            CreateEmptyMarker("Sector_2_Start", GetPoint("Aintree"), GetForwardAtName("Aintree"), sectorMarkersParent);
            CreateEmptyMarker("Sector_3_Start", GetPoint("Chapel"), GetForwardAtName("Chapel"), sectorMarkersParent);
        }
    }

    private void CreateFinishLine()
    {
        Vector3 center = GetMainStraightStartCenter() + Vector3.up * 0.24f;
        Vector3 forward = GetStartForward();
        Vector3 normal = new Vector3(-forward.z, 0f, forward.x).normalized;
        finishLineParent.position = center;
        finishLineParent.rotation = Quaternion.LookRotation(forward, Vector3.up);
        BoxCollider trigger = finishLineParent.GetComponent<BoxCollider>();
        if (trigger == null) trigger = finishLineParent.gameObject.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(roadWidth + 3f, 5f, 4f);
        trigger.center = Vector3.up * 1.8f;
        if (finishLineParent.GetComponent<FinishLineTrigger>() == null)
        {
            finishLineParent.gameObject.AddComponent<FinishLineTrigger>();
        }
        int blocks = 10;
        float blockWidth = roadWidth / blocks;
        for (int i = 0; i < blocks; i++)
        {
            Vector3 pos = center + normal * (-roadWidth * 0.5f + blockWidth * (i + 0.5f));
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = "Finish_Checker_" + i.ToString("00");
            block.transform.SetParent(finishLineParent);
            block.transform.position = pos;
            block.transform.localScale = new Vector3(blockWidth, 0.16f, 5f);
            block.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
            block.GetComponent<Renderer>().sharedMaterial = (i % 2 == 0) ? lineWhiteMaterial : asphaltMaterial;
            Collider collider = block.GetComponent<Collider>();
            if (collider != null) DestroyImmediateSafe(collider);
        }
    }

    private void CreateBoundaryObjects(List<Vector3> centerline, List<Vector3> leftEdges, List<Vector3> rightEdges)
    {
        List<Vector3> leftOuter = new List<Vector3>(centerline.Count);
        List<Vector3> rightOuter = new List<Vector3>(centerline.Count);
        for (int i = 0; i < centerline.Count; i++)
        {
            Vector3 leftDirection = (leftEdges[i] - centerline[i]).normalized;
            Vector3 rightDirection = (rightEdges[i] - centerline[i]).normalized;
            leftOuter.Add(leftEdges[i] + leftDirection * barrierOffset);
            rightOuter.Add(rightEdges[i] + rightDirection * barrierOffset);
        }

        CreateGuardrailMesh("Guardrail_Left", leftOuter);
        CreateGuardrailMesh("Guardrail_Right", rightOuter);
    }

    private void CreateGuardrailMesh(string name, List<Vector3> railPoints)
    {
        Mesh mesh = new Mesh();
        mesh.name = name + "_Mesh";

        Vector3[] vertices = new Vector3[railPoints.Count * 2];
        int[] triangles = new int[railPoints.Count * 12];

        for (int i = 0; i < railPoints.Count; i++)
        {
            Vector3 point = railPoints[i];
            vertices[i * 2] = new Vector3(point.x, 0.06f, point.z);
            vertices[i * 2 + 1] = new Vector3(point.x, barrierHeight, point.z);

            int next = (i + 1) % railPoints.Count;
            int tri = i * 12;
            triangles[tri] = i * 2;
            triangles[tri + 1] = i * 2 + 1;
            triangles[tri + 2] = next * 2;
            triangles[tri + 3] = next * 2;
            triangles[tri + 4] = i * 2 + 1;
            triangles[tri + 5] = next * 2 + 1;
            triangles[tri + 6] = i * 2;
            triangles[tri + 7] = next * 2;
            triangles[tri + 8] = i * 2 + 1;
            triangles[tri + 9] = next * 2;
            triangles[tri + 10] = next * 2 + 1;
            triangles[tri + 11] = i * 2 + 1;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject rail = new GameObject(name);
        rail.transform.SetParent(boundariesParent);
        rail.AddComponent<MeshFilter>().sharedMesh = mesh;
        rail.AddComponent<MeshRenderer>().sharedMaterial = boundaryMaterial;
        rail.AddComponent<MeshCollider>().sharedMesh = mesh;
    }

    private void CreateEmptyMarker(string name, Vector3 position, Vector3 forward, Transform parent)
    {
        GameObject marker = new GameObject(name);
        marker.transform.SetParent(parent);
        marker.transform.position = position + Vector3.up * 0.35f;
        marker.transform.rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
        BoxCollider trigger = marker.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(roadWidth + 6f, 5f, 4f);
        trigger.center = Vector3.up * 1.6f;

        if (parent == checkpointsParent)
        {
            CheckpointTrigger checkpoint = marker.AddComponent<CheckpointTrigger>();
            checkpoint.checkpointIndex = ExtractCheckpointIndex(name);
        }
        else if (parent == sectorMarkersParent)
        {
            SectorTrigger sector = marker.AddComponent<SectorTrigger>();
            sector.sectorIndex = name.Contains("Sector_2") ? 1 : 2;
        }
    }

    private int ExtractCheckpointIndex(string markerName)
    {
        string[] parts = markerName.Split('_');
        if (parts.Length > 1 && int.TryParse(parts[1], out int index)) return index;
        return 1;
    }

    private void CreateMarkerLine(string name, Vector3 center, Vector3 forward, float width, Material mat, Transform parent, float height, float depth)
    {
        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marker.name = name;
        marker.transform.SetParent(parent);
        marker.transform.position = center + Vector3.up * height;
        marker.transform.rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
        marker.transform.localScale = new Vector3(width, 0.12f, depth);
        marker.GetComponent<Renderer>().sharedMaterial = mat;
        Collider collider = marker.GetComponent<Collider>();
        if (collider != null) DestroyImmediateSafe(collider);
    }

    private Vector3 GetForwardAtName(string sectionName)
    {
        for (int i = 0; i < ControlPoints.Count - 1; i++)
        {
            if (ControlPoints[i].sectionName == sectionName) return GetForwardAtControlPoint(i);
        }
        return Vector3.forward;
    }

    public Vector3 GetStartForward()
    {
        if (ControlPoints.Count < 2) EnsureControlPoints();
        if (ControlPoints.Count < 2) return Vector3.forward;

        Vector3 forward = ControlPoints[1].position - ControlPoints[0].position;
        forward.y = 0f;
        return forward.sqrMagnitude > 0.001f ? forward.normalized : Vector3.forward;
    }

    private Vector3 GetForwardAtControlPoint(int index)
    {
        int count = ControlPoints.Count - 1;
        Vector3 prev = ControlPoints[PositiveModulo(index - 1, count)].position;
        Vector3 next = ControlPoints[PositiveModulo(index + 1, count)].position;
        return (next - prev).normalized;
    }

    private string SanitizeName(string raw)
    {
        return raw.Replace(" / ", "_").Replace(" ", "_").Replace("-", "_");
    }

    private void EnsureMaterials()
    {
        asphaltMaterial = GetOrCreateMaterial("Asphalt", new Color(0.035f, 0.035f, 0.04f));
        grassMaterial = GetOrCreateMaterial("Grass", new Color(0.025f, 0.18f, 0.055f));
        curbRedMaterial = GetOrCreateMaterial("CurbRed", new Color(0.85f, 0.03f, 0.025f));
        curbWhiteMaterial = GetOrCreateMaterial("CurbWhite", new Color(0.92f, 0.92f, 0.88f));
        lineWhiteMaterial = GetOrCreateMaterial("LineWhite", Color.white);
        runoffMaterial = GetOrCreateMaterial("Runoff", new Color(0.46f, 0.45f, 0.39f));
        checkpointMaterial = GetOrCreateMaterial("CheckpointDebug", new Color(1f, 0.82f, 0.0f));
        sectorMaterial = GetOrCreateMaterial("SectorMarker", new Color(0.0f, 0.75f, 1f));
        boundaryMaterial = GetOrCreateMaterial("BoundaryDebug", new Color(0.7f, 0.1f, 0.8f));
    }

    private Material GetOrCreateMaterial(string materialName, Color color)
    {
#if UNITY_EDITOR
        const string materialFolder = "Assets/_Game/Materials";
        if (!AssetDatabase.IsValidFolder("Assets/_Game")) AssetDatabase.CreateFolder("Assets", "_Game");
        if (!AssetDatabase.IsValidFolder(materialFolder)) AssetDatabase.CreateFolder("Assets/_Game", "Materials");
        string path = materialFolder + "/" + materialName + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.name = materialName;
        mat.color = color;
        AssetDatabase.CreateAsset(mat, path);
        AssetDatabase.SaveAssets();
        return mat;
#else
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.name = materialName;
        mat.color = color;
        return mat;
#endif
    }
}
