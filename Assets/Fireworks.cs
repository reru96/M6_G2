using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fireworks : MonoBehaviour
{
    public ParticleSystem fireworkA;
    public ParticleSystem fireworkB;
    public ParticleSystem fireworkC;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            if(fireworkA != null) 
            fireworkA.Play();   
        }
        if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            if(fireworkB != null) 
            fireworkB.Play();   
        }
        if(Input.GetKeyDown(KeyCode.Alpha3))
        {
            if(fireworkC != null) 
            fireworkC.Play();   
        }
        
    }
}
