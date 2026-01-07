using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class UI_Color_Picker : MonoBehaviour
{
    public TMP_Text hourText;
    public TMP_Text minuteText;
    public TMP_Text secondText;
    public int counter = 0;
    public int upperBound = 1;
    public int lowerBound = 0;
    Color Fedoniblue = new Color32(0, 0, 255, 255);
    Color Fedonilight = new Color32(0, 196, 255, 255);
    Color Fedoniwhite = new Color32(255, 255, 255, 255);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hourText.color = Fedoniwhite;
        minuteText.color = Fedoniblue;
        secondText.color = Fedonilight;  
    }

    // Update is called once per frame
    void Update()
    {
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
        if (counter == 0)
        {
            hourText.color = Fedoniwhite;
            minuteText.color = Fedoniblue;
            secondText.color = Fedonilight;
            print(secondText.color);
        }
        if (counter == 1)
        {
            hourText.color = Fedoniblue;
            minuteText.color = Fedonilight;
            secondText.color = Fedoniwhite;
            print(secondText.color);
        }
    }
}
