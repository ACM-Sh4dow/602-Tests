using UnityEngine;
using UnityEngine.InputSystem;

public interface IMovementStrategy
{
    public void Jump(InputAction.CallbackContext context);
    public void Walk(InputAction.CallbackContext context);
}
