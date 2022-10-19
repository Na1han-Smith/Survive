using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class inventorySingleton : MonoBehaviour
{
    public int wood;
    public int stone;
    public int wool;
    public int meat;
    public int cookedMeat;
    public int sticks;
    public int leather;
    public int lighter;
    public int axe;
    public int sword;
    public int armour;
    public bool HasArmour = false;
    public bool onCampfire = false;
    public bool HasSword = false;
    public bool HasAxe = false;
    public bool craftBed = false;
    public bool craftCampfire = false;
    public bool onCraft = false;
    public float MAX_HEALTH;
    public float MAX_STAMINA;
    public float healthLevel = 100f;
    public float staminaLevel = 100f;
    public GameObject craftPanel;
    public GameObject deadPanel;
    public GameObject statsPanel;
    public GameObject sleepPanel;
    public GameObject sleepButtonPanel;
    public GameObject CampfireButtonPanel;
    public bool sleep;
    public bool IsAttacking;
    public bool IsUsingAxe;

    private static inventorySingleton _instance = null;
    
    private void Awake()
    {
        if(_instance != null && _instance != this)
        {
            Destroy(this);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(_instance);
        }
    }
    public static inventorySingleton Instance
    {
        get { return _instance; }
    }
}