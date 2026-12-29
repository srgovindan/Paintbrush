using UnityEngine;
using UnityEngine.InputSystem;

public class Mood : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.isPressed)
        {
            GetComponent<SpriteRenderer>().color = Color.bisque;
        }
        else if (Keyboard.current.enterKey.isPressed)
        {
            GetComponent<SpriteRenderer>().color = Color.crimson;
        }
        else
        {
            GetComponent<SpriteRenderer>().color = Color.lavender;
        }
    }
}
