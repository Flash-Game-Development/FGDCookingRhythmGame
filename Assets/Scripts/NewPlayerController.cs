using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerController : MonoBehaviour
{
    // Start is called before the first frame update
    public float playerSpeed = 25;
    public Rigidbody playerRigidbody;

    private float movementX;
    private float movementY;
    private float movementz;


   
   
    void Start()
    {
       
       playerRigidbody = GetComponent<Rigidbody>();

    }

    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x * playerSpeed;
        movementY = movementVector.y * playerSpeed;
        
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        playerRigidbody.AddForce(movement*playerSpeed*Time.deltaTime);
       

    }
}
