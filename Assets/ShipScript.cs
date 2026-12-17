using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

//Borrowed Movement Code
public class ShipScript : MonoBehaviour
{
    
    //This number tracks how much time there is until the next item spawns
    //It changes in real time, always counting down to 0
    public float Countdown;

    //This number tracks how much time there is between items spawning
    //It never changes, but Countdown uses it to know what to reset to after triggering
    public float SpawnTime;

    //This is the object that should spawn when the timer triggers. It can be any prefab
    public GameObject Bullet;

    //This sets how far from the spawner the spawned object can spawn
    //The object spawns in a random location within this x and y distance of the spawner
    //If set to 0,0, the object always spawns right on top of the spawner
    public Vector2 Range;
    
    public Rigidbody2D RB;


    public float Speed = 5;
    public int Health = 3;
    public int Damage = 0;
    public bool Dead = false;

    public List<GameObject> ShipDamage;

    void Start()
    {
        Dead = false;
    }
    void Update()
    {

        Vector2 vel = new Vector2(0, 0);


        if (Keyboard.current.rightArrowKey.isPressed)
        {
            vel.x = Speed;
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            vel.x = -Speed;
        }

        if (Keyboard.current.upArrowKey.isPressed)
        {
            vel.y = Speed;
        }

        if (Keyboard.current.downArrowKey.isPressed)
        {
            vel.y = -Speed;
        }


        RB.linearVelocity = vel;

        
        //Every frame, make the Countdown variable go down in real time.
        Countdown -= Time.deltaTime;

        //If Countdown hits 0, that means it's time to spawn the new object
        if (Countdown <= 0)
            {
            if (Keyboard.current.spaceKey.isPressed && (Dead != true))
                {
                //First we decide where the object should spawn.
                //We take the spawner's position (transform.position) and offset it by the random spawn range
                Vector3 where = transform.position + new Vector3(0f,1f,0f);

                //This line of code actually spawns the object. Ignore 'Quaternion.identity' for now
                Instantiate(Bullet, where, Quaternion.identity);

                //Finally, reset the Countdown timer so that the countdown starts all over again
                Countdown = SpawnTime;
                }
            }
        
        }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Hazard"))
        {
            //Check if Health is 0
            if (Health != 0)
            {
                BreakScript broken = other.gameObject.GetComponent<BreakScript>();
                broken.GetBumped();
                Health--;
                UpdateHealth();
            }
            //If 0. Die.
            if (Health <= 0)
            {//Run your 'you lose' function!
                UpdateHealth();
                Die();
            }

        }
    }
    public void UpdateHealth()
    { 
        Destroy(ShipDamage[Damage]);
        Damage = Damage + 1;
    }

    //If this function is called, the player character dies. The game goes to a 'Game Over' screen.
    public void Die()
    {
        Dead = true;
        SceneManager.LoadScene("Shipwrecked!");
    }

}

