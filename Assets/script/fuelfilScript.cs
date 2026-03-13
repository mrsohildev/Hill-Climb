using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fuelfilScript : MonoBehaviour
{
    [SerializeField] private fuelScript fuelScript;
    public AudioSource AudioSource;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            fuelScript.currentfuel = 100;
            Destroy(gameObject);
            AudioSource.Play(); 
        }         
    }       
}

