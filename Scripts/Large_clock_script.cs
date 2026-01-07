using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class Large_clock_script : MonoBehaviour
{
    public float rotate_val = -6;
    DateTime localDate = DateTime.Now;
    Rigidbody2D rb;
    public int counter = 0;
    public int upperBound = 1;
    public int lowerBound = 0;
    public float rotate_val_hour = -15;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void tri_Rotator(DateTime current_time)
    //{
        //int minutetime = current_time.Minute;
        //rb.SetRotation(minutetime * rotate_val);
    //}
    //void clock_tick (DateTime current_time, counter)
    //{
        //if(counter == 0)
        //{
        //int minuteTime = current_time.Minute;
        //rb.SetRotation(minutetime * rotate_val);  
        //}
        //if (counter == 1)
        //{
           // int hourTime = current_time.Minute;
            //rb.SetRotation(minutetime * rotate_val);
        //}

                
        
    //} 
    void Start()
    {
      rb = GetComponent<Rigidbody2D>();  
    }

    // Update is called once per frame
    void Update()
    {
        DateTime localDate = DateTime.Now;
        int minuteTime = localDate.Minute;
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
            rb.SetRotation(minuteTime * rotate_val);
            //print("zeroooo!");
        }
        if (counter == 1)
        {
            rb.SetRotation(hourTime * rotate_val_hour);
            //print("omneee!");
        }
    }
}
