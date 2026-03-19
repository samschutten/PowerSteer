using UnityEngine;

public class BigDetector : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Corners corner = other.GetComponent<Corners>();

        if (corner != null)
        {
            if (corner.turnLeft)
                Debug.Log("PRESS A");
            else
                Debug.Log("PRESS D");
        }
    }
}