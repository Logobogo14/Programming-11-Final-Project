using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class magic : MonoBehaviour
{

    List<GameObject> anchorList = new List<GameObject>();
    List<LineRenderer> linePool = new List<LineRenderer>();

    [SerializeField] private Camera mainCamera;


    [Header("Ability Config")]
    [SerializeField] private float pushStrength;
    [SerializeField] private float pushRange;
    [SerializeField] private float coinPushStrength;
    [SerializeField] private float pushAcceleration;




    [SerializeField] private Material lineMaterial;
    [SerializeField] private Material activeLineMaterial;

    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float lineWidth;

    GameObject mainAnchor = null;

    public bool isPushing;
    public bool isPulling;


    private bool activeLines;


    Rigidbody rb;

    movement movement;


    public GameObject coinPrefab;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rb = GetComponent<Rigidbody>();

        movement = GetComponent<movement>();

    }

    // Update is called once per frame
    void Update()
    {


        ShootRay();

        DrawLines();










    }

    void FixedUpdate()
    {

        if (isPushing)
        {
            Push();
        }
        if (isPulling)
        {
            Pull();
        }
    }






    /* public void ShootRay()
     {
         mainAnchor = null;
         float closestAngle = 30f;
         for (int i = 0; i < anchorList.Count; i++)
         {
             Vector3 dirToMetal = anchorList[i].transform.position - mainCamera.transform.position;
             float angle = Vector3.Angle(mainCamera.transform.forward, dirToMetal);

             if (angle < closestAngle)
             {
                 closestAngle = angle;
                 mainAnchor = anchorList[i];
             }
         }



     }
 */

    public void ShootRay()
    {
        mainAnchor = null;
        float bestScore = 999f;

        for (int i = 0; i < anchorList.Count; i++)
        {
            Vector3 dirToMetal = anchorList[i].transform.position - mainCamera.transform.position;
            float angle = Vector3.Angle(mainCamera.transform.forward, dirToMetal);

            if (angle < 15f)
            {
                float score = angle + dirToMetal.magnitude;
                if (score < bestScore)
                {
                    bestScore = score;
                    mainAnchor = anchorList[i];
                }
            }
        }
    }





    public void ScanForMetals()
    {
        anchorList.Clear();
        Collider[] hits = Physics.OverlapSphere(transform.position, 25);


        foreach (Collider hit in hits)
        {
            if (hit.gameObject.CompareTag("metal"))
            {
                if (!anchorList.Contains(hit.gameObject))
                {
                    anchorList.Add(hit.gameObject);
                }
            }
        }

        UpdateLines();
    }






    public void Push()
    {
        if (mainAnchor == null) return;

        CoinController coin = mainAnchor.GetComponent<CoinController>();

        if (coin != null && !coin.isGrounded)
        {
            Vector3 coinDir = (mainAnchor.transform.position - mainCamera.transform.position).normalized;
            coin.GetPushed(coinDir * coinPushStrength);
        }
        else
        {
            Vector3 playerDir = (mainCamera.transform.position - mainAnchor.transform.position).normalized;
            rb.linearVelocity = Vector3.MoveTowards(rb.linearVelocity, playerDir * (pushStrength / 10f), pushAcceleration * Time.fixedDeltaTime);
        }



    }
    public void Pull()
    {


        if (mainAnchor == null) return;

        CoinController coin = mainAnchor.GetComponent<CoinController>();
        if (coin != null)
        {
            anchorList.Remove(mainAnchor);
            Destroy(coin.gameObject);
            mainAnchor = null;
            UpdateLines();
            return;

        }

        if (mainAnchor.CompareTag("metal"))
        {

            rb.linearVelocity = Vector3.MoveTowards(rb.linearVelocity, (mainCamera.transform.position - mainAnchor.transform.position).normalized * -pushStrength / 10, pushAcceleration * Time.fixedDeltaTime);

        }

    }





    public void UpdateLines()
    {
        while (linePool.Count < anchorList.Count)
        {
            GameObject lineObj = new GameObject("MetalLine");
            lineObj.transform.SetParent(transform);
            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            lr.positionCount = 2;
            lr.startWidth = lineWidth / 100f;
            lr.endWidth = lineWidth / 100f;

            lr.material = lineMaterial;

            linePool.Add(lr);




        }

        for (int i = 0; i < linePool.Count; i++)
        {
            linePool[i].gameObject.SetActive(i < anchorList.Count);
        }
    }


    public void DrawLines()
    {
        for (int i = 0; i < anchorList.Count; i++)
        {
            Vector3[] points = { transform.position, anchorList[i].transform.position };
            linePool[i].SetPositions(points);

            bool isSelected = (anchorList[i] == mainAnchor);
            linePool[i].material = isSelected ? activeLineMaterial : lineMaterial;

        }
    }

    public void ClearAllLines()
    {
        anchorList.Clear();
        for (int i = 0; i < linePool.Count; i++)
        {
            linePool[i].gameObject.SetActive(false);
        }
    }




    public void HandleLines(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!activeLines)
            {
                ScanForMetals();
                activeLines = true;
            }

            else
            {
                ClearAllLines();
                activeLines = false;
            }

        }

    }



    public void HandlePush(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isPushing = true;
        }
        if (context.canceled)
        {
            isPushing = false;
        }
    }


    public void HandlePull(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isPulling = true;
        }
        if (context.canceled)
        {
            isPulling = false;
        }
    }

    public void HandleCoinThrow(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!movement.isGrounded)
            {
                Vector3 spawnPos = transform.position - new Vector3(0,2,0);
                GameObject coin =Instantiate(coinPrefab, spawnPos, Quaternion.identity);
                anchorList.Add(coin);
                UpdateLines();
                Rigidbody coinRB = coin.GetComponent<Rigidbody>();
                coinRB.AddForce(new Vector3(0, rb.linearVelocity.y - 8, 0), ForceMode.Impulse);
            
            }
            else
            {
                Vector3 spawnPos = mainCamera.transform.position
                                 + mainCamera.transform.forward * 0.8f
                                 + mainCamera.transform.right * 0.4f;

                GameObject coin = Instantiate(coinPrefab, spawnPos, Quaternion.identity);

                Rigidbody coinRB = coin.GetComponent<Rigidbody>();
                if (coinRB != null)
                {
                    Vector3 throwDir = (mainCamera.transform.forward * 6f) + (Vector3.up * 2f);
                    coinRB.AddForce(throwDir, ForceMode.Impulse);
                }

                if (activeLines)
                {
                    anchorList.Add(coin);
                    UpdateLines();
                }

            }
        }
    }








}