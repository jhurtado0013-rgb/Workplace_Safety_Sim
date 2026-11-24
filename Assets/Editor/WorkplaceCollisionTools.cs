// Workplace_Safety_Sim: editor-only collider maintenance for the main workplace scene.
// No changes are made to imported asset-pack prefabs or tutorial/demo scenes.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class WorkplaceCollisionTools
{
    private const string MainScenePath = "Assets/_3DStealthGame/Scenes/Main.unity";

    [MenuItem("Tools/Workplace Safety/1 - Audit obstacle colliders")]
    private static void Audit()
    {
        Scene scene;
        if (!TryGetMainScene(out scene)) return;

        List<GameObject> candidates = FindObstacleObjects(scene);
        List<string> missing = new List<string>();
        int alreadyProtected = 0;
        foreach (GameObject go in candidates)
        {
            if (HasSolidCollider(go))
                alreadyProtected++;
            else
                missing.Add(GetHierarchyPath(go.transform));
        }

        Debug.Log("[Workplace Safety] Obstacle audit: " + candidates.Count +
                  " candidate objects; " + alreadyProtected + " already protected; " +
                  missing.Count + " missing solid colliders.");
        foreach (string path in missing)
            Debug.LogWarning("[Workplace Safety] Missing collider: " + path);

        EditorUtility.DisplayDialog("Workplace Safety Collider Audit",
            candidates.Count + " candidate objects\n" +
            alreadyProtected + " already have non-trigger colliders\n" +
            missing.Count + " need a collider\n\n" +
            "See the Unity Console for individual object paths.", "OK");
    }

    [MenuItem("Tools/Workplace Safety/2 - Add missing Box Colliders and save")]
    private static void AddMissingColliders()
    {
        Scene scene;
        if (!TryGetMainScene(out scene)) return;

        List<GameObject> candidates = FindObstacleObjects(scene);
        int added = 0, skipped = 0, noMesh = 0;

        foreach (GameObject go in candidates)
        {
            if (HasSolidCollider(go))
            {
                skipped++;
                continue;
            }

            Bounds localBounds;
            if (!TryGetLocalMeshBounds(go, out localBounds))
            {
                noMesh++;
                Debug.LogWarning("[Workplace Safety] No mesh bounds for: " + GetHierarchyPath(go.transform));
                continue;
            }

            BoxCollider collider = Undo.AddComponent<BoxCollider>(go);
            collider.center = localBounds.center;
            Vector3 size = localBounds.size;
            collider.size = new Vector3(Mathf.Max(size.x, 0.05f),
                                        Mathf.Max(size.y, 0.05f),
                                        Mathf.Max(size.z, 0.05f));
            collider.isTrigger = false;
            collider.enabled = true;
            EditorUtility.SetDirty(go);
            added++;
            Debug.Log("[Workplace Safety] Added BoxCollider: " + GetHierarchyPath(go.transform));
        }

        if (added > 0)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
            {
                Debug.LogError("[Workplace Safety] The scene could not be saved. Please save manually.");
            }
        }

        Debug.Log("[Workplace Safety] Finished: " + added + " added, " +
                  skipped + " already protected, " + noMesh + " without a usable mesh.");
        EditorUtility.DisplayDialog("Collider Setup Complete",
            "Added: " + added + " Box Collider(s)\n" +
            "Already protected: " + skipped + "\n" +
            "No usable mesh: " + noMesh + "\n\n" +
            "Press Play and test the chairs, tables, cones, and boxes.", "OK");
    }

    private static bool TryGetMainScene(out Scene scene)
    {
        scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.path != MainScenePath)
        {
            EditorUtility.DisplayDialog("Open the Main scene first",
                "In Unity's Project panel, open:\n" + MainScenePath +
                "\n\nThen run this menu item again. " +
                "This tool intentionally does not modify the tutorial scenes.", "OK");
            return false;
        }
        return true;
    }

    private static List<GameObject> FindObstacleObjects(Scene scene)
    {
        List<GameObject> result = new List<GameObject>();
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
            {
                GameObject go = transform.gameObject;
                // These two chair meshes were manually added as children of prefab
                // instances in Main.unity and have no collider of their own.
                bool manuallyAddedChair = go.name == "SM_Chair_LOD0 (1)" &&
                                          go.GetComponent<MeshFilter>() != null;

                // Only work on roots of prefab instances (not all render pieces
                // inside a multi-mesh chair/table prefab).
                bool prefabRoot = PrefabUtility.IsAnyPrefabInstanceRoot(go);
                if (!manuallyAddedChair && !prefabRoot) continue;

                string name = go.name.ToLowerInvariant();
                Object source = PrefabUtility.GetCorrespondingObjectFromSource(go);
                string prefabPath = source ? AssetDatabase.GetAssetPath(source).ToLowerInvariant() : "";
                string prefabName = Path.GetFileNameWithoutExtension(prefabPath);
                string identifier = name + " " + prefabName;

                bool isChair = identifier.Contains("chair");
                bool isTableOrDesk = (identifier.Contains("table") &&
                                      !identifier.Contains("tablet") &&
                                      !identifier.Contains("tablenumber")) ||
                                     identifier.Contains("desk");
                bool isCone = identifier.Contains("traffic_cone") ||
                              identifier.Contains("traffic cone");
                bool isBox = identifier.Contains("cardboardbox") ||
                             name == "box" || name.StartsWith("box (") ||
                             prefabName == "box" || prefabName.StartsWith("box_");

                if (manuallyAddedChair || isChair || isTableOrDesk || isCone || isBox)
                    result.Add(go);
            }
        }
        return result;
    }

    private static bool HasSolidCollider(GameObject go)
    {
        // For explicitly added chair meshes, check just the mesh itself;
        // other chair parts on its prefab parent are not a substitute.
        if (go.name == "SM_Chair_LOD0 (1)" &&
            go.GetComponent<MeshFilter>() != null)
        {
            foreach (Collider c in go.GetComponents<Collider>())
                if (c && c.enabled && !c.isTrigger) return true;
            return false;
        }
        foreach (Collider c in go.GetComponentsInChildren<Collider>(true))
            if (c && c.enabled && !c.isTrigger) return true;
        return false;
    }

    private static bool TryGetLocalMeshBounds(GameObject go, out Bounds bounds)
    {
        bounds = new Bounds(Vector3.zero, Vector3.zero);
        bool initialized = false;
        Matrix4x4 toRoot = go.transform.worldToLocalMatrix;
        foreach (MeshFilter filter in go.GetComponentsInChildren<MeshFilter>(true))
        {
            if (!filter || !filter.sharedMesh) continue;
            Matrix4x4 meshToRoot = toRoot * filter.transform.localToWorldMatrix;
            Bounds meshBounds = filter.sharedMesh.bounds;
            Vector3 min = meshBounds.min;
            Vector3 max = meshBounds.max;
            for (int x = 0; x < 2; x++)
            for (int y = 0; y < 2; y++)
            for (int z = 0; z < 2; z++)
            {
                Vector3 point = meshToRoot.MultiplyPoint3x4(new Vector3(
                    x == 0 ? min.x : max.x,
                    y == 0 ? min.y : max.y,
                    z == 0 ? min.z : max.z));
                if (!initialized)
                {
                    bounds = new Bounds(point, Vector3.zero);
                    initialized = true;
                }
                else bounds.Encapsulate(point);
            }
        }
        return initialized;
    }

    private static string GetHierarchyPath(Transform transform)
    {
        string path = transform.name;
        while (transform.parent != null)
        {
            transform = transform.parent;
            path = transform.name + "/" + path;
        }
        return path;
    }
}
