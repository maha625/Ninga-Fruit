using UnityEngine;

public class Fruit : MonoBehaviour
{
    public GameObject whole;
    public GameObject sliced;

    private Rigidbody fruitRigidbody;
    private Collider fruitCollider;
    private ParticleSystem juiceEffect;

    public int points = 1;
    private bool hasSliced = false;
    public event System.Action Sliced;

    private void Awake()
    {
        fruitRigidbody = GetComponent<Rigidbody>();
        fruitCollider = GetComponent<Collider>();
        juiceEffect = GetComponentInChildren<ParticleSystem>();

        whole.SetActive(true);
        sliced.SetActive(false);

        // Lets the fruit (and its halves) follow the freeze slow motion
        if (GetComponent<SlowableBody>() == null)
            gameObject.AddComponent<SlowableBody>();

        foreach (Rigidbody slice in sliced.GetComponentsInChildren<Rigidbody>(true))
        {
            if (slice.GetComponent<SlowableBody>() == null)
                slice.gameObject.AddComponent<SlowableBody>();
        }
    }

    public void Slice(Vector3 direction, Vector3 position, float force)
    {
        if (hasSliced) return;
        hasSliced = true;

        Debug.Log($"Slice() called on {name}", this);

        GameManager.Instance.IncreaseScore(points);
        Sliced?.Invoke();

        fruitCollider.enabled = false;
        whole.SetActive(false);

        sliced.SetActive(true);
        if (juiceEffect != null)
            juiceEffect.Play();

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        sliced.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Rigidbody[] slices = sliced.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody slice in slices)
        {
            slice.velocity = fruitRigidbody.velocity;
            slice.AddForceAtPosition(direction * force * FreezeEffect.Scale, position, ForceMode.Impulse);
        }
    }
}