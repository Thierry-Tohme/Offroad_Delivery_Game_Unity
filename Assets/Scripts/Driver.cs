using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField] float currentspeed = 10f;
    [SerializeField] float steerspeed = 200f;


    // Update is called once per frame
    void Update()
    {
        float move = 0f;
        float steer = 0f;

        if (Keyboard.current.wKey.isPressed)
        {
            move = 1f;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            move = -1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            steer = 1f;
        }
        else if (Keyboard.current.dKey.isPressed)
        {  
            steer = -1f; 
        }
        float Moveamount = move * currentspeed * Time.deltaTime;
        float Steeramount = steer * steerspeed * Time.deltaTime;

        transform.Translate(0, Moveamount, 0);
        transform.Rotate(0, 0, Steeramount);
    }

    public void Setspeed (float newSpeed)
    {
        currentspeed = newSpeed;
    }


}


