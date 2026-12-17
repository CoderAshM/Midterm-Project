using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//Borrowed Movement Code

public class BulletScript : MonoBehaviour
{
    public Rigidbody2D RB;


    public float Speed;

    void Start()
    {

    }
    void Update()
    {

        Vector2 vel = new Vector2(0, 0);
        vel.y = Speed;
        RB.linearVelocity = vel;
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Hazard"))
        //If it does, run the code block below runs
        {
            {
                AsteroidScript asteroid = other.gameObject.GetComponent<AsteroidScript>();
                if (asteroid.RockHealth <= 0)
                {
                    BreakScript broken = other.gameObject.GetComponent<BreakScript>();
                    broken.GetBumped();
                }
            }
        }




    }
}