using UnityEngine;

public class EnergyBallShooter : MonoBehaviour
{
    [Header("Controller Tracking")]
    [SerializeField] private Transform leftHandAnchor;
    [SerializeField] private Transform rightHandAnchor;
    [SerializeField] private EnergyBallProjectile projectilePrefab;

    [Header("Projectile Settings")]
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 0f, 0.2f);
    [SerializeField, Min(0.1f)] private float projectileSpeed = 15f;
    [SerializeField, Min(0.01f)] private float projectileSizeMultiplier = 1f;
    [SerializeField, Min(0.1f)] private float projectileLifetime = 5f;

    [Header("Audio")]
    [SerializeField] private AudioSource leftFiringAudioSource;
    [SerializeField] private AudioSource rightFiringAudioSource;
    [SerializeField] private AudioClip firingSound;
    [SerializeField, Range(0f, 1f)] private float audioVolume = 0.5f;

    private void Awake()
    {
        leftFiringAudioSource = GetOrAddHandAudioSource(
            leftHandAnchor, leftFiringAudioSource);
        rightFiringAudioSource = GetOrAddHandAudioSource(
            rightHandAnchor, rightFiringAudioSource);
    }

    private void Update()
    {
        if (projectilePrefab == null)
            return;

        // Each grip press is checked separately, so either or both hands can fire.
        if (leftHandAnchor != null &&
            OVRInput.GetDown(OVRInput.RawButton.LHandTrigger))
        {
            FireFromHand(leftHandAnchor);
        }

        if (rightHandAnchor != null &&
            OVRInput.GetDown(OVRInput.RawButton.RHandTrigger))
        {
            FireFromHand(rightHandAnchor);
        }
    }

    private void FireFromHand(Transform handAnchor)
    {
        Vector3 direction = handAnchor.forward;
        Vector3 spawnPosition = handAnchor.TransformPoint(spawnOffset);
        Quaternion spawnRotation = Quaternion.LookRotation(direction, handAnchor.up);

        EnergyBallProjectile projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            spawnRotation
        );

        projectile.transform.localScale =
            projectilePrefab.transform.localScale * projectileSizeMultiplier;

        AudioSource firingAudioSource = handAnchor == leftHandAnchor
            ? leftFiringAudioSource
            : rightFiringAudioSource;

        if (firingAudioSource != null && firingSound != null)
        {
            firingAudioSource.volume = 1f;
            firingAudioSource.PlayOneShot(firingSound, audioVolume);
        }

        projectile.Launch(direction, projectileSpeed, projectileLifetime);
    }

    private AudioSource GetOrAddHandAudioSource(
        Transform handAnchor,
        AudioSource existingSource)
    {
        if (existingSource == null && handAnchor != null)
        {
            existingSource = handAnchor.GetComponent<AudioSource>();
            if (existingSource == null)
                existingSource = handAnchor.gameObject.AddComponent<AudioSource>();
        }

        if (existingSource != null)
        {
            existingSource.playOnAwake = false;
            existingSource.spatialBlend = 1f;
            existingSource.minDistance = 0.5f;
            existingSource.maxDistance = 8f;
        }

        return existingSource;
    }
}
