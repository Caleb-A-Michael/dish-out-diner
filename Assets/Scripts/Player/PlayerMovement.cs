using UnityEngine;

namespace Player {

[RequireComponent(typeof(InputManager))]
public class PlayerMovement : MonoBehaviour
{
    private InputManager _inputManager;

    private void Start()
    {
        _inputManager = GetComponent<InputManager>();
    }

    private void Update()
    {
        Vector2 moveDirection = _inputManager.GetMoveDirection();
        Debug.Log(moveDirection);
    }

}

}
