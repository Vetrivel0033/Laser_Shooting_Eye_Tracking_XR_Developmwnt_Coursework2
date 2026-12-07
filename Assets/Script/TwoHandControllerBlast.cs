using UnityEngine;

public class TwoHandControllerBlast : MonoBehaviour
{
    [Header("Controller Tracking")]
    [SerializeField] private Transform leftControllerAnchor;
    [SerializeField] private Transform rightControllerAnchor;

    [Header("Blast Visuals")]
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

    [Header("Audio")]
    [SerializeField] private AudioSource chargingAudioSource;
    [SerializeField] private AudioSource releaseAudioSource;
    [SerializeField] private AudioClip chargingSound;
    [SerializeField] private AudioClip releaseSound;
    [SerializeField, Range(0f, 1f)] private float audioVolume = 0.5f;

    private float chargeAmount;
    private Vector3 orbStartingScale;
    private bool chargingSoundStarted;
    private bool releaseSoundPlayed;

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
            if (chargingAudioSource == null)
            {
                chargingAudioSource = chargeOrb.GetComponent<AudioSource>();
                if (chargingAudioSource == null)
                    chargingAudioSource = chargeOrb.gameObject.AddComponent<AudioSource>();
            }

            chargeOrb.gameObject.SetActive(false);
        }

        if (chargingAudioSource != null)
        {
            chargingAudioSource.playOnAwake = false;
            chargingAudioSource.spatialBlend = 1f;
            chargingAudioSource.minDistance = 0.5f;
            chargingAudioSource.maxDistance = 12f;
        }

        if (chargingAudioSource != null)
        {
            chargingAudioSource.playOnAwake = false;
            chargingAudioSource.loop = true;
            chargingAudioSource.Stop();
        }

        if (releaseAudioSource == null)
            releaseAudioSource = GetComponent<AudioSource>();
        if (releaseAudioSource == null)
            releaseAudioSource = gameObject.AddComponent<AudioSource>();

        if (releaseAudioSource != null)
        {
            releaseAudioSource.playOnAwake = false;
            releaseAudioSource.spatialBlend = 0f;
        }
    }

    private void Update()
    {
        if (leftControllerAnchor == null || rightControllerAnchor == null)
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
            (leftControllerAnchor.position - rightControllerAnchor.position).sqrMagnitude;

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
            (leftControllerAnchor.position + rightControllerAnchor.position) * 0.5f;

        if (chargeOrb != null)
        {
            chargeOrb.gameObject.SetActive(true);
            chargeOrb.position = beamStart;
            chargeOrb.localScale = orbStartingScale *
                Mathf.Lerp(0.15f, 1f, chargeAmount);
        }

        if (!chargingSoundStarted && chargeAmount < 1f)
        {
            if (chargingAudioSource != null && chargingSound != null)
            {
                chargingAudioSource.clip = chargingSound;
                chargingAudioSource.volume = audioVolume;
                chargingAudioSource.Play();
            }

            chargingSoundStarted = true;
        }

        bool fullyCharged = chargeAmount >= 1f;

        if (fullyCharged && !releaseSoundPlayed)
        {
            StopChargingSound();

            if (releaseAudioSource != null && releaseSound != null)
                releaseAudioSource.PlayOneShot(releaseSound, audioVolume);

            releaseSoundPlayed = true;
        }

        if (blastBeam != null)
            blastBeam.enabled = fullyCharged;

        if (!fullyCharged || blastBeam == null)
            return;

        Quaternion averageControllerRotation = Quaternion.Slerp(
            leftControllerAnchor.rotation,
            rightControllerAnchor.rotation,
            0.5f
        );
        Vector3 blastDirection = averageControllerRotation * Vector3.forward;

        blastBeam.SetPosition(0, beamStart);
        blastBeam.SetPosition(
            1,
            beamStart + blastDirection * beamLength
        );

        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        blastBeam.widthMultiplier = beamWidth * pulse;
    }

    private void StopBlast()
    {
        chargeAmount = 0f;
        StopChargingSound();
        releaseSoundPlayed = false;

        if (blastBeam != null)
            blastBeam.enabled = false;

        if (chargeOrb != null)
            chargeOrb.gameObject.SetActive(false);
    }

    private void StopChargingSound()
    {
        if (chargingAudioSource != null && chargingSoundStarted)
            chargingAudioSource.Stop();

        chargingSoundStarted = false;
    }

    private void OnDisable()
    {
        StopBlast();
    }
}
