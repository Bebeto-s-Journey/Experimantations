using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInputs : MonoBehaviour
{
    public MyInputMap Inputs;
    public static GameInputs _GameInputs;
    public static Action<Vector2> OnPlayerIsMoving;
    public static Action OnRightStickMoved;
    public static Action<Vector2> OnPlayerStopMoving;
    public static Action OnSwitchButtonPressed;
    public static Action OnDeepDash;
    private Vector2 MoveVector;

    private void Awake()
    {
        _GameInputs = this;
        Inputs = new MyInputMap();
        Inputs.CharacterControle.Walk.performed += Walk_performed;
        Inputs.CharacterControle.Walk.canceled += Walk_canceled;
        Inputs.CharacterControle.SwitchDimention.performed += SwitchDimention_performed;
        Inputs.CharacterControle.DeepDash.performed += DeepDash_performed;
        Inputs.CharacterControle.Look.canceled += Look_canceled; ;
    }

    private void Look_canceled(InputAction.CallbackContext obj)
    {
        OnRightStickMoved?.Invoke();
    }

    

    private void Look_performed(InputAction.CallbackContext obj)
    {
    }

    private void DeepDash_performed(InputAction.CallbackContext obj)
    {
        OnDeepDash?.Invoke();
    }

    private void SwitchDimention_performed(InputAction.CallbackContext obj)
    {
        OnSwitchButtonPressed?.Invoke();
    }

    private void Walk_canceled(InputAction.CallbackContext obj)
    {
        OnPlayerStopMoving?.Invoke(MoveVector);
    }
    private void Walk_performed(InputAction.CallbackContext obj)
    {
        MoveVector = obj.ReadValue<Vector2>();
        OnPlayerIsMoving?.Invoke(MoveVector);
    }
    private void OnEnable()
    {
        Inputs.CharacterControle.Enable();
    }

    private void OnDisable()
    {
        Inputs.CharacterControle.Disable();
    }
}
