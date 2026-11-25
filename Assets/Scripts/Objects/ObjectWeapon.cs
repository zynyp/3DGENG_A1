using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Rendering;

public class ObjectWeapon : MonoBehaviour
{
    public DataWeapon data;

    [NonSerialized] public int nBullets;
    [NonSerialized] public float opacitySeeThrough;

    private MeshRenderer[] renderers;

    private Dictionary<MeshRenderer, Material[]> materialsOrig;
    private List<Material>                       materialsCopy;

    private bool isSeeThrough;

    private void Start()
    {
        nBullets = data.nBulletsMax;

        renderers = GetComponentsInChildren<MeshRenderer>(true);

        materialsOrig = new();
        materialsCopy = new();

        isSeeThrough = false;

        foreach (MeshRenderer renderer in renderers) materialsOrig[renderer] = renderer.sharedMaterials;
    }

    public void MakeSeeThrough()
    {
        if (isSeeThrough) return;
        isSeeThrough = true;

        foreach (Material material in materialsCopy) Destroy(material);
        materialsCopy.Clear();

        foreach (MeshRenderer renderer in renderers)
        {
            foreach (Material material in renderer.materials)
            {
                material.SetFloat("_Surface", 1.0f);

                material.SetInt("_SrcBlend", (int)BlendMode.        SrcAlpha);
                material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);

                material.SetInt("_ZWrite", 0);

                material. EnableKeyword("_SURFACE_TYPE_TRANSPARENT");

                material.renderQueue = (int)RenderQueue.Transparent;

                material.color = material.color.WithA(opacitySeeThrough);

                materialsCopy.Add(material);
            }
        }
    }

    public void MakeOpaque()
    {
        if (!isSeeThrough) return;
        isSeeThrough = false;
        
        foreach (MeshRenderer renderer in renderers)
            if (materialsOrig.TryGetValue(renderer, out Material[] materials)) renderer.sharedMaterials = materials;

        foreach (Material material in materialsCopy) Destroy(material);
        materialsCopy.Clear();
    }
}
