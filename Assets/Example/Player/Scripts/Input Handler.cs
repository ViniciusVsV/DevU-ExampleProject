using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class InputHandler : MonoBehaviour
{
    [SerializeField] private MovementController movementController;

    private float dashCooldownTimer;

    private void Update()
    {
        if (dashCooldownTimer > Mathf.Epsilon)
            dashCooldownTimer -= Time.deltaTime;
    }



    //Detecção do input de pulo
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
            movementController.Jump();
    }




    //Detecção do input de andar
    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector2 moveDirection = context.ReadValue<Vector2>();
            moveDirection = moveDirection.normalized;

            movementController.moveDirection = (int)moveDirection.x;
        }
        else
            movementController.moveDirection = 0;
    }
}