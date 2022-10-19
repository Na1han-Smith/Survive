using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class buttonFunctions : MonoBehaviour
{

    private void selectSingletonSFX()
    {
        soundManager.Instance.PlaySelectSFX();
    }
    private void errorSingletonSFX()
    {
        soundManager.Instance.PlayErrorSFX();
    }
    public void sticks()
    {
        if (inventorySingleton.Instance.wood >= 3)  // required materials to craft
        {
            selectSingletonSFX();
            inventorySingleton.Instance.wood -= 3;  // remove materials used
            inventorySingleton.Instance.sticks += 1;  // add crafted item to inventory
        }
        else { errorSingletonSFX(); }
    }
    public void axe()
    {
        if (inventorySingleton.Instance.stone >= 3)
        {
            selectSingletonSFX();

            inventorySingleton.Instance.stone -= 3;
            inventorySingleton.Instance.axe += 1;
            inventorySingleton.Instance.HasAxe = true;  // player only chop wood when have axe
        }
        else { errorSingletonSFX(); }

    }
    public void sword()
    {
        if (inventorySingleton.Instance.stone >= 2 & inventorySingleton.Instance.sticks >= 1)
        {
            selectSingletonSFX();

            inventorySingleton.Instance.stone -= 2;
            inventorySingleton.Instance.sticks -= 1;
            inventorySingleton.Instance.sword += 1;
            inventorySingleton.Instance.HasSword = true;  // player only attack when have sword
        }
        else { errorSingletonSFX(); }

    }
    public void armour()
    {
        if (inventorySingleton.Instance.leather >= 3)
        {
            selectSingletonSFX();

            inventorySingleton.Instance.leather -= 3;
            inventorySingleton.Instance.armour += 1;
            inventorySingleton.Instance.HasArmour = true;  // player only health boost with armour
        }
        else { errorSingletonSFX(); }

    }
    public void lighter()
    {
        if (inventorySingleton.Instance.sticks >= 3)
        {
            selectSingletonSFX();

            inventorySingleton.Instance.sticks -= 3;
            inventorySingleton.Instance.lighter += 1;
        }
        else { errorSingletonSFX(); }

    }
    public void bed()
    {
        if (inventorySingleton.Instance.sticks >= 1 & inventorySingleton.Instance.wool >= 2)
        {
            selectSingletonSFX();

            inventorySingleton.Instance.sticks -= 1;
            inventorySingleton.Instance.wool -= 2;
            inventorySingleton.Instance.craftBed = true;
        }
        else { errorSingletonSFX(); }

    }
    public void campfire()
    {
        if (inventorySingleton.Instance.wood >= 1 & inventorySingleton.Instance.stone >= 1 & inventorySingleton.Instance.lighter >= 1)
        {
            selectSingletonSFX();

            inventorySingleton.Instance.wood -= 1;
            inventorySingleton.Instance.stone -= 1;
            inventorySingleton.Instance.lighter -= 1;
            inventorySingleton.Instance.craftCampfire = true;
        }
        else { errorSingletonSFX(); }

    }
    public void eat()
    {
        if (inventorySingleton.Instance.cookedMeat >= 1)
        {
            inventorySingleton.Instance.cookedMeat -= 1;  // remove meat from inventory
            inventorySingleton.Instance.staminaLevel += 25;  // change for restore more/less
        }
        else { errorSingletonSFX(); }

    }
    public void openCrafting()
    {
        selectSingletonSFX();

        inventorySingleton.Instance.craftPanel.gameObject.SetActive(true);  // show craft menu
        inventorySingleton.Instance.statsPanel.gameObject.SetActive(false);  // hide craft menu on start
        inventorySingleton.Instance.onCraft = true;
    }

    public void runSleep()
    {
        selectSingletonSFX();

        inventorySingleton.Instance.sleep = true;
    }
    public void cook()
    {
        if (inventorySingleton.Instance.onCampfire == true & inventorySingleton.Instance.meat >= 1)
        {
            selectSingletonSFX();

            inventorySingleton.Instance.cookedMeat += 1;
            inventorySingleton.Instance.meat -= 1;
        }
    }
}
