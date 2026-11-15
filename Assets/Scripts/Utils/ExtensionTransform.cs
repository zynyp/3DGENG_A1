using UnityEngine;

public static class ExtensionTransform
{
    public static void RecursivelySetLayer(this Transform transform, int layer)
    {
        transform.gameObject.layer = layer;
        foreach (Transform tChild in transform) RecursivelySetLayer(tChild, layer);
    }
}
