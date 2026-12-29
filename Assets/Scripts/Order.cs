using UnityEngine;

public class Order : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(3f, 0, 0);
        transform.position = new Vector3(-3f, 0, 0);
        GetComponent<SpriteRenderer>().color = Color.orange;
        
        //TODO: make this square green and move it to the top right corner of the screen
    }
    
}
