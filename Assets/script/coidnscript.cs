using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class coidnscript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI cointext;
    [SerializeField] private float coincount;
    public AudioSource coinesound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "coin")
        {
            Destroy(collision.gameObject);
            coinesound.Play();
            coincount++;
        }
    }
    private void Update()
    {
        
        cointext.text = coincount.ToString();
    }
   
}
