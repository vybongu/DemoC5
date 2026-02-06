using UnityEngine;

public class COLLIDER : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision 3D");
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger 3D");
    }
}
