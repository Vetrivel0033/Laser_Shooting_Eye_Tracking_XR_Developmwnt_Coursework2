using UnityEngine;

public interface IEnergyBallDamageTarget
{
    void ReceiveDamage(float damage);
}

[RequireComponent(typeof(Rigidbody))]
public class EnergyBallProjectile : MonoBehaviour
{
    [Header("Impact")]
    [SerializeField, Min(0f)] private float damage = 10f;
    [SerializeField] private GameObject impactEffectPrefab;
    [SerializeField, Min(0.1f)] private float impactEffectLifetime = 2f;

    private Rigidbody projectileBody;

    private void Awake()
    {
        projectileBody = GetComponent<Rigidbody>();
        projectileBody.useGravity = false;
        projectileBody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        projectileBody.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void Launch(Vector3 direction, float speed, float lifetime)
    {
        projectileBody.AddForce(direction.normalized * speed, ForceMode.VelocityChange);
        Destroy(gameObject, Mathf.Max(0.1f, lifetime));
    }

    private void OnCollisionEnter(Collision collision)
    {
        IEnergyBallDamageTarget damageTarget =
            collision.collider.GetComponentInParent<IEnergyBallDamageTarget>();

        if (damageTarget != null && damage > 0f)
            damageTarget.ReceiveDamage(damage);

        if (impactEffectPrefab != null && collision.contactCount > 0)
        {
            GameObject effect = Instantiate(
                impactEffectPrefab,
                collision.GetContact(0).point,
                Quaternion.identity
            );
            Destroy(effect, impactEffectLifetime);
        }

        Destroy(gameObject);
    }
}