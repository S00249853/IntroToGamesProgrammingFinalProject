using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class flyingFireEnemy : MonoBehaviour
{

    private flyingEnemy fly;

    void Start()
    {

        fly = GetComponent<flyingEnemy>();
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Fire"))
        {

            SpellAttack fire = collision.gameObject.GetComponent<SpellAttack>();

            fly.enemyHealth -= fire.Damage;
            Destroy(collision.gameObject);



        }
    }


}

