using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text spedometer;

    [Header("Acceleration")]
    public float acceleration = 25f;
    public float deceleration = 30f;

    [Header("Speed Caps")]
    public float normalMaxSpeed = 50f;
    public float cornerMaxSpeed = 100f;
    public float comboMaxSpeed = 150f;

    [Header("Boost Amounts")]
    public float cornerBoostAmount = 30f;
    public float comboBoostAmount = 70f;

    private Rigidbody rb;
    private bool isAccelerating;

    public float CurrentSpeed =>
        new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = 0f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            gameObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            gameObject.transform.position = new Vector3(0f, 1.2f, 0f);
            SetSpeed(0);
        }

        spedometer.text = Convert.ToInt32(CurrentSpeed).ToString();
        isAccelerating = Input.GetKey(KeyCode.W);
        if (!Input.GetKey(KeyCode.W))
        {
            isAccelerating = false;
        }
    }

    private void FixedUpdate()
    {
        Vector3 horizontal =
            new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        float speed = horizontal.magnitude;

        // ABOVE 50 → always decay toward 50
        if (speed > normalMaxSpeed)
        {
            Vector3 target = horizontal.normalized * normalMaxSpeed;

            Vector3 reduced = Vector3.MoveTowards(
                horizontal,
                target,
                deceleration * Time.fixedDeltaTime
            );

            rb.linearVelocity = new Vector3(
                reduced.x,
                rb.linearVelocity.y,
                reduced.z
            );
        }
        else
        {
            if (isAccelerating)
            {
                rb.AddForce(transform.forward * acceleration, ForceMode.Acceleration);
            }
            else
            {
                Vector3 reduced = Vector3.MoveTowards(
                    horizontal,
                    Vector3.zero,
                    deceleration * Time.fixedDeltaTime
                );

                rb.linearVelocity = new Vector3(
                    reduced.x,
                    rb.linearVelocity.y,
                    reduced.z
                );
            }
        }

        ApplyGlobalCap();
    }


    private void ApplyGlobalCap()
    {
        Vector3 horizontal =
            new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        Vector3 clamped =
            Vector3.ClampMagnitude(horizontal, comboMaxSpeed);

        rb.linearVelocity = new Vector3(
            clamped.x,
            rb.linearVelocity.y,
            clamped.z
        );
    }

    public void ActivateCornerBoost()
    {
        ApplyInstantBoost(cornerBoostAmount, cornerMaxSpeed);
    }

    public void ActivateComboBoost()
    {
        ApplyInstantBoost(comboBoostAmount, comboMaxSpeed);
    }

    private void ApplyInstantBoost(float boostAmount, float cap)
    {
        float newSpeed = CurrentSpeed + boostAmount;
        newSpeed = Mathf.Clamp(newSpeed, 0f, cap);

        Vector3 newVelocity = transform.forward * newSpeed;
        newVelocity.y = rb.linearVelocity.y;

        rb.linearVelocity = newVelocity;
    }

    public void SetSpeed(float newSpeed)
    {
        float clampedSpeed = Mathf.Clamp(newSpeed, 0f, comboMaxSpeed);

        rb.linearVelocity = Vector3.zero;

        Vector3 forwardDir = transform.forward;
        Vector3 newVelocity = forwardDir * clampedSpeed;
        newVelocity.y = 0f;

        rb.linearVelocity = newVelocity;
    }
}