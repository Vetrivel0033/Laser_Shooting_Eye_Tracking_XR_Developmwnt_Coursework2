using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class TelekinesisPower : MonoBehaviour
{
    public enum Hand { Left, Right }
    public enum ActivationButton { Grip, IndexTrigger }

    [Header("Controller")]
    [SerializeField] private Transform controllerAnchor;
    [SerializeField] private Hand hand = Hand.Right;
    [SerializeField] private ActivationButton activationButton = ActivationButton.Grip;

    [Header("Ray")]
    [SerializeField] private LineRenderer rayRenderer;
    [SerializeField, Min(0.1f)] private float maximumRayDistance = 10f;
    [SerializeField] private LayerMask grabbableLayers = ~0;
    [SerializeField, Min(0.001f)] private float rayWidth = 0.012f;
    [SerializeField] private Color idleRayColor = Color.red;
    [SerializeField] private Color targetRayColor = Color.yellow;
    [SerializeField] private Color holdingRayColor = new Color(1f, 0.25f, 0.05f, 1f);

    [Header("Object Control")]
    [SerializeField, Min(0f)] private float liftHeight = 0.5f;
    [SerializeField, Min(0.1f)] private float holdDistance = 2f;
    [SerializeField, Min(0.1f)] private float objectMoveSpeed = 5f;
    [SerializeField, Min(0f)] private float maximumHoldDuration = 5f;
    [SerializeField, Min(0f)] private float throwForce = 8f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip activationSound;
    [SerializeField] private AudioClip grabSound;
    [SerializeField] private AudioClip holdSound;
    [SerializeField] private AudioClip releaseSound;
    [SerializeField, Range(0f, 1f)] private float audioVolume = 0.5f;

    private TelekinesisGrabbable currentTarget;
    private TelekinesisGrabbable heldObject;
    private float holdTimer;
    private bool holdSoundPlaying;
    private bool skipInitialActivationSound = true;

    private void Reset()
    {
        rayRenderer = GetComponent<LineRenderer>();
    }

    private void Awake()
    {
        if (rayRenderer == null)
            rayRenderer = GetComponent<LineRenderer>();

        if (audioSource != null)
            audioSource.playOnAwake = false;

        if (controllerAnchor == null)
        {
            string anchorName = hand == Hand.Left ? "LeftHandAnchor" : "RightHandAnchor";
            GameObject anchorObject = GameObject.Find(anchorName);
            if (anchorObject != null)
                controllerAnchor = anchorObject.transform;
        }

        if (audioSource == null && controllerAnchor != null)
        {
            audioSource = controllerAnchor.GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = controllerAnchor.gameObject.AddComponent<AudioSource>();
        }

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.volume = audioVolume;
            audioSource.spatialBlend = 1f;
            audioSource.minDistance = 0.5f;
            audioSource.maxDistance = 8f;
        }

        rayRenderer.positionCount = 2;
        rayRenderer.useWorldSpace = true;
        rayRenderer.startWidth = rayWidth;
        rayRenderer.endWidth = rayWidth;
        rayRenderer.enabled = false;
    }

    private void Update()
    {
        if (controllerAnchor == null || rayRenderer == null)
            return;

        UpdateTargetRay();

        if (heldObject != null)
        {
            holdTimer += Time.deltaTime;
            float holdLimit = heldObject.MaxHoldDurationOverride > 0f
                ? heldObject.MaxHoldDurationOverride
                : maximumHoldDuration;

            if (WasButtonReleased() || (holdLimit > 0f && holdTimer >= holdLimit))
                ReleaseHeldObject();

            return;
        }

        if (WasButtonPressed() && currentTarget != null && currentTarget.TryBeginGrab())
        {
            heldObject = currentTarget;
            holdTimer = 0f;
            StartHoldSound();
            PlayOneShot(grabSound);
        }
    }

    private void FixedUpdate()
    {
        if (heldObject == null || heldObject.Body == null || controllerAnchor == null)
            return;

        Vector3 holdPosition = controllerAnchor.position
            + controllerAnchor.forward * holdDistance
            + Vector3.up * liftHeight;

        Vector3 nextPosition = Vector3.MoveTowards(
            heldObject.Body.position,
            holdPosition,
            objectMoveSpeed * Time.fixedDeltaTime);

        heldObject.Body.MovePosition(nextPosition);
    }

    private void UpdateTargetRay()
    {
        Vector3 rayStart = controllerAnchor.position;
        Vector3 rayDirection = controllerAnchor.forward;
        Vector3 rayEnd = rayStart + rayDirection * maximumRayDistance;
        currentTarget = null;

        if (Physics.Raycast(rayStart, rayDirection, out RaycastHit hit,
                maximumRayDistance, grabbableLayers, QueryTriggerInteraction.Ignore))
        {
            rayEnd = hit.point;
            currentTarget = hit.collider.GetComponentInParent<TelekinesisGrabbable>();

            if (currentTarget != null && !currentTarget.CanBeGrabbed)
                currentTarget = null;
        }

        rayRenderer.SetPosition(0, rayStart);
        rayRenderer.SetPosition(1, rayEnd);
        Color rayColor = heldObject != null
            ? holdingRayColor
            : currentTarget != null ? targetRayColor : idleRayColor;
        rayRenderer.startColor = rayColor;
        rayRenderer.endColor = rayColor;
        rayRenderer.startWidth = rayWidth;
        rayRenderer.endWidth = rayWidth;
    }

    private bool WasButtonPressed()
    {
        return OVRInput.GetDown(GetInputButton());
    }

    private bool WasButtonReleased()
    {
        return OVRInput.GetUp(GetInputButton());
    }

    private OVRInput.RawButton GetInputButton()
    {
        if (activationButton == ActivationButton.IndexTrigger)
            return hand == Hand.Left
                ? OVRInput.RawButton.LIndexTrigger
                : OVRInput.RawButton.RIndexTrigger;

        return hand == Hand.Left
            ? OVRInput.RawButton.LHandTrigger
            : OVRInput.RawButton.RHandTrigger;
    }

    private void ReleaseHeldObject()
    {
        if (heldObject != null)
        {
            heldObject.Release(controllerAnchor.forward, throwForce);
            StopHoldSound();
            PlayOneShot(releaseSound);
        }

        heldObject = null;
        holdTimer = 0f;
    }

    private void OnDisable()
    {
        if (heldObject != null)
        {
            heldObject.Release(Vector3.zero, 0f);
            StopHoldSound();
            PlayOneShot(releaseSound);
        }
        else
        {
            StopHoldSound();
        }

        heldObject = null;
        holdTimer = 0f;

        if (rayRenderer != null)
            rayRenderer.enabled = false;
    }

    private void OnEnable()
    {
        if (rayRenderer != null)
            rayRenderer.enabled = true;

        if (skipInitialActivationSound)
        {
            skipInitialActivationSound = false;
            return;
        }

        PlayOneShot(activationSound);
    }

    private void StartHoldSound()
    {
        if (audioSource == null || holdSound == null)
            return;

        audioSource.clip = holdSound;
        audioSource.loop = true;
        audioSource.volume = audioVolume;
        audioSource.Play();
        holdSoundPlaying = true;
    }

    private void StopHoldSound()
    {
        if (!holdSoundPlaying)
            return;

        if (audioSource != null)
            audioSource.Stop();

        holdSoundPlaying = false;
    }

    private void PlayOneShot(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.volume = audioVolume;
            audioSource.PlayOneShot(clip);
        }
    }
}
