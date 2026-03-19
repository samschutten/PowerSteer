using UnityEngine;

public class DriftAnim : MonoBehaviour
{
    [SerializeField] Animator driftClip;
    private void Awake()
    {
        if (driftClip == null)
            driftClip = FindFirstObjectByType<Animator>();
    }

    public void ResetDrift()
    {
        driftClip.SetBool("isDriftingRight",false);
        driftClip.SetBool("isDriftingLeft", false);
    }

    public void ResetTumble()
    {
        driftClip.SetBool("IsTumbling", false);
    }
}
