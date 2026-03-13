using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverScript : MonoBehaviour
{
    public static GameOverScript instance;
    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        Time.timeScale = 1;
    }   
    // Update is called once per frame
    void Update()
    {
        Time.timeScale= 0;
    }
}
