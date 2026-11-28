using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{

    //Reference to Player Rigidbody
    private Rigidbody rb;


    //Reference to player inputs
    private Vector2 moveInput;


    [Header("Movement Modifiers")]
    [SerializeField] private float slideForce;
    [SerializeField] private float jumpStrength;
    [SerializeField] private float moveSpeed;



    void Start()
    {
        
        //Link Rigidbody component to reference
        rb = GetComponent<Rigidbody>();





    }

    // Update is called once per frame
    void Update()
    {

    }

    void FedUpdate()
    {
        rb.linearVelocity = new Vector3(moveInput.x, 0, moveInput.y);        
    }




    public void HandleMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        moveInput = context.ReadValue<Vector2>();
        else moveInput = Vector2.zero;
    }


}
