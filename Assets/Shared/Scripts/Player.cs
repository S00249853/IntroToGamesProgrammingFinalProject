using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D body;
    private float horizontal;
    private Vector2 jumpVector;
    private Vector2 movementVector;
    public Transform shootPoint;
    private Transform checkpoint;
    public float playerHealth = 100;
    public float damage = 50;
    public float healAmount = 50;
    public float maxPlayerHealth = 100;

    public bool gotHurt;

    public List<SpellAttack> Spells;
    private int activeSpellIndex = -1;

    [SerializeField] private float currentSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float maxVelocity;
    [SerializeField] private bool canJump;
    [SerializeField] private float jumpSlope;
    [SerializeField] private bool isAttacking;
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRadius;
    [SerializeField] private float invincibilityDurationSeconds;
    [SerializeField] private Animator animator;
    [SerializeField] private bool invincible = false;

    public bool CanJump = false;
    public bool CanStaff = false;
    public bool CanFire = false;
    Vector2 checkpointPosition;


    void Start()
    {
        if (Spells.Count > 0)
        { activeSpellIndex = 0; }
        body = GetComponent<Rigidbody2D>();
        jumpVector.y = jumpForce;
        checkpoint = GetComponent<Transform>();
        checkpointPosition = transform.position;
        animator = GetComponent<Animator>();

    }

    private void OnDrawGizmos()
    {
        if(attackPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }

    void Update()
    {
       
        horizontal = Input.GetAxisRaw("Horizontal");

       

        Move(horizontal);

        if (Input.GetButtonDown("Jump") && canJump)
        {
            if (CanJump == true)
            {
                Jump();
                canJump = false;
            }
        }

        if(Input.GetKeyUp(KeyCode.E))
        {
            if (CanStaff == true)
            {
                isAttacking = true;
            }
        }

       

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            activeSpellIndex = 0;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            activeSpellIndex = 1;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            activeSpellIndex = 2;
        }

        if (Input.GetButtonDown("Fire1"))
        {
            UseSpell(activeSpellIndex);
        }
        animator.SetFloat("xVelocity",Mathf.Abs(body.velocity.x));
        animator.SetFloat("yVelocity", Mathf.Abs(body.velocity.y));
        animator.SetFloat("HP", playerHealth);
        animator.SetBool("isAttacking", isAttacking);
        animator.SetBool("gotHurt", gotHurt);
    }

    

    private void UseSpell(int index)
    {
        if (index >= 0 && index < Spells.Count)
        {
            SpellAttack spellInstance = Instantiate(Spells[index], transform.position, Quaternion.identity);
            spellInstance.SetDirection(GetDirectionToMouse());
        }
    }

    private Vector3 GetDirectionToMouse()
    {
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        worldPosition.z = 0;

        return (worldPosition - transform.position).normalized;
    }

    public void OnAttack()
    { if (CanStaff == true)
        {
            Collider2D[] hitObjects = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius);
            for (int i = 0; i < hitObjects.Length; i++)
            {
                if (hitObjects[i].gameObject.CompareTag("Breakable"))
                {
                    Destroy(hitObjects[i].gameObject);
                }
                if (hitObjects[i].gameObject.CompareTag("flyingEnemy"))
                {
                    flyingEnemy f = hitObjects[i].gameObject.GetComponent<flyingEnemy>();
                    if (f.Elemental == false)
                    {
                        f.enemyHealth = -damage;
                        f.gotHit = true;
                        
                    }
                }
                if (hitObjects[i].gameObject.CompareTag("Enemy"))
                {
                    groundEnemy e = hitObjects[i].gameObject.GetComponent<groundEnemy>();
                    if (e.Elemental == false)
                    {
                        e.enemyHealth = -damage;
                        e.gotHit = true;

                    }
                }
            }
        }
    }

    public void OnAttackComplete()
    { isAttacking = false; }

    protected void Move(float horizontalAmount)
    {
        if(horizontal < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if(horizontal > 0)
        {
            transform.localScale = Vector3.one;
        }

        movementVector.x = horizontalAmount * currentSpeed;
        movementVector.y = body.velocity.y;

        body.velocity = movementVector;
    }

    protected void Jump()
    {
        
        
            body.AddForce(jumpVector, ForceMode2D.Impulse);
        
    }

    protected void Death()
    {
        
            transform.position = checkpointPosition;
        playerHealth = 100;
        
    }
    private void CheckCanJump(Vector2 surfaceNormal)
    {
        canJump = Vector2.Dot(surfaceNormal, Vector2.up) >= jumpSlope;
    }

    void Invincible()
    {
        invincible = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contactCount > 0)
        {
            CheckCanJump(collision.contacts[0].normal);
        }
        if (collision.gameObject.CompareTag("Death"))
        {
            Death();
        }
        if (collision.gameObject.CompareTag("flyingEnemy"))
        {
            flyingEnemy f = collision.gameObject.GetComponent<flyingEnemy>();

            if (invincible != true)
            {
                playerHealth -= f.damage;
                invincible = true;
                gotHurt = true;

                if (!IsInvoking("Invincible"))
                    Invoke("Invincible", invincibilityDurationSeconds);

            }
        }
            if (collision.gameObject.CompareTag("Enemy"))
            {
                groundEnemy e = collision.gameObject.GetComponent<groundEnemy>();

                if (invincible != true)
                {
                    playerHealth -= e.damage;
                    invincible = true;
                gotHurt = true;

                    if (!IsInvoking("Invincible"))
                        Invoke("Invincible", invincibilityDurationSeconds);

                }



            }
        }
    private void AfterHurt()
    {
        gotHurt = false;
    }
    

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.contactCount > 0)
        {
            CheckCanJump(collision.contacts[0].normal);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        canJump = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("GiveJump"))
        {
            CanJump = true;
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("GiveStaff"))
        {
            CanStaff = true;
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("Health"))
        {
            playerHealth += healAmount;
            Destroy(collision.gameObject);
            if (playerHealth > maxPlayerHealth)
            {
                playerHealth = maxPlayerHealth;
            }
        }

        else if (collision.gameObject.CompareTag("Checkpoint"))
        {
            checkpointPosition = collision.gameObject.transform.position;
        }
    }
}
