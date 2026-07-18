using UnityEngine;
using UnityEngine.InputSystem;

public class Turret_Control : MonoBehaviour
{
    InputAction lookAction;

    [SerializeField] Transform turret;
    [SerializeField] Vector2 mouseSensitivity;
    [SerializeField] Vector2 maxMouseVelocity;
    [SerializeField] Vector2 verticalAngleRange;
    Vector2 mouseVel = Vector2.zero;
    Vector2 currentRotation = Vector2.zero;

    private void Start()
    {
        lookAction = InputSystem.actions.FindAction("Look");
    }

    private void Update()
    {
        Vector2 input = lookAction.ReadValue<Vector2>();
        RotateTurret(input);
    }

    private void RotateTurret(Vector2 input)
    {
        Vector2 mouseInput;
        mouseInput.x = input.x * mouseSensitivity.x;
        mouseInput.y = -input.y * mouseSensitivity.y;

        mouseVel = new Vector2(Mathf.MoveTowards(mouseVel.x, mouseInput.x, maxMouseVelocity.x),
            Mathf.MoveTowards(mouseVel.y, mouseInput.y, maxMouseVelocity.y));

        currentRotation += mouseVel * Time.deltaTime;
        currentRotation.y = Mathf.Clamp(currentRotation.y, verticalAngleRange.x, verticalAngleRange.y);
        turret.transform.localRotation = Quaternion.Euler(currentRotation.y, currentRotation.x, 0);
    }
}
