using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Rendering;
using System;


public class visualDamage : MonoBehaviour
{

    public GameObject damageVisual;
    public GameObject player;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = PlayerScript.Player.transform.gameObject;

        StartCoroutine(ThisCoroutine());
        gameObject.GetComponent<Renderer>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Boss.Enemy.hasAttacked)
            
        {
            gameObject.GetComponent<Renderer>().enabled = true;
        }
        else
        {
            gameObject.GetComponent<Renderer>().enabled = false;
        }
    }
    private IEnumerator ThisCoroutine()
    {    
          
        while (true)
        {
            
            //Do something
            // Swinged= false;

            // Debug.Log ("not working");
            // attackImageAlpha =+ 0.10;w


            if (Boss.Enemy.hasAttacked)
            {

                
                // yield return //visualDamage.SetActive(true);
                yield return new WaitForSecondsRealtime(0.2f);
                yield return gameObject.GetComponent<Renderer>().enabled = true;
                
                gameObject.SetActive(true);
                //fsdadsa
                
            }
            else
            {
                //yield return new WaitForSecondsRealtime(0.5f);

                yield return gameObject.GetComponent<Renderer>().enabled = false;
                gameObject.SetActive(false);
            }
            //   attackImageAlpha = 0;
            //  StartCoroutine(StartingCororutine());

            // gameObject DangerZone;
            // Swinged = true;

            // Debug.Log ("working");
            //Sthm sthm new Stuff

        }
    }
}
