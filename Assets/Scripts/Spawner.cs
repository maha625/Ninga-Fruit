using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Collider))]
public class Spawner : MonoBehaviour
{
    private Collider spawnArea;

    public GameObject[] fruitPrefabs;
    public GameObject bombPrefab;
    [Range(0f, 1f)]
    public float bombChance = 0.05f;

    public float minSpawnDelay = 0.25f;
    public float maxSpawnDelay = 1f;

    public float minAngle = -15f;
    public float maxAngle = 15f;

    public float minForce = 18f;
    public float maxForce = 22f;

    public float maxLifetime = 5f;

    [Header("Frozen fruit")]
    [Tooltip("Prefab with Fruit + FrozenFruit. Slicing it slows all fruits.")]
    public GameObject frozenFruitPrefab;

    [Tooltip("Seconds of play before the frozen fruit can appear.")]
    public float frozenUnlockTime = 20f;

    [Tooltip("Chance per spawn once unlocked and off cooldown.")]
    [Range(0f, 1f)]
    public float frozenChance = 0.1f;

    [Tooltip("Minimum seconds between two frozen fruits.")]
    public float frozenCooldown = 12f;

    private float playTime;
    private float lastFrozenTime;


    private void Awake()
    {
        spawnArea = GetComponent<Collider>();
    }

private void OnEnable()
    {
        // Spawner is re-enabled on every new game, so play time starts over here.
        playTime = 0f;
        lastFrozenTime = -frozenCooldown;
        StartCoroutine(Spawn());
    }

    private void Update()
    {
        // Time.deltaTime is 0 while paused, so pause time is not counted.
        playTime += Time.deltaTime;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

private IEnumerator Spawn()
    {
        yield return new WaitForSeconds(2f);

        while (enabled)
        {
            GameObject prefab = fruitPrefabs[Random.Range(0, fruitPrefabs.Length)];

            if (Random.value < bombChance)
            {
                prefab = bombPrefab;
            }
            else if (CanSpawnFrozen() && Random.value < frozenChance)
            {
                prefab = frozenFruitPrefab;
                lastFrozenTime = playTime;
            }

            // On définit la position avec un Z forcé à 5f pour correspondre au Blade
            Vector3 position = new Vector3
            {
                x = Random.Range(spawnArea.bounds.min.x, spawnArea.bounds.max.x),
                y = Random.Range(spawnArea.bounds.min.y, spawnArea.bounds.max.y),
                z = 5f // Forcé à 5 pour être sur le plan de coupe
            };

            Quaternion rotation = Quaternion.Euler(0f, 0f, Random.Range(minAngle, maxAngle));

            GameObject fruit = Instantiate(prefab, position, rotation);

            // Lifetime runs slower during a freeze so slowed fruits are not deleted mid-air.
            fruit.AddComponent<ScaledLifetime>().Init(maxLifetime);

            // Launch speed follows the freeze too, otherwise new fruits would fly off screen.
            float force = Random.Range(minForce, maxForce) * FreezeEffect.Scale;
            fruit.GetComponent<Rigidbody>().AddForce(fruit.transform.up * force, ForceMode.Impulse);

            // Spawn rate slows down with the freeze as well.
            float wait = Random.Range(minSpawnDelay, maxSpawnDelay);
            while (wait > 0f)
            {
                wait -= Time.deltaTime * FreezeEffect.Scale;
                yield return null;
            }
        }
    }

    private bool CanSpawnFrozen()
    {
        return frozenFruitPrefab != null
            && playTime >= frozenUnlockTime
            && playTime - lastFrozenTime >= frozenCooldown
            && !FreezeEffect.IsActive;
    }
}
