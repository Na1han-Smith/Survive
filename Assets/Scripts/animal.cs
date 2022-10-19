using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animal : MonoBehaviour
{
    public float speed;
    public bool playerBump;
    public bool isSheep;
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 movement;
    private Vector3 roamingPosition;
    public Vector3 dir;
    public float health;

    private void cowSingletonSFX()
    {
        soundManager.Instance.PlayCowSFX();
    }
    private void sheepSingletonSFX()
    {
        soundManager.Instance.PlaySheepSFX();
    }

    public static Vector3 GetRandomDir() // for roaming incase we need it 


    {
        return new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f)).normalized;
    }
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        roamingPosition = Roaming();
    }

    // Update is called once per frame
    void Update()
    {
    }
    private void FixedUpdate()
    {
        anim.SetBool("IsWalking", true);
        MoveCharacter(roamingPosition);
        float distance = Vector3.Distance(transform.position, roamingPosition);
        if (distance < 1f)
        {
            Vector3 roam = Roaming();
            //Debug.Log(roam);
            roamingPosition = roam;
        }
        if (playerBump == true & inventorySingleton.Instance.IsAttacking == true)
        {
            health -= 40;
            Destroy(gameObject);
            inventorySingleton.Instance.meat += 1;
            if (isSheep == true)
            {
                sheepSingletonSFX();
                inventorySingleton.Instance.wool += 1;
            }
            else
            {
                cowSingletonSFX();
                inventorySingleton.Instance.leather += 1;
            }
        }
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
        anim.SetBool("IsWalking", true);
        return transform.position + GetRandomDir() * Random.Range(4f, 6f);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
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


}
