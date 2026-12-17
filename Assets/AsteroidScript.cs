using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//Borrowed Movement Code

public class AsteroidScript : MonoBehaviour
{
    public Rigidbody2D RB;


    public float Speed;
    public int RockHealth = 0;


    void Start()
    {

    }
    void Update()
    {

        Vector2 vel = new Vector2(0, 0);
        vel.y = -Speed;
        RB.linearVelocity = vel;
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        //If it does, run the code block below runs
        {
            RockHealth--;
            BreakScript broken = other.gameObject.GetComponent<BreakScript>();
            broken.GetBumped();
        }
    }
}