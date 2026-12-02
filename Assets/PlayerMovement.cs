using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 moveDirection;

    public void SetMoveDirection(Vector2 direction)
    {
        moveDirection = direction;
    }

    private void Update()
    {
        Vector3 movement = new Vector3(
            moveDirection.x,
            0f,
            moveDirection.y
        );

        transform.Translate(movement * 5f * Time.deltaTime);
    }
}
