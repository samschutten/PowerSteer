
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarSmokeController : MonoBehaviour
{
    [SerializeField] private CarController carController;
    [SerializeField] private ParticleSystem smokeParticle;

    [SerializeField] private float minSpeedToEmit = 1f;

    private ParticleSystem.EmissionModule emission;

    private void Awake()
    {
        if (smokeParticle == null)
        {
            enabled = false;
            return;
        }

        emission = smokeParticle.emission;
        emission.rateOverTime = 0f;
    }

    private void Update()
    {
        float speed = carController.CurrentSpeed;

        if (speed < minSpeedToEmit)
        {
            emission.rateOverTime = 0f;
            return;
        }
        emission.rateOverTime = speed*2;
    }
}