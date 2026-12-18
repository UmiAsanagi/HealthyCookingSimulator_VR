using UnityEngine;
using EzySlice;

public class KnifeCutter : MonoBehaviour
{
    public Material cutMaterial;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Sliceable"))
        {
            MeshCutter cutter = other.GetComponent<MeshCutter>();
            if (cutter != null)
            {
                cutter.Slice(transform.position, transform.up);
            }
        }
    }
}

