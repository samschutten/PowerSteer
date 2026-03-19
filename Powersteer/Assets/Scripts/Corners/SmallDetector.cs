using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;

public class SmallDetector : MonoBehaviour
{
    public float inputWindow = 0.4f;
    public float freezeTime = 0.08f;
    public float speedBoost = 8f;

    private int speedSetAmount = 20;
    private bool turnInfo;
    private bool canInput = false;
    private Corners currentCorner;
    private Rigidbody rb;

    [SerializeField] CameraShake cameraShake;
    [SerializeField] Animator driftClip;
    [SerializeField] CarController carController;
    [SerializeField] CurveFollowerSpline spline;
    CurveInfo curveInfo;
    private void Start()
    {
        rb = GetComponentInParent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("CurveStart"))
        {
            driftClip.SetBool("IsCurving", true);
            spline.StartSpline();
        }

        if (other.CompareTag("CurveEnd"))
        {
            curveInfo = other.GetComponent<CurveInfo>();

            if (curveInfo != null)
            {
                currentCorner = null;
                speedSetAmount = 0;
                rb.transform.position = curveInfo.transform.position;
                turnInfo = curveInfo.isTurningLeft;
                driftClip.SetBool("IsCurving", false);
                CurveTurn(turnInfo);
            }
            spline.EndSpline();
        }

        Corners corner = other.GetComponent<Corners>();

        if (corner != null)
        {
            currentCorner = corner;
            StartCoroutine(InputWindow());
        }
    }


    IEnumerator InputWindow()
    {
        canInput = true;
        yield return new WaitForSeconds(inputWindow);
        canInput = false;
    }

    private void Update()
    {
        if (!canInput || currentCorner == null) return;

        if (currentCorner.turnLeft && Input.GetKeyUp(KeyCode.A))
        {
            speedSetAmount = 20;
            rb.transform.position = currentCorner.transform.position;
            driftClip.SetBool("isDriftingLeft", true);
            StartCoroutine(DoTurn(-90f));
        }

        if (!currentCorner.turnLeft && Input.GetKeyUp(KeyCode.D))
        {
            speedSetAmount = 20;
            rb.transform.position = currentCorner.transform.position;
            driftClip.SetBool("isDriftingRight", true);
            StartCoroutine(DoTurn(90f));
        }
    }

    IEnumerator DoTurn(float angle)
    {
        canInput = false;

        carController.ActivateCornerBoost();
        float speed = carController.CurrentSpeed;
        carController.SetSpeed(speedSetAmount);

        Time.timeScale = 0.25f;

        yield return new WaitForSecondsRealtime(freezeTime);
        driftClip.SetBool("isDriftingRight", false);
        driftClip.SetBool("isDriftingLeft", false);
        driftClip.SetBool("IsTumbling", true);
        Time.timeScale = 1f;
        rb.transform.Rotate(0f, angle, 0f);

        if (currentCorner != null)
        {
            rb.transform.position = currentCorner.transform.position;
        }
        rb.linearVelocity = Vector3.zero;

        cameraShake.Shake();
        carController.SetSpeed(speed);

    }

    private void CurveTurn(bool turn)
    {
        if (turn)
        {
            StartCoroutine(DoTurn(-90f));
        }

        else if (!turn)
        {
            StartCoroutine(DoTurn(90f));
        }
    }
}