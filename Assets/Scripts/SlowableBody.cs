using UnityEngine;

/// <summary>
/// Makes a Rigidbody follow FreezeEffect.Scale like a real slow motion:
/// velocity is multiplied by the scale and gravity by scale squared, so the
/// trajectory stays the same, just slower. Added automatically by Fruit.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class SlowableBody : MonoBehaviour
{
    private Rigidbody body;
    private bool ownGravity;
    private float appliedScale = 1f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        ownGravity = body.useGravity;
        appliedScale = FreezeEffect.Scale;

        // Gravity is applied manually so it can be slowed down too.
        if (ownGravity)
            body.useGravity = false;
    }

    /// <summary>
    /// Call when this body's velocity already matches the current scale
    /// (e.g. a slice half that copied its parent's velocity).
    /// </summary>
    public void SyncScale()
    {
        appliedScale = FreezeEffect.Scale;
    }

    private void FixedUpdate()
    {
        if (body.isKinematic) return;

        float scale = FreezeEffect.Scale;

        if (!Mathf.Approximately(scale, appliedScale))
        {
            float ratio = scale / appliedScale;
            body.velocity *= ratio;
            body.angularVelocity *= ratio;
            appliedScale = scale;
        }

        if (ownGravity)
            body.AddForce(Physics.gravity * (scale * scale), ForceMode.Acceleration);
    }
}
