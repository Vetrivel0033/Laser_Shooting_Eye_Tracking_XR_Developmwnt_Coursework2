using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class TelekinesisGrabbable : MonoBehaviour
{
    [Header("Grabbable Settings")]
    [SerializeField] private bool canBeGrabbed = true;
    [SerializeField] private Rigidbody objectRigidbody;
    [SerializeField, Min(0f)] private float throwMultiplier = 1f;
    [SerializeField, Min(0f)] private float maxHoldDurationOverride;

    private bool isGrabbed;
    private bool originalIsKinematic;
    private bool originalUseGravity;
    private bool originalDetectCollisions;
    private RigidbodyConstraints originalConstraints;
    private RigidbodyInterpolation originalInterpolation;
    private CollisionDetectionMode originalCollisionDetection;

    public bool CanBeGrabbed => canBeGrabbed;
    public bool IsGrabbed => isGrabbed;
    public Rigidbody Body => objectRigidbody;
    public float ThrowMultiplier => throwMultiplier;
    public float MaxHoldDurationOverride => maxHoldDurationOverride;

    private void Reset()
    {
        objectRigidbody = GetComponent<Rigidbody>();
    }

    private void Awake()
    {
        if (objectRigidbody == null)
            objectRigidbody = GetComponent<Rigidbody>();
    }

    public bool TryBeginGrab()
    {
        if (!canBeGrabbed || objectRigidbody == null || isGrabbed)
            return false;

        originalIsKinematic = objectRigidbody.isKinematic;
        originalUseGravity = objectRigidbody.useGravity;
        originalDetectCollisions = objectRigidbody.detectCollisions;
        originalConstraints = objectRigidbody.constraints;
        originalInterpolation = objectRigidbody.interpolation;
        originalCollisionDetection = objectRigidbody.collisionDetectionMode;

        objectRigidbody.linearVelocity = Vector3.zero;
        objectRigidbody.angularVelocity = Vector3.zero;
        objectRigidbody.useGravity = false;
        objectRigidbody.isKinematic = true;
        isGrabbed = true;
        return true;
    }

    public void Release(Vector3 throwDirection, float throwForce)
    {
        if (!isGrabbed || objectRigidbody == null)
            return;

        objectRigidbody.isKinematic = originalIsKinematic;
        objectRigidbody.useGravity = originalUseGravity;
        objectRigidbody.detectCollisions = originalDetectCollisions;
        objectRigidbody.constraints = originalConstraints;
        objectRigidbody.interpolation = originalInterpolation;
        objectRigidbody.collisionDetectionMode = originalCollisionDetection;
        isGrabbed = false;

        if (!originalIsKinematic && throwForce > 0f && throwDirection.sqrMagnitude > 0f)
        {
            Vector3 impulse = throwDirection.normalized * throwForce * throwMultiplier;
            objectRigidbody.AddForce(impulse, ForceMode.Impulse);
        }
    }

    private void OnDisable()
    {
        if (isGrabbed)
            Release(Vector3.zero, 0f);
    }
}

