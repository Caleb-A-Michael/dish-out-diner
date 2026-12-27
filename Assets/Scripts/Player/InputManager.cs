using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{

    public class InputManager : MonoBehaviour
    {
        private InputAction _moveAction;

        private void Start()
        {
            _moveAction = InputSystem.actions.FindAction("Move");
        }

        public Vector2 GetMoveDirection()
        {
            return _moveAction.ReadValue<Vector2>();
        }
    }

}
