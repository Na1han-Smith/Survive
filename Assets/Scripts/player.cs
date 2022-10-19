using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class player : MonoBehaviour
{
    private bool tree;
    private bool rock;
    private bool onBed;
    private float gatherInput;
    private float exitInput;
    public Image healthBar;
    public Image staminaBar;
    public Image AxeBar;
    public Image SwordBar;
    public Image ArmourBar;
    public Text woodText;
    public Text stoneText;
    public Text sticksText;
    public Text leatherText;
    public Text woolText;
    public Text lighterText;
    public Text axeText;
    public Text swordText;
    public Text armourText;
    public Text meatText;
    public Text cookedMeatText;
    public Text dayText;
    public float days;
    private float time = 0f;
    public float swordHealth;
    public float axeHealth;
    public float armourHealth;
    private GameObject CollisionObject;
    public GameObject Bed;
    public GameObject Campfire;
    public GameObject player1;

    public float moveSpeed = 5f;
    private float attackTime = .5f;
    private float attackCount = .5f;
    
    public Rigidbody2D rb;

    private float AxeTime = .5f;
    private float AxeCount = .5f;

    Vector2 movement;

    public Animator anim;

    //SFX SINGLETONS
    private void damageSingletonSFX()
    {
        soundManager.Instance.PlayDamageSFX();
    }
    private void collectSingletonSFX()
    {
        soundManager.Instance.PlayCollectSFX();
    }
    private void walkSingletonSFX()
    {
        soundManager.Instance.PlayWalkSFX();
    }

    private void treeSingletonSFX()
    {
        soundManager.Instance.PlayTreeSFX();
    }



    void Start()
    {
        inventorySingleton.Instance.craftPanel.gameObject.SetActive(false);  // hide craft menu on start
        inventorySingleton.Instance.sleepPanel.gameObject.SetActive(false);
        inventorySingleton.Instance.sleepButtonPanel.gameObject.SetActive(false);
        inventorySingleton.Instance.deadPanel.gameObject.SetActive(false);
        inventorySingleton.Instance.CampfireButtonPanel.gameObject.SetActive(false);


        //Movement 
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // user input
        gatherInput = Input.GetAxis("gather");  // keyboard e
        exitInput = Input.GetAxis("exit");  // keyboard escape

        // player movement
        rb.velocity = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")) * moveSpeed * Time.deltaTime;

        anim.SetFloat("MoveX", rb.velocity.x);
        anim.SetFloat("MoveY", rb.velocity.y);

        if (Input.GetAxisRaw("Horizontal") == 1 || Input.GetAxisRaw("Horizontal") == -1 || Input.GetAxisRaw("Vertical") == 1 || Input.GetAxisRaw("Vertical") == -1)
        {
            anim.SetFloat("LastMoveX", Input.GetAxisRaw("Horizontal"));
            anim.SetFloat("LastMoveY", Input.GetAxisRaw("Vertical"));
        }
       


        // Attackin
        if (inventorySingleton.Instance.IsAttacking)
        {
            rb.velocity = Vector2.zero;
            attackCount -= Time.deltaTime;
            if (attackCount <= 0)
            {
                anim.SetBool("IsAttacking", false);
                inventorySingleton.Instance.IsAttacking = false;
            }
        }
        if (Input.GetKeyDown(KeyCode.T) & inventorySingleton.Instance.HasSword == true)  // press attack button and player has a sword
        {
            swordHealth -= 7;  // sword takes health damage
            attackCount = attackTime;
            anim.SetBool("IsAttacking", true);
            inventorySingleton.Instance.IsAttacking = true;
        }

        //Using axe
        if (inventorySingleton.Instance.IsUsingAxe)
        {
            rb.velocity = Vector2.zero;
            attackCount -= Time.deltaTime;
            if (attackCount <= 0)
            {
                anim.SetBool("IsUsingAxe", false);
                inventorySingleton.Instance.IsUsingAxe = false;
            }
        }
    }

    void Fixedupdate()
    {

    }

    private void FixedUpdate()
    {
        updateText();  // kupdate player inventory to UI
        updateStats();  // update stamina/time/days passes
        gather();  // detect gather input and add resources
        detectInput();  // detect eat and craft input


    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "tree")
        {
            tree = true;  // stays true until player leaves collider
            CollisionObject = collision.gameObject;
        }
        if (collision.gameObject.tag == "rock")
        {
            rock = true;
            CollisionObject = collision.gameObject;
        }
        if (collision.gameObject.tag == "bed")
        {
            onBed = true;
            if (inventorySingleton.Instance.onCraft == false)
            {
                inventorySingleton.Instance.sleepButtonPanel.gameObject.SetActive(true);
            }
        }
        if (collision.gameObject.tag == "campfire")
        {
            inventorySingleton.Instance.onCampfire = true;
            if (inventorySingleton.Instance.onCraft == false & inventorySingleton.Instance.meat >= 1)
            {
                inventorySingleton.Instance.CampfireButtonPanel.gameObject.SetActive(true);
            }
        }
        if (collision.gameObject.tag == "AI_G")
        {
            damageSingletonSFX();

            if (inventorySingleton.Instance.HasArmour == true)
            {
                inventorySingleton.Instance.healthLevel -= 10;
            }
            else
            {
                inventorySingleton.Instance.healthLevel -= 20;
            }
        }
        if (collision.gameObject.tag == "AI_O")
        {
            damageSingletonSFX();
            if (inventorySingleton.Instance.HasArmour == true)
            {
                inventorySingleton.Instance.healthLevel -= 7;
            }
            else
            {
                inventorySingleton.Instance.healthLevel -= 15;
            }

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "tree")
        {
            tree = false;  // stays true until player leaves collider
        }
        if (collision.gameObject.tag == "rock")
        {
            rock = false;
        }
        if (collision.gameObject.tag == "bed")
        {
            onBed = false;
            inventorySingleton.Instance.sleepButtonPanel.gameObject.SetActive(false);
        }
        if (collision.gameObject.tag == "campfire")
        {
            inventorySingleton.Instance.onCampfire = false;
            inventorySingleton.Instance.CampfireButtonPanel.gameObject.SetActive(false);
        }
    }

    private void gather()
    {
        // player in position & input
        if (tree == true & gatherInput == 1)
        {
            if (inventorySingleton.Instance.HasAxe == true)  // player only chop wood when have axe
            {
                axeHealth -= 7;
                treeSingletonSFX();
                inventorySingleton.Instance.wood += 1;  // add wood to inventory
                attackCount = attackTime;
                AxeCount = AxeTime;
                anim.SetBool("IsUsingAxe", true);
                inventorySingleton.Instance.IsUsingAxe = true;
                Destroy(CollisionObject.gameObject);
            }
        }
        if (rock == true & gatherInput == 1)
        {
            
            inventorySingleton.Instance.stone += 1;  // add stone to inventory
            collectSingletonSFX();
            Destroy(CollisionObject.gameObject);
        }
    }

    private void updateText()
    {
        // update and set inventory amount to UI
        woodText.text = inventorySingleton.Instance.wood.ToString();
        stoneText.text = inventorySingleton.Instance.stone.ToString();
        sticksText.text = inventorySingleton.Instance.sticks.ToString();
        leatherText.text = inventorySingleton.Instance.leather.ToString();
        woolText.text = inventorySingleton.Instance.wool.ToString();
        lighterText.text = inventorySingleton.Instance.lighter.ToString();
        meatText.text = inventorySingleton.Instance.meat.ToString();
        cookedMeatText.text = inventorySingleton.Instance.cookedMeat.ToString();
        axeText.text = inventorySingleton.Instance.axe.ToString();
        swordText.text = inventorySingleton.Instance.sword.ToString();
        armourText.text = inventorySingleton.Instance.armour.ToString();
        dayText.text = days.ToString();
    }

    private void updateStats()
    {
        time += 1f;
        if (time == 10000f)  // change to make day longer/shorter
        {
            days += 1;
            time = 0;   // reset time counter
        }
        inventorySingleton.Instance.staminaLevel -= 0.005f;  // deplete stamina, player gets hungry
        if (inventorySingleton.Instance.staminaLevel > inventorySingleton.Instance.MAX_STAMINA)
        {
            inventorySingleton.Instance.staminaLevel = inventorySingleton.Instance.MAX_STAMINA;  // keep stamina below max
        }
        staminaBar.fillAmount = inventorySingleton.Instance.staminaLevel / inventorySingleton.Instance.MAX_STAMINA;  // update stamina bar
        healthBar.fillAmount = inventorySingleton.Instance.healthLevel / inventorySingleton.Instance.MAX_HEALTH;  // update health
        SwordBar.fillAmount = swordHealth / 100;  // update sword health level
        AxeBar.fillAmount = axeHealth / 100;  // update sword health level
        ArmourBar.fillAmount = armourHealth / 100;  // update sword health level
        if (swordHealth <= 0)  // sword destroyed
        {
            inventorySingleton.Instance.sword -= 1;
            swordHealth = 100;
            if (inventorySingleton.Instance.sword == 0)  // player has no more swords
            {
                inventorySingleton.Instance.HasSword = false;
            }
        }
        if (axeHealth <= 0)  // axe destroyed
        {
            inventorySingleton.Instance.axe -= 1;
            axeHealth = 100;
            if (inventorySingleton.Instance.axe == 0)  // player has no more axes
            {
                inventorySingleton.Instance.HasAxe = false;
            }
        }
        if (armourHealth <= 0)  // armour destroyed
        {
            inventorySingleton.Instance.armour -= 1;
            armourHealth = 100;
            if (inventorySingleton.Instance.armour == 0)  // player has no more armour
            {
                inventorySingleton.Instance.HasArmour = false;
            }
        }
        if (inventorySingleton.Instance.healthLevel == 0)
        {
            inventorySingleton.Instance.sleepButtonPanel.gameObject.SetActive(true);  // player is dead, game over

        }
    }

    private void detectInput()
    {
        if (exitInput == 1)  // on player press exit craft menu
        {
            inventorySingleton.Instance.craftPanel.gameObject.SetActive(false);  // show craft menu
            inventorySingleton.Instance.statsPanel.gameObject.SetActive(true);  // hide craft menu on start
            inventorySingleton.Instance.onCraft = false;
            if (onBed == true)
            {
                inventorySingleton.Instance.sleepButtonPanel.gameObject.SetActive(true);
            }
            if (inventorySingleton.Instance.onCampfire == true & inventorySingleton.Instance.meat >= 1)
            {
                inventorySingleton.Instance.CampfireButtonPanel.gameObject.SetActive(true);
            }
        }
        if (inventorySingleton.Instance.craftBed == true)
        {
            CraftBed();
        }
        if (inventorySingleton.Instance.craftCampfire == true)
        {
            CraftCampfire();
        }
        if (inventorySingleton.Instance.sleep == true)
        {
            StartCoroutine(sleeping());
        }
    }


    private void CraftBed()
    {
        GameObject bed = Instantiate(Bed) as GameObject;
        bed.transform.position = player1.transform.position;
        inventorySingleton.Instance.craftBed = false;
    }
    private void CraftCampfire()
    {
        GameObject campfire = Instantiate(Campfire) as GameObject;
        campfire.transform.position = player1.transform.position;
        inventorySingleton.Instance.craftCampfire = false;
    }
    IEnumerator sleeping()
    {
        inventorySingleton.Instance.sleepButtonPanel.gameObject.SetActive(false);
        inventorySingleton.Instance.craftPanel.gameObject.SetActive(false);  // hide craft menu on start
        inventorySingleton.Instance.sleepPanel.gameObject.SetActive(true);
        inventorySingleton.Instance.statsPanel.gameObject.SetActive(false);
        inventorySingleton.Instance.healthLevel = inventorySingleton.Instance.MAX_HEALTH;
        yield return new WaitForSeconds(7);
        inventorySingleton.Instance.sleepPanel.gameObject.SetActive(false);
        inventorySingleton.Instance.statsPanel.gameObject.SetActive(true);
        inventorySingleton.Instance.sleep = false;
    }

    

}

