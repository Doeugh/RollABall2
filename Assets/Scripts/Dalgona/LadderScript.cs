using UnityEngine;

public class LadderScript : MonoBehaviour
{
    public float launchForce = 15f;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.AddForce(Vector3.up * launchForce, ForceMode.Force);
            }
        }
    }
}

