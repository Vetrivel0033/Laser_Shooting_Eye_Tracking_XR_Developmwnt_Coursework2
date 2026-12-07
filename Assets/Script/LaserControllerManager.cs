using UnityEngine;

public class LaserControllerManager : MonoBehaviour
{
    [SerializeField] private Transform centerEyeAnchor;
    [SerializeField] private Transform leftEyeAnchor;
    [SerializeField] private Transform rightEyeAnchor;

    [SerializeField] private LineRenderer leftLaser;
    [SerializeField] private LineRenderer rightLaser;

    [SerializeField] private SpriteRenderer leftLaserFlare;
    [SerializeField] private SpriteRenderer rightLaserFlare;

    [SerializeField] private float laserLength = 10f;
    [SerializeField] private float baseWidth = 20f;
    [SerializeField] private float pulseAmount = 0.06f;
    [SerializeField] private float pulseSpeed = 2f;

    [Header("Audio")]
    [SerializeField] private AudioSource activationAudioSource;
    [SerializeField] private AudioSource firingAudioSource;
    [SerializeField] private AudioClip activationSound;
    [SerializeField] private AudioClip firingLoopSound;
    [SerializeField, Range(0f, 1f)] private float audioVolume = 0.5f;

    private bool laserWasActive;

    private void Start()
    {
        PrepareLaser(leftLaser);
        PrepareLaser(rightLaser);

        if (activationAudioSource != null)
        {
            activationAudioSource.playOnAwake = false;
        }

        if (firingAudioSource != null)
        {
            firingAudioSource.playOnAwake = false;
            firingAudioSource.loop = true;
            firingAudioSource.volume = audioVolume;
            firingAudioSource.Stop();
        }

        if (leftLaserFlare != null)
            leftLaserFlare.enabled = false;

        if (rightLaserFlare != null)
            rightLaserFlare.enabled = false;
    }

    private void Update()
    {
        bool triggerHeld =
            OVRInput.Get(OVRInput.RawAxis1D.RIndexTrigger) > 0.1f;

        if (triggerHeld && !laserWasActive)
            StartLaserAudio();
        else if (!triggerHeld && laserWasActive)
            StopFiringAudio();

        laserWasActive = triggerHeld;

        UpdateLaser(leftLaser, leftEyeAnchor, leftLaserFlare, triggerHeld);
        UpdateLaser(rightLaser, rightEyeAnchor, rightLaserFlare, triggerHeld);
    }

    private void StartLaserAudio()
    {
        if (activationAudioSource != null && activationSound != null)
            activationAudioSource.PlayOneShot(activationSound, audioVolume);

        if (firingAudioSource != null && firingLoopSound != null)
        {
            firingAudioSource.clip = firingLoopSound;
            firingAudioSource.Play();
        }
    }

    private void StopFiringAudio()
    {
        if (firingAudioSource != null && firingAudioSource.isPlaying)
            firingAudioSource.Stop();
    }

    private void PrepareLaser(LineRenderer laser)
    {
        if (laser == null)
            return;

        laser.useWorldSpace = true;
        laser.positionCount = 2;
        laser.widthMultiplier = baseWidth;
        laser.enabled = false;
    }

    private void UpdateLaser(
        LineRenderer laser,
        Transform eyeAnchor,
        SpriteRenderer flare,
        bool triggerHeld)
    {
        if (laser == null)
            return;

        laser.enabled = triggerHeld;

        if (flare != null)
            flare.enabled = triggerHeld;

        if (!triggerHeld || eyeAnchor == null || centerEyeAnchor == null)
            return;

        Vector3 laserStart = laser.transform.position;

        laser.SetPosition(0, laserStart);
        laser.SetPosition(
            1,
            laserStart + centerEyeAnchor.forward * laserLength
        );

        float pulse = 1f + Mathf.Sin(Time.time * 2f) * 0.06f;
        laser.widthMultiplier = 5f * pulse;
    }

    private void OnDisable()
    {
        StopFiringAudio();
        laserWasActive = false;

        if (leftLaser != null) leftLaser.enabled = false;
        if (rightLaser != null) rightLaser.enabled = false;

        if (leftLaserFlare != null) leftLaserFlare.enabled = false;
        if (rightLaserFlare != null) rightLaserFlare.enabled = false;
    }
}
