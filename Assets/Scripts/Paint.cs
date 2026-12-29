using System;
using UnityEngine;

public class Paint : MonoBehaviour
{
    public float size;
    public Color paint = Color.yellow;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.localScale = new Vector3(width, height, 1);
        GetComponent<SpriteRenderer>().color = paint;
        //TODO: should we use squares or rectangles?
    }

    public float width;
    public float height;

}
