using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RingLogic : MonoBehaviour
{
    public int ringsCollected = 0;

    //when the player touches a ring increase score
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ringsCollected++;

            Debug.Log("Current Score is" + ringsCollected);
        }
    }
}
