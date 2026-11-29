using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{

    //Reference to Camera
    public Camera mainCamera;


    //Reference to Player Rigidbody
    private Rigidbody rb;

    //Reference to Ground Check Game Object
    public GameObject groundCheck;


    public LayerMask groundLayer;

    //Reference to player inputs
    private Vector2 moveInput;


    //Reference to player mouse 
    private Vector2 lookInput;


    [Header("Movement Modifiers")]
    [SerializeField] private float slideForce;
    [SerializeField] private float jumpStrength;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float acceleration;
    [SerializeField] private float deceleration;
    [SerializeField] private float jumpCooldown;
    private float jumpCooldownTimer = 0f;
    private bool isGrounded;



    [Header("Camera Settings")]
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private float verticalClamp = 85f;




    private float xRotation = 0f;


    void Start()
    {

        //Link Rigidbody component to reference
        rb = GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked;



    }

    // Update is called once per frame
    void Update()
    {






        //Apply Sensitivity
        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        //Tilt Camera
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -verticalClamp, verticalClamp);
        mainCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Turn Camera
        transform.Rotate(Vector3.up * mouseX);






    }

    void FixedUpdate()
    {
        if (jumpCooldownTimer > 0f)
        {
            jumpCooldownTimer -= Time.deltaTime;
            isGrounded = false;
        }
        else
        {
            isGrounded = Physics.CheckSphere(groundCheck.transform.position, 0.3f, groundLayer);
        }


        Vector3 moveDirection = (transform.forward * moveInput.y) + (transform.right * moveInput.x);
        Vector3 targetVelocity = moveDirection * moveSpeed;

        float rate = moveInput.magnitude > 0.01f ? acceleration : deceleration;

        Vector3 currentHorizontal = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        Vector3 nextHorizontal = Vector3.MoveTowards(currentHorizontal, targetVelocity, rate * Time.fixedDeltaTime);




        rb.linearVelocity = new Vector3(nextHorizontal.x, rb.linearVelocity.y, nextHorizontal.z);
    }




    public void HandleMove(InputAction.CallbackContext context)
    {

        moveInput = context.ReadValue<Vector2>();


    }



    public void HandleLook(InputAction.CallbackContext context)
    {

        lookInput = context.ReadValue<Vector2>();

    }

    public void HandleJump(InputAction.CallbackContext context)
    {

        if (context.performed && isGrounded && jumpCooldownTimer <= 0f)
        {
            isGrounded = false;
               jumpCooldownTimer = jumpCooldown;

            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpStrength, ForceMode.Impulse);
        
        
        }
    }


}
