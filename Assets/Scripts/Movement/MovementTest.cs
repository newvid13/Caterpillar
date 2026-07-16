using UnityEngine;
using UnityEngine.InputSystem;

public class MovementTest : MonoBehaviour
{
    Rigidbody rb;
    InputAction moveAction;
    [SerializeField] WheelCollider[] wheels;

    [Header("Car Properties")]
    public float motorTorque = 2000f;
    public float brakeTorque = 2000f;
    public float maxSpeed = 20f;
    public float steeringRange = 30f;
    public float steeringRangeAtMaxSpeed = 10f;
    public float centreOfGravityOffset = -1f;
    public float turnSpeed = 2f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions.FindAction("Move");

        // Adjust center of mass to improve stability and prevent rolling
        //Vector3 centerOfMass = rb.centerOfMass;
        //centerOfMass.y += centreOfGravityOffset;
        //rb.centerOfMass = centerOfMass;
    }

    private void FixedUpdate()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        rb.angularVelocity = transform.up * input.x * turnSpeed;

        // Calculate current speed along the car's forward axis
        float forwardSpeed = Vector3.Dot(transform.forward, rb.linearVelocity);
        float speedFactor = Mathf.InverseLerp(0, maxSpeed, Mathf.Abs(forwardSpeed)); // Normalized speed factor

        // Reduce motor torque and steering at high speeds for better handling
        float currentMotorTorque = Mathf.Lerp(motorTorque, 0, speedFactor);
        float currentSteerRange = Mathf.Lerp(steeringRange, steeringRangeAtMaxSpeed, speedFactor);

        // Determine if the player is accelerating or trying to reverse
        bool isAccelerating = Mathf.Sign(input.y) == Mathf.Sign(forwardSpeed);

        foreach (WheelCollider wheel in wheels)
        {
            //wheel.brakeTorque = brakeTorque/2f;
            //if (isAccelerating)
            //{
            //    wheel.motorTorque = input.y * currentMotorTorque;
            //    // Release brakes when accelerating
            //    wheel.brakeTorque = 0f;
            //}
            //else
            //{
            //    // Apply brakes when reversing direction
            //    wheel.motorTorque = 0f;
            //    wheel.brakeTorque = brakeTorque / 2f;
            //    //wheel.brakeTorque = Mathf.Abs(input.y) * brakeTorque;
            //}

            if(input.y != 0)
            {
                wheel.brakeTorque = 0;
                wheel.motorTorque = input.y * currentMotorTorque;
            }
            else
            {
                wheel.brakeTorque = brakeTorque / 2f;
            }
        }
    }
}
