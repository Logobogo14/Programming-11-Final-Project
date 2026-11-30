using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class CoinController : MonoBehaviour
{

    public bool isGrounded;
    
    
    Rigidbody rb;

    public LayerMask groundLayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics.CheckSphere(transform.position, 1f, groundLayer);
    }

    public void GetPushed(Vector3 direction)
    {
        rb.AddForce(direction, ForceMode.Acceleration);
    }



   
}
