using UnityEngine;

public class IngredientChop : MonoBehaviour
{
    [Header("Chop Settings")]
    public GameObject choppedVersion; // The prefab to spawn when chopped

    private void OnTriggerEnter(Collider other)
    {
        // Check if touching the knife
        if (other.CompareTag("Knife"))
        {
            Chop();
        }
    }

    void Chop()
    {
        // Spawn the chopped version at the same spot
        Instantiate(choppedVersion, transform.position, transform.rotation);

        // Destroy the whole version
        Destroy(gameObject);
    }
}
