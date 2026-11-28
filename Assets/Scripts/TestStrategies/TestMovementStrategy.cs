using UnityEngine;
using UnityEngine.InputSystem;

public interface TestMovementStrategy
{
    public void Jump(InputAction.CallbackContext context);
    public void Walk(InputAction.CallbackContext context);
}
