using UnityEngine;
using UnityEngine.InputSystem;

public class KickBall : MonoBehaviour
{
    public float power = 5f;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            rb.AddForce(Vector2.up * power, ForceMode2D.Impulse);
    }
}