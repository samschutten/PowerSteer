using UnityEngine;

public class AnimDetector : MonoBehaviour
{
    [SerializeField] Animator driftClip;

    private void Awake()
    {
        if (driftClip == null)
            driftClip = FindFirstObjectByType<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        Corners corner = other.GetComponent<Corners>();

        if (corner != null)
        {
            //driftClip.SetBool("isDrifting", true);
        }
    }

}
