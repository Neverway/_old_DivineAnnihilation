using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CountdownScript : MonoBehaviour
{
    public TMP_Text countdownText;
    private DateTime targetDate;

    private void Start()
    {
        // Set the target date to October 27, 2023
        targetDate = new DateTime(2023, 10, 27);

        // Start the countdown coroutine
        StartCoroutine(StartCountdown());
    }

    private IEnumerator StartCountdown()
    {
        while (true)
        {
            // Calculate the time remaining until the target date
            TimeSpan remainingTime = targetDate - DateTime.Now;

            // Check if the target date has passed
            if (remainingTime.TotalSeconds <= 0)
            {
                countdownText.text = "0 : 0 : 0 : 0";
                yield break;
            }

            // Format the remaining time as days, hours, minutes, and seconds
            string countdownString = string.Format("{0:D2} : {1:D2} : {2:D2} : {3:D2}",
                remainingTime.Days, remainingTime.Hours, remainingTime.Minutes, remainingTime.Seconds);

            // Update the text object with the countdown value
            countdownText.text = countdownString;

            yield return new WaitForSeconds(1f); // Wait for 1 second before updating the countdown
        }
    }
}