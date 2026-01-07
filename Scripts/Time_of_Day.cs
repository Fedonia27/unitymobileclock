using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using System.Globalization;

public class Time_of_Day : MonoBehaviour
{
    public TMP_Text main_text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        DateTime localDate = DateTime.Now;
        string f_date = localDate.ToString("hh:mm tt");
        //print(f_date);
        main_text.SetText(f_date); 

    }
}
