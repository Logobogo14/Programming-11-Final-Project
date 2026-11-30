using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{

    //Reference to Camera
    public Camera mainCamera;

    private Vector3 cameraPosition;

    private magic magic;


    //Reference to Player Rigidbody
    private Rigidbody rb;

    //Reference to Ground Check Game Object
    public GameObject groundCheck;

    public GameObject roofCheck;


    public LayerMask groundLayer;

    //Reference to player inputs
    private Vector2 moveInput;


    //Reference to player mouse 
    private Vector2 lookInput;


    [Header("Movement Modifiers")]
    [SerializeField] private float slideForce;
    [SerializeField] private float slideCooldown;
    [SerializeField] private float slideStandUpRate;
    [SerializeField] private float slideHeight;
    [SerializeField] private float normalHeight;
    [SerializeField] private float jumpStrength;
    [SerializeField] private float fallMultiplier;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float acceleration;
    [SerializeField] private float deceleration;
    [SerializeField] private float jumpCooldown;
    [SerializeField] private float sphereCastSize;
    private float jumpCooldownTimer = 0f;
    public bool isGrounded;
    private bool canSlide = true;
    private bool isSliding;
    private bool underRoof = false;
    Vector3 moveDirection;



    [Header("Camera Settings")]
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private float verticalClamp = 85f;




    private float xRotation = 0f;


    void Start()
    {

        //Link Rigidbody component to reference
        rb = GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked;

        magic = GetComponent<magic>();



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
            isGrounded = Physics.CheckSphere(groundCheck.transform.position, sphereCastSize, groundLayer);
        }

        underRoof = Physics.CheckSphere(roofCheck.transform.position, sphereCastSize, groundLayer);


        moveDirection = (transform.forward * moveInput.y) + (transform.right * moveInput.x);
        Vector3 targetVelocity = moveDirection * moveSpeed;

        float rate = moveInput.magnitude > 0.01f ? acceleration : deceleration;

        Vector3 currentHorizontal = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        Vector3 nextHorizontal = Vector3.MoveTowards(currentHorizontal, targetVelocity, rate * Time.fixedDeltaTime);



        if (!isSliding && !magic.isPulling && !magic.isPushing)
        {
            rb.linearVelocity = new Vector3(nextHorizontal.x, rb.linearVelocity.y, nextHorizontal.z);

        }

        if (isSliding)
        {


            transform.localScale = Vector3.MoveTowards(transform.localScale, new Vector3(transform.localScale.x, slideHeight, transform.localScale.z), slideStandUpRate * Time.fixedDeltaTime);


        }
        else if (!underRoof)
        {

            transform.localScale = Vector3.MoveTowards(transform.localScale, new Vector3(transform.localScale.x, normalHeight, transform.localScale.z), slideStandUpRate * Time.fixedDeltaTime);

        }






        if (rb.linearVelocity.y < 0f)
        {
            rb.AddForce(Vector3.up * Physics.gravity.y * (fallMultiplier - 1f), ForceMode.Acceleration);
        }


    }




    public IEnumerator Slide()
    {
        isSliding = true;
        canSlide = false;
        // rb.AddForce(transform.forward * slideForce, ForceMode.Impulse);

        rb.AddForce(moveDirection * slideForce, ForceMode.Impulse);
        yield return new WaitForSeconds(slideCooldown);
        canSlide = true;
        isSliding = false;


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

        if (context.performed && isGrounded && jumpCooldownTimer <= 0f && !underRoof)
        {

            isGrounded = false;
            jumpCooldownTimer = jumpCooldown;
            isSliding = false;


            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpStrength, ForceMode.Impulse);


        }
    }



    public void HandleSlide(InputAction.CallbackContext context)
    {

        if (context.performed && isGrounded && canSlide && !underRoof)
        {
            StartCoroutine(Slide());
        }



    }


}
