using UnityEngine;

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
}
