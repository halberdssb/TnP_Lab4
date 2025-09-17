using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    public static InputHandler Instance;

    private Vector2 _moveInput;
    private bool _shootPressed;
    private bool _resetPressed;

    public Vector2 MoveInput
    {
        get { return _moveInput; }
    }

    public bool ShootPressed
    {
        get { return _shootPressed; }
    }

    public bool ResetPressed
    {
        get { return _resetPressed; }
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(Instance);
        }

        Instance = this;
    }

    public void OnMove(InputValue input)
    {
        _moveInput = input.Get<Vector2>();
    }

    public void OnShoot(InputValue input)
    {
        _shootPressed = input.isPressed;
    }

    public void OnReset(InputValue input)
    {
        _resetPressed = input.isPressed;
    }
}
