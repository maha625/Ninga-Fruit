using UnityEngine;

public class Bomb : MonoBehaviour
{

private void Awake()
    {
        // Bombs follow the freeze slow motion like fruits do.
        if (GetComponent<SlowableBody>() == null)
            gameObject.AddComponent<SlowableBody>();
    }

    private bool hit = false;

    public void Hit()
    {
        if (hit) return;
        hit = true;
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBomb();


        GetComponent<Collider>().enabled = false;
        GameManager.Instance.Explode();
    }
}