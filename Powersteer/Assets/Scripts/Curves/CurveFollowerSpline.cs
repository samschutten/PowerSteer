using UnityEngine;
using UnityEngine.Splines;

[RequireComponent(typeof(Rigidbody))]
public class CurveFollowerSpline : MonoBehaviour
{
    [Header("Spline")]
    [SerializeField] private SplineContainer splineContainer;
    [SerializeField] CarController carController;

    private float followSpeed; // speed along spline

    private float t = 0f; // normalized position along spline 0-1
    private bool isFollowing = false;

    private void FixedUpdate()
    {
        followSpeed = carController.CurrentSpeed;
        if (!isFollowing || splineContainer == null) return;
        if (!Input.GetKey(KeyCode.W)) return; // only move when W is held

        // advance along spline
        t += (followSpeed / splineContainer.Spline.GetLength()) * Time.fixedDeltaTime;
        t = Mathf.Min(t, 1f);

        // move car along spline, NO rotation change
        Vector3 targetPos = splineContainer.EvaluatePosition(t);
        transform.position = targetPos;

        if (t >= 1f) isFollowing = false; // finished spline
    }

    public void StartSpline()
    {
        t = 0f;
        isFollowing = true;
    }

    public void EndSpline()
    {
        isFollowing = false;
    }
}