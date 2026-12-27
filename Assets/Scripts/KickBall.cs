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
        //now we made it so that the ball will only kick when the player releases the mouse button
        if (kickAction.WasReleasedThisFrame())
            rb.AddForce(Vector2.up * power, ForceMode2D.Impulse);
        //we didn't have to add an if statement to make left-mouse click work
    }
}