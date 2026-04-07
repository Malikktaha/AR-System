#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class FlattenTool
{
    [MenuItem("Tools/Flatten Selected")]
    static void FlattenSelected()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
        {
            Debug.Log("Please select a GameObject first");
            return;
        }

        Transform parent = selected.transform;
        List<Transform> allChildren = new List<Transform>();

        CollectAllChildren(parent, allChildren);

        foreach (Transform child in allChildren)
        {
            if (child.parent != parent)
            {
                child.SetParent(parent);
            }
        }

        Debug.Log("Flattened " + allChildren.Count + " objects");
    }

    static void CollectAllChildren(Transform parent, List<Transform> allChildren)
    {
        foreach (Transform child in parent)
        {
            allChildren.Add(child);
            CollectAllChildren(child, allChildren);
        }
    }
}
#endif