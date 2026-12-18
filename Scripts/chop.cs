using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ChoppingInteraction : XRGrabInteractable
{
    [Header("Chopping Settings")]
    public GameObject choppedIngredient; // Sliced version prefab
    public AudioClip chopSound; // Add this!
    public float chopForceThreshold = 2f;

    private Rigidbody rb;
    private Vector3 lastPosition;
    private float speed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        speed = (transform.position - lastPosition).magnitude / Time.deltaTime;
        lastPosition = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Choppable") && speed > chopForceThreshold)
        {
            ChopIngredient(other.gameObject);
        }
    }

    void ChopIngredient(GameObject ingredient)
    {
        Instantiate(choppedIngredient, ingredient.transform.position, ingredient.transform.rotation);
        Destroy(ingredient);

        // Play sound safely
        if (chopSound != null)
            AudioSource.PlayClipAtPoint(chopSound, transform.position);

        // Haptic feedback on the hand controller holding this
        if (selectingInteractor is XRBaseControllerInteractor controllerInteractor)
        {
            controllerInteractor.xrController.SendHapticImpulse(0.5f, 0.2f);
        }
    }
}
