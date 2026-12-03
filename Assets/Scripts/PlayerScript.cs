using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class PlayerScript : MonoBehaviour
{
    //again
    public static PlayerScript Player;
    public float Speed = 3f;
    private float playerClock;
    private Rigidbody2D rb;
    private InputAction moveInput;

    Vector2 move;
    public bool canAttack; // Allows player to attack nearby enemies
    public GameObject nearbyEnemy; // Empty gameobject that will store nearby enemy upon collision (with trigger collider)

    public int health = 3;

    public Image boardHealth;
    public Sprite[] boardSprites;
    public int healthIndex = 0; // current index in array. ( what ever this equals is going to be the image we display from the sprite array)
    public GameObject damageVisual;
    public float jumpAmount;
    private bool grounded;


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        Player = this;

    }
    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();

    }

    void FixedUpdate()
    {
        rb.linearVelocity = move * Speed;
    }

    // Update is called once per frame
    void Update()
    {
        //  Debug.Log(rb.linearVelocity);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector2.up * jumpAmount, ForceMode2D.Impulse);
            Debug.Log("im jumping!!!");

        }





        if (Input.GetKeyDown(KeyCode.T))
        {
            ResetTheGame();
        }
        Vector2 rawMove = moveInput.ReadValue<Vector2>();
        move = rawMove;

        if (Input.GetKeyDown(KeyCode.E) && canAttack)
        {
            // Upon attacking, destroy nearbyEnemy if there is currently a reference to it 
            if (nearbyEnemy != null)
            {
                if (nearbyEnemy.GetComponent<Boss>().health > 0)
                {
                    nearbyEnemy.GetComponent<Boss>().TakeDamage(10);
                }
                else
                {
                    Destroy(nearbyEnemy);
                }
            }
            else
            {
                Debug.Log("THERE IS NO ENEMY HERE");
            }

            if (Time.deltaTime > 0)
            {
                playerClock += 1;
            }

            if (playerClock > 300f)
            {
                playerClock = 0;
                Speed += 1;
            }
            else if (Speed >= 30)
            {
                Speed = 30f;
            }


        }

        if (boardHealth.sprite != boardSprites[healthIndex])
        {

            Debug.Log("yoooo");
            boardHealth.sprite = boardSprites[healthIndex];
        }
        if (health == 0)
        {
            ResetTheGame();
        }
    }


    public void Move(InputAction.CallbackContext context)

    {
        //moveInput = context.ReadValue<Vector2>();
        // Debug.Log("YERR");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        //collision.gameObject.GetComponent<Rigidbody2D>().simulated=false;
        //Destroy(gameObject);
        // Speed = 0;
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        // Check if an enemy enters collider
        if (collider.CompareTag("Boss"))
        {
            canAttack = true; // Allow attack
            nearbyEnemy = collider.gameObject; // Sets collision object to the nearbyEnemy object reference
        }
    }

    void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("Boss"))
        {
            canAttack = false; // Prevent attack
            nearbyEnemy = null; // Removes enemy from nearbyEnemy reference when enemy exits collider
        }


    }

    public void TakeDamage()
    {
        health--;
        healthIndex++;
         StartCoroutine(gameObject.GetComponent<VisualDamage>().PlayerWasHit());
        Debug.Log("ow");
       // damageVisual.SetActive(false);
        //if (true)
        //{
        //    damageVisual.GetComponent<Renderer>().enabled = true;
        //    //  PlayerScript.Player.damageVisual.SetActive(true);
        //}
        //else if (false)
        //{
        //    damageVisual.GetComponent<Renderer>().enabled = false;
        //    // PlayerScript.Player.damageVisual.SetActive(false);
        //}



    }



    void OnCollisionEnter(Collision col)
    {
        //  col.gameObject.GetComponent<PlayerScript>().TakeDamage(5);
        // Debug.Log("-5");
        // if (col.gameObject.CompareTag("Ground"))
        // {
        //     grounded = true;
        //}
    }






    private void ResetTheGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
   // private IEnumerator hitTaken()
   // {
      

            //Do something
            // Swinged= false;

            // Debug.Log ("not working");
            // attackImageAlpha =+ 0.10;w


        //    if(damageVisual.activeInHierarchy) damageVisual.SetActive(false);
        
        //{
        //    Debug.Log("boss hit me ");

        //   // yield return PlayerScript.Player.damageVisual.GetComponent<Renderer>().enabled = false;
        //   // yield return (damageVisual.activeInHierarchy) damageVisual.SetActive(false);
        //    yield return new WaitForSecondsRealtime(0.2f);
        //      //damageVisual.GetComponent<Renderer>().enabled = true;
        //      damageVisual.SetActive(true);
        //    yield return new WaitForSecondsRealtime (0.2f);
        //    // damageVisual.GetComponent<Renderer>().enabled = false;
        //    damageVisual.SetActive(false);

        //}
           // else
           // {
                //yield return new WaitForSecondsRealtime(0.5f);

            //  yield return PlayerScript.Player.damageVisual.GetComponent<Renderer>().enabled = false;
            //}

      //  }
    
}
        
        
