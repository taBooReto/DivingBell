using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public float hunger = 100;
    public float hungertime = 10;
    public bool hungeractive = false;

    public float thirst = 100;
    public float thirsttime = 10;
    public bool thirstactive = false;

    public float health = 100;

    // Update is called once per frame
    void Update()
    {
        if (hunger >= 0 && hungeractive == false)
        {
            StartCoroutine(Hunger());
        }

        if (thirst >= 0 && thirstactive == false)
        {
            StartCoroutine(Thirst());
        }
    }

    IEnumerator Hunger()
    {
        hungeractive = true;

        yield return new WaitForSeconds (hungertime);

        hunger -= 1;
        Debug.Log(hunger);
        hungeractive = false;
    }

        IEnumerator Thirst()
    {
        thirstactive = true;

        yield return new WaitForSeconds (thirsttime);

        thirst -= 1;
        Debug.Log(thirst);
        thirstactive = false;
    }
}
