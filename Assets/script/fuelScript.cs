using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class fuelScript : MonoBehaviour
{
    // Start is called before the first frame update    
    [SerializeField] private Slider Fuelslider;
    [SerializeField] private float maxfuel;
    public float currentfuel;
    public float drainspeed ;   
    void Start()
    {
        currentfuel = maxfuel;
    }

    // Update is called once per frame
    void Update()
    {
        if(currentfuel <= 0)
        {
            Time.timeScale = 0;
        }        
        currentfuel -= Time.deltaTime * drainspeed;
        fuelmode();
    }
    public void fuelmode()
    {
        Fuelslider.value = currentfuel;         
    }
}
