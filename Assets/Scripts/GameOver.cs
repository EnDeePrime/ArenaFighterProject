using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void RestartButton()
    {
        Debug.Log("RestartButton called");
        SceneManager.LoadScene("Scenes/SampleScene");
    }

    public void ExitButton()
    {
        Debug.Log("ExitButton called");
        SceneManager.LoadScene("StartGame");
    }

}
