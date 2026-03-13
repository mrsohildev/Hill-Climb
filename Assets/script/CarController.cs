using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CarController : MonoBehaviour
{
    [SerializeField] private float frawardmaltipalyTospeed = 0; //sirf ye bata ne k liyas ki kab rukkna hai 
    [SerializeField] private float backmaltipalyTospeed = 0; //sirf ye bata ne k liyas ki kab rukkna hai 

    public bool isfarwardbuttonON = false;
    public bool isfarwardbuttonOFF = true;

    public bool isbackbuttonON = false;
    public bool isbackbuttonOFF = true;

    public bool isBreackON = false;
    public bool isBreackOFF = true;

    public bool iSBreackPonterEnter = false;
    public bool iSBreackPonterExite = false;

    public Rigidbody2D frountRB;
    public Rigidbody2D backRB;
    public Rigidbody2D CarBody;
    public int speed;
    public float rotation = 300f;

    public Image forwardImage;
    public Image backwardImage;

    public Sprite pressF;
    public Sprite unpressF;

    public Sprite pressB;
    public Sprite unpressB;        
    private void Start()
    {
        forwardImage.sprite = unpressF;
        backwardImage.sprite = unpressB;
    }
    private void Update()
    {

    }
    private void FixedUpdate()
    {        
        farwardbuttoncheckONOFF();
        backwardbuttoncheckONOFF();
        forwardAndBackward();
    }
    public void forwardAndBackward()
    {
        frountRB.AddTorque(frawardmaltipalyTospeed * -speed*Time.deltaTime);
        backRB.AddTorque(backmaltipalyTospeed * speed * Time.deltaTime);
       // CarBody.AddTorque(frawardmaltipalyTospeed * rotation * Time.deltaTime);
    }

    public void farwardbuttonONMode()
    {
        isfarwardbuttonON = true;
        isfarwardbuttonOFF = false;
    }
    public void farwardbuttonOFFMode()
    {
        isfarwardbuttonOFF = true;
        isfarwardbuttonON = false;
    }
    public void farwardbuttoncheckONOFF()
    {
        if (isfarwardbuttonON)
        {
            frawardmaltipalyTospeed = 1;
            forwardImage.sprite = pressF;
        }
        else
        {
            frawardmaltipalyTospeed = 0;
            forwardImage.sprite = unpressF;
        }
    }
    public void BackbuttonONmode()
    {
        isbackbuttonON = true;
        isbackbuttonOFF = false;
    }
    public void BackbuttonOFFmode()
    {
        isbackbuttonOFF = true;
        isbackbuttonON = false;
    }
    public void backwardbuttoncheckONOFF()
    {
        if (isbackbuttonON)
        {
            backmaltipalyTospeed = 1;
            backwardImage.sprite = pressB;
        }
        else
        {
            backmaltipalyTospeed = 0;
            backwardImage.sprite = unpressB;
        }
    }
    public void BreackingON()
    {
        isBreackON = true;
        isBreackOFF = false;
    }
    public void BreackingOFF()
    {
        isBreackON = false;
        isBreackOFF = true;
    }
    //public void BreackingSystem()
    //{
    //    if (isBreackON)
    //    {
    //        frontRightwheelCollider.brakeTorque = breckValu;
    //        forntLeftwheelCollider.brakeTorque = breckValu;
    //        backRightwheelCollider.brakeTorque = breckValu;
    //        backLeftwheelCollider.brakeTorque = breckValu;

    //    }
    //    if (isBreackOFF && isfarwardbuttonON || isbackbuttonON) // ager dono input meun se koi bhoii ek ON hai toh brack bhi off ho jaeyee
    //    {
    //        frontRightwheelCollider.brakeTorque = breckValu * 0;
    //        forntLeftwheelCollider.brakeTorque = breckValu * 0;
    //        backRightwheelCollider.brakeTorque = breckValu * 0;
    //        backLeftwheelCollider.brakeTorque = breckValu * 0;

    //    }


    //}



}


