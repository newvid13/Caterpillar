using UnityEngine;

public class Turret_Movement : MonoBehaviour
{
    Vector2 input;

    [Header("Turret Body")]
    [SerializeField] Transform turret;
    [SerializeField] Transform weaponMount;
    [SerializeField] Vector2 mouseSensitivity;
    [SerializeField] Vector2 maxMouseVelocity;
    [SerializeField] Vector2 verticalAngleRange;
    Vector2 mouseVel = Vector2.zero;
    Vector2 currentRotation = Vector2.zero;

    public void SetInput(Vector2 value)
    {
        input = value;
    }

    private void Update()
    {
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

        turret.transform.localRotation = Quaternion.Euler(0, currentRotation.x, 0);
        weaponMount.transform.localRotation = Quaternion.Euler(currentRotation.y, 0, 0);
    }
}
