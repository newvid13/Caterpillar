using UnityEngine;
using UnityEngine.InputSystem;

public class Tank_Movement : MonoBehaviour
{
    InputAction moveAction;

    [Header("Body")]
    Rigidbody rb;
    public Transform[] tirePositions;
    public float centreOfGravityOffset = -1f;

    [Header("Suspension")]
    [SerializeField] LayerMask suspensionMask;
    [SerializeField] float suspensionMaxDistance;
    [SerializeField] float suspensionRestDistance;
    [SerializeField] float suspensionSpringStrength;
    [SerializeField] float suspensionSpringDamper;

    [Header("Traction")]
    [SerializeField] [Range(0f, 1f)] float tractiongrip;
    [SerializeField] float tireMass;

    [Header("Driving")]
    [SerializeField] float engineTorque;
    [SerializeField] float maxVelocity;
    [SerializeField] float turnVelocity;
    [SerializeField] AnimationCurve torqueCurve;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        moveAction = InputSystem.actions.FindAction("Move");

        //Lower center of mass
        Vector3 centerOfMass = rb.centerOfMass;
        centerOfMass.y += centreOfGravityOffset;
        rb.centerOfMass = centerOfMass;
    }

    private void FixedUpdate()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        TireRaycast(input);
        SetConstraints(input);
    }

    private void SetConstraints(Vector2 input)
    {
        if (input == Vector2.zero)
        {
            rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezePositionX |
                                RigidbodyConstraints.FreezeRotationY;
        }
        else
        {
            rb.constraints = RigidbodyConstraints.None;
        }
    }

    private void TireRaycast(Vector2 input)
    {
        RaycastHit hit;

        foreach (Transform tire in tirePositions)
        {
            if(Physics.Raycast(tire.position, -tire.up, out hit, suspensionMaxDistance, suspensionMask))
            {
                Debug.DrawLine(tire.position, hit.point, Color.green);

                Suspension(tire, hit);
                Friction(tire, tire.right);
                Friction(tire, tire.forward);
                Driving(tire, input);
            }
        }
    }

    private void Suspension(Transform tire, RaycastHit hit)
    {
        Vector3 springDirection = hit.normal;
        Vector3 tireWorldVelocity = rb.GetPointVelocity(tire.position);

        float offset = suspensionRestDistance - hit.distance;
        float vel = Vector3.Dot(springDirection, tireWorldVelocity);
        float force = (offset * suspensionSpringStrength) - (vel * suspensionSpringDamper);

        rb.AddForceAtPosition(springDirection * force, tire.position);
    }

    private void Friction(Transform tire, Vector3 frictionAxis)
    {
        Vector3 tireWorldVelocity = rb.GetPointVelocity(tire.position);

        float slidingVel = Vector3.Dot(frictionAxis, tireWorldVelocity);
        float desiredVelChange = -slidingVel * tractiongrip;
        float desiredAccel = desiredVelChange / Time.fixedDeltaTime;

        rb.AddForceAtPosition(frictionAxis * tireMass * desiredAccel, tire.position);
    }

    private void Driving(Transform tire, Vector2 input)
    {
        rb.AddTorque(transform.up * turnVelocity * input.x);
        Vector3 accelDirection = tire.forward;

        if (input.y != 0)
        {
            float currentSpeed = Vector3.Dot(accelDirection, rb.linearVelocity);
            float normalizedSpeed = Mathf.Clamp01(Mathf.Abs(currentSpeed) / maxVelocity);
            float availableTorque = torqueCurve.Evaluate(normalizedSpeed);
            rb.AddForceAtPosition(accelDirection * availableTorque * input.y * engineTorque, tire.position);
        }
    }
}
