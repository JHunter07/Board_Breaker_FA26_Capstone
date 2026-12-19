
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class Boss : MonoBehaviour
{
    //again
    public static Boss Enemy;
    public float Speed = 3f;
    //private float playerClock;
    private Rigidbody2D rb;
    private Rigidbody2D theRB;
    private Vector2 initialPosition;
    // private InputAction moveInput;
    Vector2 move;
    public bool canAttack; // Allows player to attack nearby enemies
    public GameObject nearbyPlayer; // Empty gameobject that will store nearby enemy upon collision (with trigger collider)
    public float floating = 10;
    public float strength = 1;
    [Space(15)]
    [Header("Hit Detection")]
    [Tooltip("Add Boss attack collider")]
    [SerializeField] GameObject bossMelee; // Private but available in the inspector
    public int health = 100;
    float time;

    public float attackCooldown = 10f;
    public Color color = Color.red;
    //public Image attackIcon;
    float attackImageAlpha = 0f;
    float counter = 0f;
    public bool hasAttacked;
    public bool bossGotHit;
    float pingPong = 0f;
    Color lerpedColor = Color.black;
    // public GameObject damageVisual;
    Color DaColor = Color.white;

    public GameObject Win;
    SpriteRenderer spriteRend;
    Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        Enemy = this;

    }
    void Start()
    {

        // moveInput = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        theRB = GetComponent<Rigidbody2D>();
        spriteRend = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        initialPosition = transform.position;
        // attackIcon.color = color;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = move * Speed;
    }

    // Update is called once per frame
    void Update()
    {
        //pingPong += 0.2f;
        //lerpedColor = Color.Lerp(Color.black, Color.white, Mathf.PingPong(pingPong, 1));
        //GetComponent<SpriteRenderer>().color = lerpedColor;

        animator.SetTrigger("isIdle");
        // attackIcon.color = color;
        color.a = attackImageAlpha;

        //attackCooldown -= Time.deltaTime;

        float newY = Mathf.Sin(Time.time * floating) * strength;
        Vector3 position = new Vector2(0, newY) + initialPosition;
        theRB.MovePosition(position);
        // Vector2 rawMove = moveInput.ReadValue<Vector2>();
        //  move = rawMove;
        // rb.linearVelocity = new Vector2(rb.linearVelocity.x,10f);
        // Debug.Log(rb.linearVelocity.y
        // 
        if (canAttack)
        {
            //Debug.Log("WHERE AM I");
            if (nearbyPlayer != null)
            {
                if (attackCooldown > 0f)
                {
                    attackCooldown -= Time.deltaTime;
                }
                else if (!hasAttacked)
                {
                    hasAttacked = true;
                    // damageVisual.SetActive(true);
                    StartCoroutine(AttackPlayer());
                }
            }
            if (Boss.Enemy.health == 0)
            {

                //Win.gameObject.SetActive(true);
            }
        }


        if (hasAttacked)
        {
            counter++;
            attackImageAlpha = Mathf.Sin(counter * 0.03f);
        }

        if (!bossGotHit)
        {
            // DaColor = Color.Lerp(Color.black, Color.red, Mathf.PingPong(Time.time * 5f, 1));
            // spriteRend.color = DaColor;

        }
        else if (spriteRend.color != Color.black)
        {
            //spriteRend.color = Color.black;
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
        Speed = 0;
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        // Check if an enemy enters collider
        if (collider.CompareTag("Player"))
        {
            canAttack = true; // Allow attack
            nearbyPlayer = collider.gameObject; // Sets collision object to the nearbyEnemy object reference
        }
    }
    public void TakeDamage(int amt)
    {
        health -= amt; // allows the boss to take damage from the the player attack 
        if (!bossGotHit) return;
    }

    void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.CompareTag("Player") && collider.isTrigger)
        {
            canAttack = false; // Prevent attack
            nearbyPlayer = null; // Removes enemy from nearbyEnemy reference when enemy exits collider
        }
    }

    IEnumerator AttackPlayer()//Coroutine
    {
        //while (true)
        // {
        Debug.Log("START THE ATTACK");
        yield return new WaitForSeconds(3);
        Debug.Log("THREE SECONDS HAVE PASSED");
        bossMelee.SetActive(true);
        animator.SetTrigger("HasAttacked");
        hasAttacked = false;
        counter = 0f;
        attackImageAlpha = 0f;
        // damageVisual.SetActive(true);
        attackCooldown = 3f;
        //damageVisual.SetActive(false);
        Invoke(nameof(TurnOffHitbox), 0.5f);
        //  }


    }

    void TurnOffHitbox()
    {
        if (bossMelee.activeInHierarchy) bossMelee.SetActive(false);
    }
    void GameOver()
    {
        //LoadScene.
        SceneManager.LoadSceneAsync(3);
    }

    void YouWin()
    {
        //LoadScene.
        SceneManager.LoadSceneAsync(2);
    }




    //void DamageTaken()
    //{
    //    IEnumerator BossAttack()
    //    {
    //        float elapsedTime = 0f; // Starting time
    //        float duration = 5f; // Time until coroutine finishes

    //        while (duration > elapsedTime) // Loop until elapsedTime reaches duration
    //        {
    //            //lerpColor of boss

    //            elapsedTime += Time.deltaTime; // Increase elapsedTime by the second 
    //            Debug.Log("Time elapsed: " + elapsedTime);
    //            yield return null; // Yields coroutine until the next frame
    //        }
    //        //***THE FOLLOWING CODE WILL NOT RUN UNTIL AFTER THE WHILE LOOP HAS FINISHED***///

    //        //reset boss color (black)
    //        Debug.Log("SHOOT");
    //  }


    //  public void ResetAttack()
    //{
    //time = 10;
    // }

}
