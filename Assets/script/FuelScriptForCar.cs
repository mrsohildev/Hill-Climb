using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class FuelScriptForCar : MonoBehaviour
{
    public static FuelScriptForCar instance;
    [SerializeField] private Image fuelimage;
    [SerializeField] float maxfuel;

    public float currentamoutn;
    public float drainspeed;

    public void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }
    private void Start()
    {
        currentamoutn = maxfuel;
    }
    public void Update()
    {
        currentamoutn -= Time.deltaTime * drainspeed;
        fuelimagemode();
    }
    public void fuelimagemode()
    {
        fuelimage.fillAmount = (currentamoutn /maxfuel);          
    }
}
    
