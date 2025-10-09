using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class groundEnemy : MonoBehaviour
{
   

    public float movementSpeed = 5;
    public int damage = 1;
    Rigidbody2D body;
    public Vector2 direction;
    GameObject player;
    public float enemyHealth = 100;
    public bool chase = false;
    public float detectionDistance = 5;
    public bool Elemental = false;
    public bool gotHit = false;
    public Animator animator;
    public float attackDistance = 5;
    public bool attack;
    private Vector3 attackPoint;
    private Vector3 startPoint;
    private bool attackComplete;



    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
        animator = GetComponent<Animator>();



    }


    void Update()
    {

        if (!chase)
        {
            if (Vector2.Distance(transform.position, player.transform.position) <= detectionDistance)
            {
                chase = true;
            }
        }
        else
        {
            if(player.transform.position.x > transform.position.x) 
            {
                body.AddForce(new Vector2(1, 0) * movementSpeed);
                transform.localScale = Vector3.one;
                
            }
            else
            {
                body.AddForce(new Vector2(-1, 0) * movementSpeed);
                transform.localScale = new Vector3(-1, 1, 1);

            }
        }
        /*if (!attack)
        {
            if (Vector2.Distance(transform.position, player.transform.position) <= attackDistance)
            {
                attack = true;
            }
        }
        else
        {
            Attack();
        }
        */

        if (enemyHealth <= 0) { OnDeath(); }
        animator.SetFloat("xVelocity", Mathf.Abs(body.velocity.x));
        animator.SetBool("gotHit",gotHit);
    }

   /* private void Attack()
    {
        attackPoint = player.transform.position;
        startPoint = transform.position;
        if (attackPoint.x > transform.position.x)
        {
            body.AddForce(new Vector2(1, 0) * (movementSpeed * 2));
            transform.localScale = Vector3.one;

        }
        else
        {
            body.AddForce(new Vector2(-1, 0) * (movementSpeed * 2));
            transform.localScale = new Vector3(-1, 1, 1);

        }

        if (attackPoint == transform.position)
        {
            attackComplete = true;
            if (startPoint.x > transform.position.x)
            {
                body.AddForce(new Vector2(1, 0) * movementSpeed);
                transform.localScale = Vector3.one;

            }
            else
            {
                body.AddForce(new Vector2(-1, 0) * movementSpeed);
                transform.localScale = new Vector3(-1, 1, 1);

            }
        }

        if (startPoint == transform.position && attackComplete == true )
        {
            attack = false;
        }
   }
   */


    

    private void AfterHit()
    {
        gotHit = false;
    }


    private void Chase()
    {
        if (chase == true)
        {
            direction
               = (player.transform.position);
        }
    }

    private void FixedUpdate()
    {
      

        body.velocity = direction * movementSpeed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {




    }
    private void OnDeath()
    {
        Destroy(gameObject);
    }
    
}
