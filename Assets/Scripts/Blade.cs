using UnityEngine;

public class Blade : MonoBehaviour
{
    public float sliceForce = 5f;
    public float minSliceVelocity = 2f;
    public float sliceRadius = 0.3f;

    [Header("Audio")]
    public AudioClip sliceSound;      // Glissez votre fichier audio ici dans l'Inspecteur
    private AudioSource audioSource;   // Source audio attachée au Blade

    private Camera mainCamera;
    private TrailRenderer sliceTrail;
    private Vector3 previousPosition;

    public Vector3 direction { get; private set; }
    public float currentSpeed { get; private set; }
    public bool slicing { get; private set; }

    private void Awake()
    {
        mainCamera = Camera.main;
        sliceTrail = GetComponentInChildren<TrailRenderer>();

        // Récupère ou ajoute automatiquement un AudioSource sur le GameObject de la lame
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void OnEnable() { StopSlice(); }
    private void OnDisable() { StopSlice(); }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            StartSlice();
        else if (Input.GetMouseButtonUp(0))
            StopSlice();
    }

    private void LateUpdate()
    {
        if (slicing)
            ContinueSlice();
    }

    private void StopSlice()
    {
        slicing = false;
        direction = Vector3.zero;
        currentSpeed = 0f;

        if (sliceTrail != null)
            sliceTrail.emitting = false;
    }

    private Vector3 GetMouseWorldPosition()
    {
        Plane slicePlane = new Plane(Vector3.forward, new Vector3(0, 0, 5f));
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (slicePlane.Raycast(ray, out float enter))
        {
            Vector3 worldPos = ray.GetPoint(enter);
            worldPos.z = 5f;
            return worldPos;
        }

        return transform.position;
    }

    private void StartSlice()
    {
        slicing = true;
        direction = Vector3.zero;
        currentSpeed = 0f;

        Vector3 mousePos = GetMouseWorldPosition();
        transform.position = mousePos;
        previousPosition = mousePos;

        if (sliceTrail != null)
        {
            sliceTrail.Clear();
            sliceTrail.emitting = true;
            sliceTrail.transform.position = mousePos;
        }
    }

    private void ContinueSlice()
    {
        Vector3 newPosition = GetMouseWorldPosition();

        direction = newPosition - previousPosition;
        currentSpeed = Time.deltaTime > 0f ? direction.magnitude / Time.deltaTime : 0f;
        transform.position = newPosition;

        if (currentSpeed > minSliceVelocity)
            CheckHits(previousPosition, newPosition);

        previousPosition = newPosition;
    }

    private void CheckHits(Vector3 from, Vector3 to)
    {
        Collider[] hits = Physics.OverlapCapsule(from, to, sliceRadius, ~0, QueryTriggerInteraction.Collide);
        Vector3 dir = direction.normalized;
        bool playedSoundThisFrame = false;

        foreach (Collider hit in hits)
        {
            Fruit fruit = hit.GetComponentInParent<Fruit>();
            if (fruit != null)
            {
                fruit.Slice(dir, to, sliceForce);

                // Jouer le son de coupe une seule fois par frame si au moins un fruit est tranché
                if (!playedSoundThisFrame && sliceSound != null && audioSource != null)
                {
                    audioSource.PlayOneShot(sliceSound);
                    playedSoundThisFrame = true;
                }

                continue;
            }

            Bomb bomb = hit.GetComponentInParent<Bomb>();
            if (bomb != null)
                bomb.Hit();
        }
    }
}