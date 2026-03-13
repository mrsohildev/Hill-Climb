using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _distance;
    [SerializeField] private Transform _playerpos;

    private Vector2 startpos;
    // Start is called before the first frame update
    void Start()
    {
        startpos = _playerpos.position;
    }

    // Update is called once per frame
    void Update()
    {
        
        Vector2 distance = (Vector2)_playerpos.position - startpos;
        distance.y = 0f;
        if(distance.x <= 0)
        {
            distance.x = 0; 
        }
        _distance.text = distance.x.ToString("F0")+"m";
    }
}
