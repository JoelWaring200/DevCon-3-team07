using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class scoreLogic : MonoBehaviour
{
    //amount each ring collected is work
    public int pointsPerRing = 100;
    //penalty to score for each second played
    public int secondPenalty = 1;

    //variable for calculating amount of time player has played
    private float playTime = 0f;
    //check that the player is still playing
    private bool isPlaying = true;

    //Call ringLogic script for current rings collected
    private RingLogic currentRings;

    public TMP_Text scoreText; // Assign in the Unity Inspector
    public TMP_Text wordText; // Assign in the Unity Inspector

    private void Start()
    {
        //hide text
        scoreText.gameObject.SetActive(false);
        wordText.gameObject.SetActive(false);
    }
    void Update()
    {
        if (isPlaying)
        {
            playTime += Time.deltaTime;
        }
    }

    //calculate the players score
    public int GetCurrentScore()
    {
       //times rings collected by points per ring
        int ringPoints = currentRings.ringsCollected * pointsPerRing;
        //calculate total play time by second penalty
        int timePenalty = Mathf.FloorToInt(playTime) * secondPenalty;

        //return total for total amount of points for rings by the second penalty
        //use Mathf.Max to avoid a negative score
        return Mathf.Max(0, ringPoints - timePenalty);
    }

    public void EndLevel()
    {
        isPlaying = false;
        Debug.Log("Final Score: " + GetCurrentScore());
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
           EndLevel();
           
            // Convert int to string and display it
            scoreText.text = GetCurrentScore().ToString();

            //display text
            scoreText.gameObject.SetActive(true);
            wordText.gameObject.SetActive(true);

        }
    }
}
