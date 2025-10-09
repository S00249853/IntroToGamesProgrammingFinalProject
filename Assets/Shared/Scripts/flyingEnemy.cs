using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class flyingEnemy : MonoBehaviour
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
            if (player.transform.position.x > transform.position.x)
            {
              
                transform.localScale = Vector3.one;

            }
            else
            {
                
                transform.localScale = new Vector3(-1, 1, 1);

            }
            direction = (player.transform.position - transform.position).normalized;

            transform.up = direction;
        }

        if (enemyHealth <= 0) { OnDeath(); }
        animator.SetBool("gotHurt", gotHit);
    }

    private void AfterHurt()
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
