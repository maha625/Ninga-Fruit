using UnityEngine;

/// <summary>
/// Despawns a fruit after a lifetime that runs slower while FreezeEffect is
/// active, so slowed fruits are not deleted while still in the air.
/// </summary>
public class ScaledLifetime : MonoBehaviour
{
    private float remaining;

    public void Init(float seconds)
    {
        remaining = seconds;
    }

    private void Update()
    {
        remaining -= Time.deltaTime * FreezeEffect.Scale;

        if (remaining <= 0f)
            Destroy(gameObject);
    }
}
