using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
   
    //Rigidbody
    private Rigidbody spaceshipRB;

    //Inputs
    private float verticalMove;
    private float horizontalMove;
    private float rollInput;
    private float pitchInput;
    private float yawInput;

    //Speed
    [SerializeField] private float speedMult = 1f;
    [SerializeField] private float speedMultAngle = 0.5f;
    [SerializeField] private float speedRollMult = 0.05f;

    void Start()
    {
        spaceshipRB = GetComponent<Rigidbody>();
    }

    void Update()
    {
        //vertical
        verticalMove = 0f;

        if (Input.GetKey(KeyCode.S))
        {
            verticalMove = -1f;
        }
        else if (Input.GetKey(KeyCode.W))
        {
            verticalMove = 1f;
        }
        //horizontal
        horizontalMove = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            horizontalMove = -1f;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            horizontalMove = 1f;
        }
        //roll
        rollInput = 0f;

        if (Input.GetKey(KeyCode.Q))
        {
            rollInput = -1f;
        }
        else if (Input.GetKey(KeyCode.E))
        {
            rollInput = 1f;
        }
        //yaw
        yawInput = 0f;

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            yawInput = -1f;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            yawInput = 1f;
        }
        //pitch
        pitchInput = 0f;

        if (Input.GetKey(KeyCode.UpArrow))
        {
            pitchInput = -1f;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            pitchInput = 1f;
        }
    }

    void FixedUpdate()
    {
        // Forward and backward movement
        spaceshipRB.AddForce
        (
            spaceshipRB.transform.TransformDirection(Vector3.forward) * verticalMove * speedMult, ForceMode.VelocityChange
        );

        // Left and right strafing
        spaceshipRB.AddForce
        (
            spaceshipRB.transform.TransformDirection(Vector3.right) * horizontalMove * speedMult, ForceMode.VelocityChange
        );

        // Pitch rotation
        spaceshipRB.AddTorque
        (
            spaceshipRB.transform.right * speedMultAngle * pitchInput * -1, ForceMode.VelocityChange
        );

        // Yaw rotation
        spaceshipRB.AddTorque
        (
            spaceshipRB.transform.up * speedMultAngle * yawInput, ForceMode.VelocityChange
        );

        // Roll rotation
        spaceshipRB.AddTorque
        (
            spaceshipRB.transform.forward * speedRollMult * rollInput, ForceMode.VelocityChange
        );
    }
}

