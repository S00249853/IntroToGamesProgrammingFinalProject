using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireEnemy : MonoBehaviour
{
    
    private groundEnemy ground;

    void Start()
    {
        
        ground = GetComponent<groundEnemy>();
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Fire"))
        {

            SpellAttack fire = collision.gameObject.GetComponent<SpellAttack>();
        
            ground.enemyHealth -= fire.Damage;
            Destroy(collision.gameObject);



        }
    }


}
