using UnityEngine;

public class TwoHandChargeBlast : MonoBehaviour
{
    [Header("Tracking")]
    [SerializeField] private Transform centerEyeAnchor;
    [SerializeField] private Transform leftHandAnchor;
    [SerializeField] private Transform rightHandAnchor;

    [Header("Visuals")]
    [SerializeField] private LineRenderer blastBeam;
    [SerializeField] private Transform chargeOrb;

    [Header("Settings")]
    [SerializeField, Range(0f, 1f)] private float gripThreshold = 0.75f;
    [SerializeField] private float handsTogetherDistance = 0.35f;
    [SerializeField] private float chargeDuration = 1.5f;
    [SerializeField] private float beamLength = 15f;
    [SerializeField] private float beamWidth = 0.12f;
    [SerializeField] private float pulseAmount = 0.05f;
    [SerializeField] private float pulseSpeed = 8f;

    private float chargeAmount;
    private Vector3 orbStartingScale;

    private void Awake()
    {
        if (blastBeam != null)
        {
            blastBeam.useWorldSpace = true;
            blastBeam.positionCount = 2;
            blastBeam.enabled = false;
        }

        if (chargeOrb != null)
        {
            orbStartingScale = chargeOrb.localScale;
            chargeOrb.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (centerEyeAnchor == null ||
            leftHandAnchor == null ||
            rightHandAnchor == null)
        {
            StopBlast();
            return;
        }

        float leftGrip =
            OVRInput.Get(OVRInput.RawAxis1D.LHandTrigger);
        float rightGrip =
            OVRInput.Get(OVRInput.RawAxis1D.RHandTrigger);

        bool bothGripsHeld =
            leftGrip >= gripThreshold &&
            rightGrip >= gripThreshold;

        float maxDistanceSquared =
            handsTogetherDistance * handsTogetherDistance;
        float handDistanceSquared =
            (leftHandAnchor.position - rightHandAnchor.position).sqrMagnitude;

        bool handsTogether = handDistanceSquared <= maxDistanceSquared;

        if (!bothGripsHeld || !handsTogether)
        {
            StopBlast();
            return;
        }

        float safeChargeDuration = Mathf.Max(0.01f, chargeDuration);
        chargeAmount = Mathf.MoveTowards(
            chargeAmount,
            1f,
            Time.deltaTime / safeChargeDuration
        );

        Vector3 beamStart =
            (leftHandAnchor.position + rightHandAnchor.position) * 0.5f;

        if (chargeOrb != null)
        {
            chargeOrb.gameObject.SetActive(true);
            chargeOrb.position = beamStart;
            chargeOrb.localScale = orbStartingScale *
                Mathf.Lerp(0.15f, 1f, chargeAmount);
        }

        if (blastBeam == null)
            return;

        bool fullyCharged = chargeAmount >= 1f;
        blastBeam.enabled = fullyCharged;

        if (!fullyCharged)
            return;

        blastBeam.SetPosition(0, beamStart);
        blastBeam.SetPosition(
            1,
            beamStart + centerEyeAnchor.forward * beamLength
        );

        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        blastBeam.widthMultiplier = beamWidth * pulse;
    }

    private void StopBlast()
    {
        chargeAmount = 0f;

        if (blastBeam != null)
            blastBeam.enabled = false;

        if (chargeOrb != null)
            chargeOrb.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        StopBlast();
    }
}
