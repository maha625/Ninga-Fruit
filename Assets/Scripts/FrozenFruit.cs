using UnityEngine;

/// <summary>
/// Put this next to a Fruit component on the frozen fruit prefab.
/// When the fruit is sliced it triggers the slow motion on all fruits.
/// </summary>
[RequireComponent(typeof(Fruit))]
public class FrozenFruit : MonoBehaviour
{
    [Tooltip("How long the slow motion lasts, in seconds.")]
    public float slowDuration = 5f;

    [Tooltip("Speed of the fruits while frozen (0.3 = 30% of normal speed).")]
    [Range(0.05f, 1f)]
    public float slowScale = 0.3f;

    private Fruit fruit;

    private void Awake()
    {
        fruit = GetComponent<Fruit>();
        fruit.Sliced += OnSliced;
    }

    private void OnDestroy()
    {
        if (fruit != null)
            fruit.Sliced -= OnSliced;
    }

    private void OnSliced()
    {
        if (FreezeEffect.Instance != null)
            FreezeEffect.Instance.Activate(slowDuration, slowScale);
    }
}
