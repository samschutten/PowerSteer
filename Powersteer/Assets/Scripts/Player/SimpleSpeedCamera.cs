using Unity.Cinemachine;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class SimpleSpeedCamera : MonoBehaviour
{
    public Rigidbody targetRb;
    public float baseFOV = 60f;
    public float maxFOV = 85f;
    public float fovSpeedMultiplier = 0.5f;
    public float smoothSpeed = 5f;

    public Transform target;
    public Vector3 offset;

    private CinemachineCamera cam;

    private void Start()
    {
        cam = GetComponent<CinemachineCamera>();
    }

    private void Update()
    {

        transform.position = target.position + offset;

        float speed = targetRb.linearVelocity.magnitude;

        float targetFOV = baseFOV + speed * fovSpeedMultiplier;
        targetFOV = Mathf.Clamp(targetFOV, baseFOV, maxFOV);

        cam.Lens.FieldOfView = Mathf.Lerp(cam.Lens.FieldOfView, targetFOV, Time.deltaTime * smoothSpeed);
    }
}