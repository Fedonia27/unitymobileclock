using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using System.Globalization;

public class New_calendar : MonoBehaviour
{
    public TMP_Text main_text;
    DateTime funny_start;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GregorianCalendar gregorian = new GregorianCalendar();
        funny_start = new DateTime(2021, 5, 23, 0, 0, 0, gregorian);
        print(funny_start);
        print(DateTime.Now);   
    }

    // Update is called once per frame
    void Update()
    {
        DateTime localDate = DateTime.Now;
        TimeSpan time_since = localDate.Subtract(funny_start);
        // print(time_since);
        Double days_since_untrunc = time_since.TotalDays;
        Double days_since = Math.Truncate(days_since_untrunc);
        main_text.SetText("Alt " + days_since);   
    }
}
