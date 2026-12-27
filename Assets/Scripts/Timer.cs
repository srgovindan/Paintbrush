using UnityEngine;

/// <summary>
/// this script keeps track of time that has passed and print a message when the time is up
/// the debug logs are currently commented out, you can uncomment them to see the timer in action 
/// </summary>
public class Timer : MonoBehaviour
{
    private float timePassed;
    public float timeLimit = 2f;
    public bool isTimerOn;
    
    // Update is called once per frame
    void Update()
    {
        //only count time if the timer is on
        if (isTimerOn)
        {
           RunTimer();
        }

        //check if the time is up
        if (timePassed >= timeLimit)
        {
            //time is up!
            //TODO: your code can do something here
            Debug.Log("Time is up!");
            ResetTimer();
        }
    }

    //this function will run the timer
    public void RunTimer()
    {
        timePassed = timePassed + Time.deltaTime;
        Debug.Log("Time passed: " + timePassed);
    }

    //this function will reset the timer
    public void ResetTimer()
    {
        timePassed = 0;
        ToggleTimer(false);
        Debug.Log("Timer reset");
    }

    //this function will toggle the timer on and off
    public void ToggleTimer(bool isOn)
    {
        isTimerOn = isOn;
    }
}
