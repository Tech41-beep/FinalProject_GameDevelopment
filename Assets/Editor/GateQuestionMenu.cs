using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Adds a menu item that puts a GateQuestionManager and its 3 answer gates into the open scene.
public static class GateQuestionMenu
{
    [MenuItem("Tools/Gate Questions/Create Gate Question Manager With 3 Gates")]
    static void Create()
    {
        var existing = Object.FindFirstObjectByType<GateQuestionManager>();
        if (existing != null)
        {
            Selection.activeGameObject = existing.gameObject;
            EditorUtility.DisplayDialog("Gate Questions",
                "This scene already has a GateQuestionManager. It is now selected.", "OK");
            return;
        }

        var go = new GameObject("GateQuestionManager");
        Undo.RegisterCreatedObjectUndo(go, "Create Gate Question Manager");
        var qm = go.AddComponent<GateQuestionManager>();

        // Use the project's Khmer font file (Battambang or any font with "Khmer" in its name).
        foreach (string term in new[] { "Battambang-Regular t:Font", "Khmer t:Font" })
        {
            string[] guids = AssetDatabase.FindAssets(term);
            if (guids.Length == 0) continue;
            qm.khmerSourceFont = AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(guids[0]));
            break;
        }

        // Put the gates ahead of the player (the player runs along +Z), on the ground.
        var pc = Object.FindFirstObjectByType<PlayerController>();
        GameObject player = pc != null ? pc.gameObject : GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector3 pos = player.transform.position + Vector3.forward * 12f;
            float feetY = player.transform.position.y;
            var cc = player.GetComponent<CharacterController>();
            if (cc != null) feetY += cc.center.y - cc.height * 0.5f;

            if (Physics.Raycast(pos + Vector3.up * 20f, Vector3.down, out RaycastHit hit, 60f))
                pos.y = hit.point.y;
            else
                pos.y = feetY;

            go.transform.SetPositionAndRotation(pos, Quaternion.identity);
        }

        qm.CreateGates();

        EditorSceneManager.MarkSceneDirty(go.scene);
        Selection.activeGameObject = go;
    }
}
