using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public BreakScript broken;
    public Rigidbody2D RB;

    // Update is called once per frame
    void Update()
    {

    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Hazard"))
        {
            BreakScript broken = other.gameObject.GetComponent<BreakScript>();
            broken.GetBumped();
        }
        if (other.gameObject.CompareTag("Bullet"))
        {
            BreakScript broken = other.gameObject.GetComponent<BreakScript>();
            broken.GetBumped();
        }

    }
}
