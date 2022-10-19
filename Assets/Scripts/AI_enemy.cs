using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI_enemy : MonoBehaviour
{
    public float speed;
    public float checkradius;
    public float attackradius;
    public float health;
    public bool shouldRotate;
    public bool playerBump;
    public bool soundPlayed = false;

    public LayerMask FindPlayer;
   
    private Transform target;
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 movement;
    public Vector3 dir;

    private bool InChaseRange;
    private bool InAttackRange;
    
    private Vector3 startingPosition;

    private Vector3 roamingPosition;

    private void enemySingletonSFX()
    {
        soundManager.Instance.PlayEnemySFX();
    }
    public static Vector3 GetRandomDir() // for roaming incase we need it 
    {
        return new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f)).normalized;
    }
    // these are for AI to chase player 
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        target = GameObject.FindWithTag("Player").transform;
        roamingPosition = Roaming();

    }
    private void Update()
    {
        anim.SetBool("IsRunning", InChaseRange);
        InChaseRange = Physics2D.OverlapCircle(transform.position, checkradius, FindPlayer);
        InAttackRange = Physics2D.OverlapCircle(transform.position, attackradius, FindPlayer);
        /*dir = target.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        dir.Normalize();*/

        movement = target.position;

        if (health <= 0)
        {
            Destroy(gameObject);
            inventorySingleton.Instance.meat += 1;
        }
    }

    private void FixedUpdate()
    {
        if (InAttackRange)
        {
            rb.velocity = Vector2.zero;
        }
        else if (InChaseRange)
        {
            if (soundPlayed == false)
            {
                enemySingletonSFX();
            }
            soundPlayed = true;



            MoveCharacter(movement);

        }
        else
        {
            anim.SetBool("IsRunning", true);
            MoveCharacter(roamingPosition);
            float distance = Vector3.Distance(transform.position, roamingPosition);
            if (distance < 1f)
            {
                Vector3 roam = Roaming();
                //Debug.Log(roam);
                roamingPosition = roam;
            }
        }
        attack();
    }

    private void MoveCharacter(Vector2 direction)
    {
        dir = direction - (Vector2)transform.position;
        dir.Normalize();
        //rb.MovePosition((Vector2)transform.position + (dir * speed * Time.deltaTime));
        rb.velocity = dir * speed;
    }

    private Vector3 Roaming()
    {
        anim.SetBool("IsRunning", InChaseRange);
        return transform.position + GetRandomDir() * Random.Range(4f, 6f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            playerBump = true;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerBump = false;

        }
    }

    private void attack()
    {
        if (playerBump == true & inventorySingleton.Instance.IsAttacking == true)
        {
            health -= 40;
            playerBump = false;
        }
    }
}
    
