using UnityEngine;
using UnityEngine.InputSystem;
using DG.Tweening;

public class Camera_Control : MonoBehaviour
{
    //Inputs
    InputAction nextScreen;
    InputAction previousScreen;
    InputAction screen1;
    InputAction screen2;
    InputAction screen3;
    InputAction screen4;
    InputAction screen5;

    [Header("Prism Rotation")]
    [SerializeField] Transform prismCamera;
    [SerializeField] float rotationTime;
    [SerializeField] int currentScreen;
    [SerializeField] int numberOfScreens;

    private void Start()
    {
        //Mouse setting
        Cursor.lockState = CursorLockMode.Locked;

        //Find actions
        nextScreen = InputSystem.actions.FindAction("Next");
        previousScreen = InputSystem.actions.FindAction("Previous");
        screen1 = InputSystem.actions.FindAction("Screen1");
        screen2 = InputSystem.actions.FindAction("Screen2");
        screen3 = InputSystem.actions.FindAction("Screen3");
        screen4 = InputSystem.actions.FindAction("Screen4");
        screen5 = InputSystem.actions.FindAction("Screen5");

        //Method calls
        nextScreen.started += ctx => RotateCameraPrism(currentScreen + 1);
        previousScreen.started += ctx => RotateCameraPrism(currentScreen - 1);
        screen1.started += ctx => RotateCameraPrism(1);
        screen2.started += ctx => RotateCameraPrism(2);
        screen3.started += ctx => RotateCameraPrism(3);
        screen4.started += ctx => RotateCameraPrism(4);
        screen5.started += ctx => RotateCameraPrism(5);
    }

    private void RotateCameraPrism(int desiredScreen)
    {
        if (desiredScreen < 1 || desiredScreen > numberOfScreens)
            return;

        DOTween.Kill("Prism");
        float distanceRotationTime = rotationTime * Mathf.Abs(desiredScreen - currentScreen);
        prismCamera.DOLocalRotate(new Vector3(0, desiredScreen * 30f - 90f, 0), distanceRotationTime).SetId("Prism");
        currentScreen = desiredScreen;
    }
}
