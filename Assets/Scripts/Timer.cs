using UnityEngine;

public class Timer : MonoBehaviour
{
    
    private float timePassed;
    public float timeLimit = 10f;
    public bool isTimerOn;
    
    // Update is called once per frame
    void Update()
    {
        //keep track of time that has passed
        //when we pass the time limit, we will print a message

        //only count time if the timer is on
        if (isTimerOn)
        {
           RunTimer();
        }

        if (timePassed >= timeLimit)
        {
            //time is up!
            Debug.Log("Time is up!");
        }

        Debug.Log("Time passed: " + timePassed);

    }


    public void RunTimer()
    {
        timePassed = timePassed + Time.deltaTime;
    }

    public void ResetTimer()
    {
        timePassed = 0;
    }
}
