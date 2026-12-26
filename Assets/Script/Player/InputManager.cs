using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    public static Vector3 movement;
    private PlayerInput playerInput_;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        playerInput_ = new PlayerInput();
    }

    // Update is called once per frame
    void Update()
    {
        movement = playerInput_.actions["Movement"].ReadValue<Vector2>();

    }
}
