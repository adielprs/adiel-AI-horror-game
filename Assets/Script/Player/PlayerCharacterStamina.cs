using UnityEngine;

public class PlayerCharacterStamina : MonoBehaviour
{
    [SerializeField]
    private float _maxStamina = 100f;

    [SerializeField]
    private float _sprintStaminaCost = 20f;

    [SerializeField]
    private float _staminaRegenValue = 20f;

    [SerializeField]
    private PlayerCharacterMovement _characterMovement;

    public float _currentStamina;

    private void Awake()
    {
        if (_characterMovement == null)
        {
            Debug.LogError("PlayerCharacterMovement reference is not assigned.", this);
            enabled = false;
            return;
        }

        _currentStamina = _maxStamina;
    }

    public void CalculateStamina()
    {
        if (_characterMovement.IsSprint && _characterMovement.IsMoving)
        {
            _currentStamina = Mathf.Max(
                0f,
                _currentStamina - _sprintStaminaCost * Time.deltaTime);

            if (_currentStamina <= 0f)
            {
                _characterMovement.SetSprint(false);
            }
        }
        else
        {
            _currentStamina = Mathf.Min(
                _maxStamina,
                _currentStamina + _staminaRegenValue * Time.deltaTime);
        }
    }

    private void Update()
    {
        CalculateStamina();
    }
}