using UnityEngine;

namespace Player
{

    [RequireComponent(typeof(InputManager))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField]
        private float _speed;

        private InputManager _inputManager;

        private void Start()
        {
            _inputManager = GetComponent<InputManager>();
        }

        private void Update()
        {
            Vector2 offset = CalculateOffset();
            transform.position += (Vector3)offset;
        }

        private Vector2 CalculateOffset()
        {
            Vector2 moveDirection = _inputManager.GetMoveDirection();

            return moveDirection * _speed * Time.deltaTime;
        }


    }

}
