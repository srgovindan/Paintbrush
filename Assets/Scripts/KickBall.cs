using UnityEngine;
using UnityEngine.InputSystem;

public class KickBall : MonoBehaviour
{
    public float power = 5f;
    Rigidbody2D rb;
    private InputAction kickAction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        kickAction = InputSystem.actions.FindAction("Kick");
    }

    void Update()
    {
        if (kickAction.WasPressedThisFrame())
            rb.AddForce(Vector2.up * power, ForceMode2D.Impulse);
        //we didn't have to add an if statement to make left mouse click work
    }
}