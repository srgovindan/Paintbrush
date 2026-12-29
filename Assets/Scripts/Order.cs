using UnityEngine;

public class Order : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(3f, 0, 0);
        Debug.Log("I went to the right");
        transform.position = new Vector3(-3f, 0, 0);
        Debug.Log("I went to the left");
        GetComponent<SpriteRenderer>().color = Color.orangeRed;
        
        //TODO: make this square green and move it to the top right corner of the screen
    }
    
}
