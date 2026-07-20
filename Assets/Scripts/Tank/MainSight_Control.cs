using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public class MainSight_Control : MonoBehaviour
{
    //Inputs
    InputAction moveAction;
    InputAction lookAction;
    InputAction nextScreen;
    InputAction previousScreen;
    InputAction screen1;
    InputAction screen2;
    InputAction screen3;
    InputAction screen4;
    InputAction screen5;

    [Header("Screen Selection")]
    [SerializeField] Transform prismCamera;
    [SerializeField] Screen_Settings[] prismScreens;
    [SerializeField] float rotationTime;
    [SerializeField] int currentScreen;

    [Header("Tank Movement")]
    [SerializeField] Tank_Movement tankMovement;
    [SerializeField] Turret_Movement turretMovement;

    private void Start()
    {
        //Mouse setting
        Cursor.lockState = CursorLockMode.Locked;

        //Find actions
        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("Look");
        nextScreen = InputSystem.actions.FindAction("Next");
        previousScreen = InputSystem.actions.FindAction("Previous");
        screen1 = InputSystem.actions.FindAction("Screen1");
        screen2 = InputSystem.actions.FindAction("Screen2");
        screen3 = InputSystem.actions.FindAction("Screen3");
        screen4 = InputSystem.actions.FindAction("Screen4");
        screen5 = InputSystem.actions.FindAction("Screen5");

        //Method calls
        nextScreen.started += ctx => SelectScreen(currentScreen + 1);
        previousScreen.started += ctx => SelectScreen(currentScreen - 1);
        screen1.started += ctx => SelectScreen(0);
        screen2.started += ctx => SelectScreen(1);
        screen3.started += ctx => SelectScreen(2);
        screen4.started += ctx => SelectScreen(3);
        screen5.started += ctx => SelectScreen(4);
    }

    private void Update()
    {
        tankMovement.SetInput(moveAction.ReadValue<Vector2>() * prismScreens[currentScreen].moveModifier);
        turretMovement.SetInput(lookAction.ReadValue<Vector2>() * prismScreens[currentScreen].rotateModifier);
    }

    private void SelectScreen(int desiredScreen)
    {
        if (desiredScreen < 0 || desiredScreen >= prismScreens.Length)
            return;

        DOTween.Kill("Prism");
        float distanceRotationTime = rotationTime * Mathf.Abs(desiredScreen - currentScreen);
        prismCamera.DOLocalRotate(new Vector3(0, desiredScreen * 30f - 60f, 0), distanceRotationTime).SetId("Prism");
        currentScreen = desiredScreen;
    }
}
