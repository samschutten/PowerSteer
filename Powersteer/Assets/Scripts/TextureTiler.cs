using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class TextureTiler : MonoBehaviour
{
    [SerializeField] private float sizeScalar = 5;

    void Start()
    {
        Renderer rend = GetComponent<Renderer>();
        Bounds bounds = rend.localBounds;

        float objectLength = bounds.size.z * sizeScalar;

        rend.materials[1].SetTextureScale("_BaseMap", new(1, objectLength));
    }
}