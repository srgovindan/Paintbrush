using System;
using UnityEngine;


//when a gameobject enters this trigger
//we will increase the score 
public class Goal : MonoBehaviour
{
    private int score;
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("something entered the trigger! " + other.name);
        //increase the score 
        score = score + 10;
        Debug.Log("Score: "+score);
    }
}
