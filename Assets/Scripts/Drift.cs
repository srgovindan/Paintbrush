using UnityEngine;

public class Drift : MonoBehaviour
{
    public float speed = 2f;

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + new Vector3(speed * Time.deltaTime, 0, 0);
        
        //TODO: make the square move diagonally up and to the left 
        //TODO: make the square move three times as fast in the y-axis
    }
}
