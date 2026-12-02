using UnityEngine;

public class PlayerCharacterMovement : MonoBehaviour
{
    [SerializeField]
    private CharacterController _characterController;

    [SerializeField]
    private float _walkSpeed = 1f;

    [SerializeField]
    private float _sprintSpeed = 2f;

    [SerializeField]
    private float _acceleration = 0.5f;

    [SerializeField]
    private float _gravityScale = 1f;

    private Vector3 _movementDirection;
    private Vector3 _velocityXZ;
    private float _currentSpeed;
    private float _velocityY;
    private bool _isGrounded;
    private bool _isSprint;

    private void Reset()
    {
        _characterController = GetComponent<CharacterController>();
    }

    public void SetMoveDirection(Vector2 inputDirection)
    {
        _movementDirection = new Vector3(inputDirection.x, 0f, inputDirection.y);
    }

    public void SetSprint(bool isSprint)
    {
        _isSprint = isSprint;
    }

    private void CalculateAcceleration()
    {
        if (_movementDirection.magnitude > 0.01f)
        {
            float speedChange = _acceleration * Time.deltaTime;
            if (_isSprint)
            {
                _currentSpeed += speedChange;
            }
            else
            {
                _currentSpeed -= speedChange;
            }

            _currentSpeed = Mathf.Clamp(_currentSpeed, _walkSpeed, _sprintSpeed);
        }
        else
        {
            _currentSpeed = 0f;
        }
    }

    private void CalculateVelocityXZ()
    {
        if (_movementDirection.magnitude > 0.01f)
        {
            Transform cameraTransform = Camera.main != null ? Camera.main.transform : null;

            Vector3 direction;
            if (cameraTransform != null)
            {
                Vector3 xDirection = _movementDirection.x * cameraTransform.right;
                Vector3 zDirection = _movementDirection.z * cameraTransform.forward;
                direction = xDirection + zDirection;
                direction.y = 0f;
            }
            else
            {
                direction = _movementDirection;
            }

            _velocityXZ = direction.normalized * _currentSpeed * Time.deltaTime;
        }
        else
        {
            _velocityXZ = Vector3.zero;
        }
    }

    private void CheckIsGrounded()
    {
        Bounds bounds = _characterController.bounds;
        float groundCheckDistance = bounds.extents.y + _characterController.skinWidth + 0.05f;
        _isGrounded = Physics.Raycast(
            bounds.center,
            Vector3.down,
            groundCheckDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);
    }

    private void ResetVelocityY()
    {
        if (_isGrounded && _velocityY < 0f)
        {
            _velocityY = -2f;
        }
    }

    public void Move()
    {
        if (_characterController == null)
        {
            return;
        }

        CalculateVelocityXZ();
        _velocityY += Physics.gravity.y * _gravityScale * Time.deltaTime;

        Vector3 velocity = new Vector3(
            _velocityXZ.x,
            _velocityY * Time.deltaTime,
            _velocityXZ.z);
        _characterController.Move(velocity);
    }

    private void Update()
    {
        if (_characterController == null)
        {
            return;
        }

        CheckIsGrounded();
        CalculateAcceleration();
        ResetVelocityY();
        Move();
    }

    public bool IsSprint => _isSprint;
    public bool IsMoving => _movementDirection.magnitude > 0.01f;
}