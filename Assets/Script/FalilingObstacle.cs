using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FalilingObstacle : MonoBehaviour
{
    private Rigidbody rb;

    private void Start()
    {
       rb = GetComponent<Rigidbody>();
    }

    void OnTriggerEnter(Collider other)
    {   
        if (other.gameObject.name.Equals("Player"))
            rb.isKinematic = false;
    }


}
