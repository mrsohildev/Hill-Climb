using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class charcterHeadDownekill : MonoBehaviour
{
    [SerializeField] private AudioSource m_AudioSource; 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "ground")
        {
            Time.timeScale = 0f;
            m_AudioSource.Play();   
            
        }
    }
}
