using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Rendering;
using System;


public class VisualDamage : MonoBehaviour
{

   // public GameObject damageVisual;
    public GameObject player;

    public AudioSource audioSource;
    public AudioClip SlowdownSound;
    public float volume = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = PlayerScript.Player.transform.gameObject;
       
        //  StartCoroutine(ThisCoroutine());
        // PlayerScript.Player.damageVisual.GetComponent<Renderer>().enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        //  if (Boss.Enemy.hasAttacked)

        // {
        // gameObject.GetComponent<Renderer>().enabled = true;
        // }
        // else
        //  {
        //    gameObject.GetComponent<Renderer>().enabled = false;
        // }
      //  StartCoroutine(ThisCoroutine());
    }
    //public void playerHit() {
    //if (Boss.Enemy.hasAttacked == true)
    //    {
    //        gameObject.GetComponent<Renderer>().enabled = true;
    //    }
    //    else
    //    {
    //        gameObject.GetComponent<Renderer>().enabled = false;



    //    }

    public IEnumerator PlayerWasHit()
    {

        // while (true)
        // {

        //Do something
        // Swinged= false;

        // Debug.Log ("not working");
        // attackImageAlpha =+ 0.10;w
        PlayerScript.Player.canTakeDamage = false;


        audioSource.PlayOneShot(SlowdownSound, volume);
        // gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(0.1f);

                yield return gameObject.GetComponent<Renderer>().enabled = false;
       // AudioSource.PlayClipAtPoint(SlowdownSound, volume);
                //gameObject.GetComponent<PlayerScript>().KnockBack();

                //gameObject.SetActive(true);
                //fsdadsa

                // }
                // else
                //{
                yield return new WaitForSecondsRealtime(0.1f);

                yield return gameObject.GetComponent<Renderer>().enabled = true;
        
        gameObject.GetComponent<PlayerScript>().hitToSlowdown();
              yield return new WaitForSecondsRealtime (3f);
              gameObject. GetComponent<PlayerScript>().RestoreSpeed ();
        PlayerScript.Player.canTakeDamage = true;


        // gameObject.SetActive(false);
        // }
        //   attackImageAlpha = 0;
        //  StartCoroutine(StartingCororutine());

        // gameObject DangerZone;
        // Swinged = true;

        // Debug.Log ("working");
        //Sthm sthm new Stuff

        // }
    }

}
