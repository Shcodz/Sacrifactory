using UnityEngine;

public class ThirdPersonGrabThrow : MonoBehaviour
{
    [Header("Settings")]
    public Transform holdPoint;        // Where the object is held in front of the player
    public float grabRange = 3f;       // Max distance to grab objects
    public float moveSpeed = 10f;      // How fast the object moves to hold point
    public float rotationSpeed = 10f;  // How fast the object rotates to match hold point
    public float throwForce = 600f;    // Force applied when throwing
    public LayerMask grabbableMask;    // Assign "Player and Ground" layer
    public float sphereRadius = 0.5f;  // SphereCast radius for detecting objects

    private Rigidbody grabbedObject;
    private Outline grabbedOutline;

    void Update()
    {
        // Grab or throw
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (grabbedObject == null)
            {
                TryGrab();
            }
            else
            {
                ThrowObject();
            }
        }
    }

    void FixedUpdate()
    {
        if (grabbedObject != null)
        {
            // Move object smoothly to hold point
            Vector3 direction = holdPoint.position - grabbedObject.position;
            grabbedObject.linearVelocity = direction * moveSpeed;

            // Rotate object to match hold point
            grabbedObject.MoveRotation(Quaternion.Slerp(
                grabbedObject.rotation,
                holdPoint.rotation,
                rotationSpeed * Time.fixedDeltaTime));
        }
    }

    void LateUpdate()
    {
        // Keep hold point in front of player and rotate with player
        if (holdPoint != null)
        {
            holdPoint.position = transform.position + transform.forward * 2f + Vector3.up * 1.5f; // in front & chest height
            holdPoint.rotation = transform.rotation;
        }
    }

    void TryGrab()
    {
        // Find nearby grabbable objects using a sphere
        Collider[] hits = Physics.OverlapSphere(transform.position + transform.forward, grabRange, grabbableMask);

        foreach (Collider hit in hits)
        {
            Rigidbody rb = hit.attachedRigidbody;
            if (rb != null)
            {
                grabbedObject = rb;
                grabbedObject.useGravity = false;
                grabbedObject.constraints = RigidbodyConstraints.FreezeRotation;

                // Cache the outline component (should already be enabled)
                grabbedOutline = grabbedObject.GetComponent<Outline>();

                return; // Grab only one object
            }
        }
    }

    void ThrowObject()
    {
        if (grabbedObject == null) return;

        // Re-enable physics
        grabbedObject.useGravity = true;
        grabbedObject.constraints = RigidbodyConstraints.None;

        // Apply throw force forward
        grabbedObject.AddForce((holdPoint.position - transform.position).normalized * throwForce, ForceMode.Impulse);

        // Clear references
        grabbedObject = null;
        grabbedOutline = null;
    }

    // Optional: visualize grab range in editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + transform.forward, grabRange);
    }
}
