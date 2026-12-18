using UnityEngine;
using EzySlice;

public class MeshCutter : MonoBehaviour
{
    public Material cutMaterial;

    public void Slice(Vector3 position, Vector3 normal)
    {
        SlicedHull hull = gameObject.Slice(position, normal, cutMaterial);

        if (hull != null)
        {
            GameObject upperHull = hull.CreateUpperHull(gameObject, cutMaterial);
            GameObject lowerHull = hull.CreateLowerHull(gameObject, cutMaterial);

            SetupHull(upperHull);
            SetupHull(lowerHull);

            Destroy(gameObject);
        }
    }

    private void SetupHull(GameObject obj)
    {
        obj.layer = gameObject.layer;
        obj.tag = gameObject.tag;

        obj.AddComponent<MeshCollider>().convex = true;
        obj.AddComponent<Rigidbody>();
    }
}
