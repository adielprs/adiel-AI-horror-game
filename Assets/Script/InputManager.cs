using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour, GameInputAction.IPlayerActions
{
    [SerializeField]
    private PlayerCharacterMovement _characterMovement;

    public UnityEvent OnInteractInput;

    private GameInputAction _inputAction;

    private void Awake()
    {
        if (_characterMovement == null)
        {
            Debug.LogError("PlayerCharacterMovement reference is not assigned.", this);
            enabled = false;
            return;
        }

        _inputAction = new GameInputAction();
        _inputAction.Enable();
        _inputAction.Player.Enable();
        _inputAction.Player.SetCallbacks(this);
    }

    private void OnDestroy()
    {
        if (_inputAction != null)
        {
            _inputAction.Player.RemoveCallbacks(this);
            _inputAction.Player.Disable();
            _inputAction.Disable();
            _inputAction.Dispose();
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        _characterMovement.SetMoveDirection(context.ReadValue<Vector2>());
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnInteractInput?.Invoke();
        }
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            _characterMovement.SetSprint(true);
        }

        if (context.canceled)
        {
            _characterMovement.SetSprint(false);
        }
    }
}