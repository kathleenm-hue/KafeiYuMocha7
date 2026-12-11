
using UnityEngine;
using System.Collections.Generic;

public class InteractableOutline : MonoBehaviour
{
    [Header("Material do contorno")]
    public Material outlineMaterial;

    private Renderer[] renderers;
    private readonly Dictionary<Renderer, Material[]> originalMaterials =
        new Dictionary<Renderer, Material[]>();

    private bool outlineActive;

    void Awake()
    {
        // Procura Renderers no objeto e em todos os filhos.
        renderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer rend in renderers)
        {
            if (rend == null)
                continue;

            originalMaterials[rend] = rend.sharedMaterials;
        }

        if (renderers.Length == 0)
        {
            Debug.LogWarning(
                "Nenhum Renderer encontrado em: " + gameObject.name
            );
        }
    }

    public void ShowOutline()
    {
        if (outlineActive || outlineMaterial == null)
            return;

        foreach (Renderer rend in renderers)
        {
            if (rend == null)
                continue;

            Material[] original = originalMaterials[rend];

            Material[] newMaterials =
                new Material[original.Length + 1];

            original.CopyTo(newMaterials, 0);

            newMaterials[newMaterials.Length - 1] = outlineMaterial;

            rend.sharedMaterials = newMaterials;
        }

        outlineActive = true;
    }

    public void HideOutline()
    {
        if (!outlineActive)
            return;

        foreach (Renderer rend in renderers)
        {
            if (rend == null)
                continue;

            if (originalMaterials.TryGetValue(
                rend, out Material[] original))
            {
                rend.sharedMaterials = original;
            }
        }

        outlineActive = false;
    }

    void OnDisable()
    {
        HideOutline();
    }
}
