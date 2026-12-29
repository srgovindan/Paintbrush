using UnityEngine;
using UnityEngine.InputSystem;

public class Stencil : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.pKey.isPressed)
        {
            Dress(Color.rosyBrown, 2.0f);
        }

        if (Keyboard.current.oKey.isPressed)
        {
            Dress(Color.turquoise, 3f);
        }
        
        //TODO: implement the below 
        //check if 'i' key is pressed 
        //call the dress function 
        //make it pink 
        //make it 4.2 size
    }

    public void Dress(Color paint, float size)
    {
        GetComponent<SpriteRenderer>().color = paint;
        transform.localScale = new Vector3(size, size, 1);
    }
}
