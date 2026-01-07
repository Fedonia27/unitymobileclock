    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using TMPro;
    using System;

public class Triangle_rotate : MonoBehaviour
{

    public float rotate_val = -6;
    //public float rotate_val_hour = -15;
    DateTime localDate = DateTime.Now;
    Rigidbody2D rb;
    public int counter = 0;
    public int upperBound = 1;
    public int lowerBound = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    /*void tri_Rotator(DateTime current_time)
    {
        int secondtime = current_time.Second; // this controls the second hand 
        rb.SetRotation(secondtime*rotate_val);
    }  */
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        DateTime localDate = DateTime.Now;
        int secondTime = localDate.Second;
        int minuteTime = localDate.Minute;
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
            rb.SetRotation(secondTime * rotate_val);
            print("zeroooo!");
        }
        if (counter == 1)
        {
            rb.SetRotation(minuteTime * rotate_val);
            print("omneee!");
        }
    }
}
