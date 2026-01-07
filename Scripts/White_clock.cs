using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class White_clock : MonoBehaviour
{
    public float rotate_val = -6;
    DateTime localDate = DateTime.Now;
    Rigidbody2D rb;
    public int counter = 0;
    public int upperBound = 1;
    public int lowerBound = 0;
    public float rotate_val_hour = -15;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      rb = GetComponent<Rigidbody2D>();     
    }

    // Update is called once per frame
    void Update()
    {
        DateTime localDate = DateTime.Now;
        int secondTime = localDate.Second;
        int hourTime = localDate.Hour;
       //tri_Rotator(localDate);
        if (Input.GetKeyDown("p"))
        {
            counter++;
        }
        if (Input.GetKeyDown("o"))
        {
            counter--;
        }
        if (counter > upperBound)
        {
            counter = upperBound;
        }
        if (counter < lowerBound)
        {
            counter = lowerBound;
        }

        //Rotation changing secion 
        if(counter == 0)
        {
            rb.SetRotation(hourTime * rotate_val_hour);
            print(hourTime);
        }
        if (counter == 1)
        {
            rb.SetRotation(secondTime * rotate_val);
            print(secondTime);
        }  
    }
}
