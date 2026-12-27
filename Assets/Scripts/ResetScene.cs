using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

//this script will reset the scene when the player presses R
public class ResetScene : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        //if the player presses R, reset the scene 
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
