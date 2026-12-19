using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    public bool Push;
    public int health = 3;

    public Image boardHealth;
    public Sprite[] boardSprites;
    public int healthIndex = 0; // current index in array. ( what ever this equals is going to be the image we display from the sprite array)
    //public GameObject damageVisual;
    public float jumpAmount;
    private bool grounded;
    public bool canTakeDamage = true;
    Color lerpedColor = Color.white;
    SpriteRenderer spriteRenderer;
   public AudioSource audioSource;

    public AudioClip SlowdownSound;
    public AudioClip SoundForKickflip;
    public float volume = 3.0f;

    Animator animator;
    int kickflipAnimation; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        Player = this;

    }
    void Start()
    {
        moveInput = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
       // kickflipAnimation = Animator.StringToHash("Kickflip");
    }

    void FixedUpdate()
    {
        rb.linearVelocity = move * Speed;

        //Debug.Log(Push);
       
        if (Push == true) { // Push is the public bool that allows the player to get pushed back when they take damage.

            // Vector2 newposition = new Vector2(-7f,0f);
            Debug.Log("AHHHHHHH");
            Push = false;
            rb.AddForce(Vector2.left, ForceMode2D.Impulse);
            rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, 250f);
            Debug.Log(rb.linearVelocity);
            // PlayerScript.Player.transform.position = newposition;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //bool kickflip = animator.GetBool("isKickflipping");
        // bool kickflipPressed = Input.GetKeyDown(KeyCode.E);
        //  Debug.Log(rb.linearVelocity);
      /*  if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector2.up * jumpAmount, ForceMode2D.Impulse);
            Debug.Log("im jumping!!!");

        }*/


        if (!canTakeDamage)
        {
            lerpedColor = Color.Lerp(Color.white, Color.red, Mathf.PingPong(Time.time * 5f, 1));
            spriteRenderer.color = lerpedColor;

        }
        else if(spriteRenderer.color != Color.white)
        {
            spriteRenderer.color = Color.white;
        }


            if (Input.GetKeyDown(KeyCode.T))
        {
            ResetTheGame();
        }
        Vector2 rawMove = moveInput.ReadValue<Vector2>();
        move = rawMove;

        if (Input.GetKeyDown(KeyCode.E) && canAttack)
        {
           // animator.SetBool("isKickflipping", true);
           animator.SetTrigger("hasKickFlipped");
            audioSource.PlayOneShot(SoundForKickflip, volume);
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

                    IWin();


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
            SceneManager.LoadSceneAsync(3);
            // ResetTheGame();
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
        if (!canTakeDamage) return;
        health--;
        healthIndex++;
        //audioSource.PlayOneShot(SlowdownSound, volume);
        StartCoroutine(gameObject.GetComponent<VisualDamage>().PlayerWasHit());
        Push = true;
        //StartCoroutine(Knockback());
        Debug.Log("ow");
        // hitToSlowdown();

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

    public void hitToSlowdown()
    {
        Speed = 3f;
        //Speed++;

        // if (PlayerScript.Player.Speed >= 3f)
       // {
       //     Time.timeScale = 10f;
       //     Speed += 7f;
       // }
    }

    public void RestoreSpeed()
    {
        Speed = 7f;



    }

    //public void KnockBack()
    //{
    //    Vector2 direction = (transform.position - Boss.Enemy.transform.position).normalized;
    //    Boss.Enemy.GetComponent<Rigidbody2D>().AddForce(direction * 5f, ForceMode2D.Impulse);
    //    //k.o?
    //}



    void OnCollisionEnter(Collision col)
    {
        //  col.gameObject.GetComponent<PlayerScript>().TakeDamage(5);
        // Debug.Log("-5");
        // if (col.gameObject.CompareTag("Ground"))
        // {
        //     grounded = true;
        //}
        //w
    }


    void YouWin()
    {
        //LoadScene.
        SceneManager.LoadSceneAsync(2);

    }


    private void ResetTheGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void IWin()
    {
        
        SceneManager.LoadSceneAsync(2);
    }



    //  private IEnumerator hitTaken()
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

    //   }
    IEnumerator Knockback()
    {
        Debug.Log("SADFDSAFDSF");
        Push = true;
        audioSource.PlayOneShot(SlowdownSound, volume);
        yield return new WaitForSecondsRealtime(0.3f);
        Push = false;
    }
}
        
        
